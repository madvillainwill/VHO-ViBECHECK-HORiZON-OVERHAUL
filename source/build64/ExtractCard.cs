using System;
using System.IO;
using Mono.Cecil;
class ExtractCard {
 static void Main(string[] args) {
  using(var a=AssemblyDefinition.ReadAssembly(args[0])) {
   foreach(var r in a.MainModule.Resources) {
    if(r.Name.EndsWith("/A_Hud.xaml",StringComparison.OrdinalIgnoreCase)||r.Name.EndsWith("/HUDSkillControl.xaml",StringComparison.OrdinalIgnoreCase)) {
     Console.WriteLine(r.Name); File.WriteAllBytes(Path.Combine(args[1],r.Name.Substring(r.Name.LastIndexOf('/')+1)),((EmbeddedResource)r).GetResourceData());
    }
   }
  }
 }
}
