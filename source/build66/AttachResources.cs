using System;
using System.IO;
using Mono.Cecil;

internal static class AttachResources
{
    private static void Main(string[] args)
    {
        if (args.Length != 4)
            throw new ArgumentException("Usage: AttachResources base.exe compiled.exe patched-directory output.exe");
        using (var baseline = ModuleDefinition.ReadModule(args[0]))
        using (var compiled = ModuleDefinition.ReadModule(args[1]))
        {
            if (compiled.Resources.Count != 0)
                throw new InvalidDataException("The new installer already contains resources.");
            foreach (var resource in baseline.Resources)
            {
                var embedded = resource as EmbeddedResource;
                if (embedded == null)
                    throw new InvalidDataException("Unsupported external resource: " + resource.Name);
                string file = Path.Combine(args[2], resource.Name.Replace(':', '_').Replace('/', '_').Replace('\\', '_'));
                byte[] bytes = File.Exists(file) ? File.ReadAllBytes(file) : embedded.GetResourceData();
                compiled.Resources.Add(new EmbeddedResource(resource.Name, resource.Attributes, bytes));
            }
            string manifest = Path.Combine(args[2], "new-resources.tsv");
            if (File.Exists(manifest))
            {
                foreach (string line in File.ReadAllLines(manifest))
                {
                    string[] fields = line.Split('\t');
                    if (fields.Length != 2 || Path.GetFileName(fields[0]) != fields[0])
                        throw new InvalidDataException("Invalid new resource manifest line.");
                    compiled.Resources.Add(new EmbeddedResource(fields[1], ManifestResourceAttributes.Private,
                        File.ReadAllBytes(Path.Combine(args[2], fields[0]))));
                }
            }
            compiled.Write(args[3]);
            Console.WriteLine("Attached " + compiled.Resources.Count + " embedded resources.");
        }
    }
}
