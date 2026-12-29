using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;
using Mono.Cecil;

// One ordered manifest per edition. Each resource must match its approved SHA-256.
internal static class AttachResources
{
    private static void Main(string[] args)
    {
        if (args.Length != 4)
            throw new ArgumentException("Usage: AttachResources reference.exe compiled.exe inputs output.exe");
        using (var reference = ModuleDefinition.ReadModule(args[0]))
        using (var compiled = ModuleDefinition.ReadModule(args[1]))
        using (var hash = SHA256.Create())
        {
            if (compiled.Resources.Count != 0 || File.Exists(args[3]))
                throw new InvalidDataException("Use a new output path and an empty compiled module.");
            var source = new Dictionary<string, EmbeddedResource>(StringComparer.Ordinal);
            var added = new HashSet<string>(StringComparer.Ordinal);
            foreach (var resource in reference.Resources)
            {
                var embedded = resource as EmbeddedResource;
                if (embedded == null)
                    throw new InvalidDataException("External reference resource: " + resource.Name);
                EmbeddedResource existing;
                if (source.TryGetValue(resource.Name, out existing))
                {
                    // Build 82 contains two byte-identical copies of this menu.
                    if (resource.Name != "mod:mono:mediapc/UI/Resources/Anthem/Shared_CarSelect.xaml" ||
                        !existing.IsPublic || !embedded.IsPrivate ||
                        BitConverter.ToString(hash.ComputeHash(existing.GetResourceData())) !=
                        BitConverter.ToString(hash.ComputeHash(embedded.GetResourceData())))
                        throw new InvalidDataException("Conflicting duplicate resource: " + resource.Name);
                    continue;
                }
                source.Add(resource.Name, embedded);
            }
            foreach (string row in File.ReadAllLines(Path.Combine(args[2], "expected.tsv")))
            {
                string[] fields = row.Split('\t');
                if (fields.Length != 3 || !added.Add(fields[0]) || fields[0].Length == 0)
                    throw new InvalidDataException("Invalid resource entry.");
                string key = fields[0], expected = fields[1], replacement = fields[2];
                EmbeddedResource prior;
                bool found = source.TryGetValue(key, out prior);
                byte[] bytes;
                if (replacement == "-")
                {
                    if (!found) throw new InvalidDataException("Missing resource: " + key);
                    bytes = prior.GetResourceData();
                }
                else
                {
                    if (Path.GetFileName(replacement) != replacement || replacement.Contains("..") || replacement.Contains(":"))
                        throw new InvalidDataException("Invalid replacement file for " + key);
                    bytes = File.ReadAllBytes(Path.Combine(args[2], replacement));
                }
                string actual = BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", "");
                if (!String.Equals(expected, actual, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Resource digest changed: " + key);
                compiled.Resources.Add(new EmbeddedResource(key,
                    found ? prior.Attributes : ManifestResourceAttributes.Private, bytes));
            }
            if (!added.Contains("ver")) throw new InvalidDataException("Missing version.");
            compiled.Write(args[3]);
            Console.WriteLine("Attached " + compiled.Resources.Count + " verified embedded resources.");
        }
    }
}


