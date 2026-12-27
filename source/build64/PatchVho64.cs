using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;

class PatchVho64 {
    const string InputHash = "B5E6FE5F1CA2137E3C72A2FCE5DE14511871B031902BA9880429900803469B80";
    const int PriorMapSize = 223379239;
    ModuleDefinition module;
    TypeDefinition program, world;
    MethodReference equal;
    static void Require(bool c,string s) { if(!c)throw new InvalidDataException(s); }
    static string Sha(byte[] bytes) { using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-",""); }
    static string O(Instruction i){return i.Operand==null?"":i.Operand.ToString();}
    MethodDefinition M(string name){return program.Methods.Single(x=>x.Name==name);}
    FieldDefinition F(string name){return program.Fields.Single(x=>x.Name==name);}
    static IEnumerable<TypeDefinition> Types(TypeDefinition t){yield return t;foreach(var n in t.NestedTypes.SelectMany(Types))yield return n;}
    MethodReference Ref(MethodDefinition m,string part){return (MethodReference)m.Body.Instructions.First(x=>O(x).Contains(part)).Operand;}
    void Prepend(MethodDefinition m,params Instruction[] instructions){var il=m.Body.GetILProcessor();var first=m.Body.Instructions[0];foreach(var i in instructions)il.InsertBefore(first,i);}
    void AddSize(string method,int size){var m=M(method);var original=m.Body.Instructions[0];Prepend(m,Instruction.Create(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Ldc_I4,size),Instruction.Create(OpCodes.Conv_I8),Instruction.Create(OpCodes.Bne_Un,original),Instruction.Create(OpCodes.Ldc_I4_1),Instruction.Create(OpCodes.Ret));}
    void AddHash(string method,string hash){var m=M(method);var original=m.Body.Instructions[0];Prepend(m,Instruction.Create(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Ldstr,hash),Instruction.Create(OpCodes.Call,equal),Instruction.Create(OpCodes.Brfalse,original),Instruction.Create(OpCodes.Ldc_I4_1),Instruction.Create(OpCodes.Ret));}
    void AddAliases(string[][] rows){
        var m=M("ApprovedTextureHash63");var first=m.Body.Instructions[0];var il=m.Body.GetILProcessor();
        foreach(var row in rows){var next=Instruction.Create(OpCodes.Nop);foreach(var i in new[]{Instruction.Create(OpCodes.Ldarg_1),Instruction.Create(OpCodes.Ldstr,row[0]),Instruction.Create(OpCodes.Call,equal),Instruction.Create(OpCodes.Brfalse,next),Instruction.Create(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Ldstr,row[1]),Instruction.Create(OpCodes.Call,equal),Instruction.Create(OpCodes.Brfalse,next),Instruction.Create(OpCodes.Ldc_I4_1),Instruction.Create(OpCodes.Ret),next})il.InsertBefore(first,i);}
    }
    void AddTextureAllocations(string[][] rows){
        var m=M("TextureAllocation63");var hash=world.Fields.Single(x=>x.Name=="Hash");var first=m.Body.Instructions[0];var il=m.Body.GetILProcessor();
        foreach(var row in rows){var next=Instruction.Create(OpCodes.Nop);foreach(var i in new[]{Instruction.Create(OpCodes.Ldarg_1),Instruction.Create(OpCodes.Ldfld,hash),Instruction.Create(OpCodes.Ldstr,row[0]),Instruction.Create(OpCodes.Call,equal),Instruction.Create(OpCodes.Brfalse,next),Instruction.Create(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Ldc_I4,Int32.Parse(row[2])),Instruction.Create(OpCodes.Conv_I8),Instruction.Create(OpCodes.Bne_Un,next),Instruction.Create(OpCodes.Ldc_I4_1),Instruction.Create(OpCodes.Ret),next})il.InsertBefore(first,i);}
    }
    void MapProfile(int mapSize,string[][] prior,string[][] target){
        var focus=F("FocusMap63");Require(focus.FieldType.FullName=="System.Boolean","unexpected map profile");focus.FieldType=module.TypeSystem.Int32;
        var select=M("SelectFocusMap63");var length=Ref(select,"System.IO.Stream::get_Length");select.Body=new MethodBody(select);var il=select.Body.GetILProcessor();var done=Instruction.Create(OpCodes.Ret);var priorCheck=Instruction.Create(OpCodes.Ldarg_1);
        il.Emit(OpCodes.Ldarg_2);il.Emit(OpCodes.Brtrue,done);il.Emit(OpCodes.Ldc_I4_0);il.Emit(OpCodes.Stsfld,focus);il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Brfalse,done);
        il.Emit(OpCodes.Ldarg_1);il.Emit(OpCodes.Callvirt,length);il.Emit(OpCodes.Ldc_I4,mapSize);il.Emit(OpCodes.Conv_I8);il.Emit(OpCodes.Bne_Un,priorCheck);il.Emit(OpCodes.Ldc_I4_2);il.Emit(OpCodes.Stsfld,focus);il.Emit(OpCodes.Ret);
        il.Append(priorCheck);il.Emit(OpCodes.Callvirt,length);il.Emit(OpCodes.Ldc_I4,PriorMapSize);il.Emit(OpCodes.Conv_I8);il.Emit(OpCodes.Bne_Un,done);il.Emit(OpCodes.Ldc_I4_1);il.Emit(OpCodes.Stsfld,focus);il.Append(done);
        var selected=M("SelectedMapTile63");var item2=Ref(selected,"Tuple`2<System.Int64,System.String>::get_Item2");var ctor=Ref(selected,"Tuple`2<System.Int64,System.String>::.ctor");selected.Body=new MethodBody(selected);il=selected.Body.GetILProcessor();var priorStart=Instruction.Create(OpCodes.Nop);var original=Instruction.Create(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldsfld,focus);il.Emit(OpCodes.Brfalse,original);il.Emit(OpCodes.Ldsfld,focus);il.Emit(OpCodes.Ldc_I4_1);il.Emit(OpCodes.Beq,priorStart);
        EmitMapEntries(il,item2,ctor,target);il.Emit(OpCodes.Br,original);il.Append(priorStart);EmitMapEntries(il,item2,ctor,prior);il.Append(original);il.Emit(OpCodes.Ret);
    }
    void EmitMapEntries(ILProcessor il,MethodReference item2,MethodReference ctor,string[][] rows){
        foreach(var row in rows){var next=Instruction.Create(OpCodes.Nop);il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Callvirt,item2);il.Emit(OpCodes.Ldstr,row[0]);il.Emit(OpCodes.Call,equal);il.Emit(OpCodes.Brfalse,next);il.Emit(OpCodes.Ldc_I4,Int32.Parse(row[2]));il.Emit(OpCodes.Conv_I8);il.Emit(OpCodes.Ldstr,row[1]);il.Emit(OpCodes.Newobj,ctor);il.Emit(OpCodes.Ret);il.Append(next);}
    }
    void Stamp(){
        int ver=0,stamps=0;for(int i=0;i<module.Resources.Count;i++){var r=module.Resources[i] as EmbeddedResource;if(r==null)continue;byte[] d=null;if(r.Name=="ver"){Require(Encoding.ASCII.GetString(r.GetResourceData())=="63","bad source build number");d=Encoding.ASCII.GetBytes("64");ver++;}else if(r.Name.EndsWith(".xaml",StringComparison.OrdinalIgnoreCase)||r.Name.EndsWith(".xml",StringComparison.OrdinalIgnoreCase)){var raw=r.GetResourceData();byte[] a=Encoding.ASCII.GetBytes("5.4.7"),b=Encoding.ASCII.GetBytes("5.4.8");int count=0;for(int p=0;p<=raw.Length-a.Length;p++){if(a.Where((x,j)=>raw[p+j]!=x).Any())continue;Buffer.BlockCopy(b,0,raw,p,b.Length);count++;p+=a.Length-1;}if(count>0){d=raw;stamps+=count;}}if(d!=null)module.Resources[i]=new EmbeddedResource(r.Name,r.Attributes,d);}
        Require(ver==1&&stamps>0,"version resources missing");
        foreach(var t in module.Types.SelectMany(Types))foreach(var m in t.Methods.Where(x=>x.HasBody))foreach(var i in m.Body.Instructions.Where(x=>x.OpCode==OpCodes.Ldstr&&O(x).Contains("5.4.7")))i.Operand=O(i).Replace("5.4.7","5.4.8");
        module.Assembly.Name.Version=new Version(5,4,8,64);foreach(var a in module.Assembly.CustomAttributes)for(int i=0;i<a.ConstructorArguments.Count;i++){var v=a.ConstructorArguments[i];var s=v.Value as string;if(s!=null&&s.Contains("5.4.7"))a.ConstructorArguments[i]=new CustomAttributeArgument(v.Type,s.Replace("5.4.7.63","5.4.8.64").Replace("5.4.7","5.4.8"));}
    }
    static string[][] Rows(string path){var rows=File.ReadAllLines(path).Where(x=>!String.IsNullOrWhiteSpace(x)).Select(x=>x.Split('\t')).ToArray();Require(rows.All(x=>x.Length==3&&x.Take(2).All(y=>y.Length==64)&&Int32.Parse(x[2])>0),"bad alias table");return rows;}
    void Run(string[] args){
        Require(args.Length==9,"input output texture-size texture-sha map-size map-sha texture-aliases previous-map-aliases target-map-aliases");Require(Sha(File.ReadAllBytes(args[0]))==InputHash,"signed Build63 input differs");
        int textureSize=Int32.Parse(args[2]),mapSize=Int32.Parse(args[4]);var textures=Rows(args[6]);var prior=Rows(args[7]);var target=Rows(args[8]);Require(args[3].Length==64&&args[5].Length==64&&prior.Length==132&&target.Length>=132,"bad package inputs");
        using(var a=AssemblyDefinition.ReadAssembly(args[0],new ReaderParameters{ReadingMode=ReadingMode.Immediate})){module=a.MainModule;program=module.Types.Single(x=>x.Name=="Program");world=program.NestedTypes.Single(x=>x.Name=="WorldFile56");equal=Ref(M("TextureHash62"),"System.String::op_Equality");AddSize("TextureLength62",textureSize);AddHash("TextureHash62",args[3]);AddSize("CompactMapSize63",mapSize);AddHash("CompactMapHash63",args[5]);AddAliases(textures.Concat(target).ToArray());AddTextureAllocations(textures);MapProfile(mapSize,prior,target);Stamp();a.Write(args[1]);}
        Console.WriteLine("Build64 local candidate patched: "+args[1]);
    }
    static int Main(string[] args){try{new PatchVho64().Run(args);return 0;}catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}
