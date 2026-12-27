using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;

class PatchVho62 {
    const string LightSha="35E95B509050F959A26BE8C3B6978E8D6351EA7B7A5A1F7624410A9CF8FC2E45";
    const string FullSha="36F5A0C4985A15018C71E7027BD3A287E7D15BC94C1D3472D133F81BBF3A41B2";
    const string OldTextureHash="3046D13405B336EDFCAD6E06BB9C04E7A084F6667687A36C795336816574C9DF";
    const string WorldHash="DF0D997C03BE8187E04DC025CB83878E37215A05DCF2B26C82A0F496A9C87588";
    const int OldTextureSize=234881392,WorldSize=30643968,OldLimit=754974720;
    static readonly string[] ExtraIds={"plants4","ground4","cherry62","bark62","trees62","cover62","grass62"};
    static readonly string[][] NewMods={
        new[]{"cherry62","Gen4 cherry seasons","Three more seasonal cherry canopy textures, separate trial."},
        new[]{"bark62","Gen4 cherry bark","Three high-detail cherry trunk and bark textures, separate trial."},
        new[]{"trees62","Gen4 tree detail","47 additional tree atlas and bark textures, experimental."},
        new[]{"cover62","Gen4 groundcover","Four high-detail groundcover textures, experimental."},
        new[]{"grass62","Gen4 festival grass","Festival grass surface detail, separate trial."},
    };
    ModuleDefinition module;
    TypeDefinition program,mod,world;
    MethodReference strEq,contains;
    int newSize,newCount,newLimit;
    string newHash;
    static int Main(string[] args){try{new PatchVho62().Run(args);return 0;}catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
    static string Hash(byte[] bytes){using(var s=SHA256.Create())return BitConverter.ToString(s.ComputeHash(bytes)).Replace("-","");}
    static void Require(bool condition,string message){if(!condition)throw new InvalidDataException(message);}
    MethodDefinition Method(string name){return program.Methods.Single(x=>x.Name==name);}
    FieldDefinition Field(TypeDefinition owner,string name){return owner.Fields.Single(x=>x.Name==name);}
    MethodDefinition NewMethod(string name,TypeReference result,params TypeReference[] args){
        var m=new MethodDefinition(name,MethodAttributes.Private|MethodAttributes.Static|MethodAttributes.HideBySig,result);
        for(int i=0;i<args.Length;i++)m.Parameters.Add(new ParameterDefinition("arg"+i,ParameterAttributes.None,args[i]));
        m.Body=new MethodBody(m);program.Methods.Add(m);return m;
    }
    static void Set(Instruction i,OpCode op,object operand){i.OpCode=op;i.Operand=operand;}
    static void Nop(Instruction i){Set(i,OpCodes.Nop,null);}
    static void EmitInt(ILProcessor il,int n){il.Emit(OpCodes.Ldc_I4,n);}
    static string Operand(Instruction i){return i.Operand==null?"":i.Operand.ToString();}
    static bool IsInt(Instruction i,int n){return (i.OpCode==OpCodes.Ldc_I4&&Convert.ToInt32(i.Operand)==n)||(i.OpCode==OpCodes.Ldc_I4_S&&Convert.ToInt32(i.Operand)==n);}
    static int UniqueIndex(MethodDefinition m,Func<Instruction,bool> test){var found=m.Body.Instructions.Select((x,i)=>new{x,i}).Where(x=>test(x.x)).ToList();Require(found.Count==1,m.Name+" expected one instruction, saw "+found.Count);return found[0].i;}
    static Instruction Unique(MethodDefinition m,Func<Instruction,bool> test){return m.Body.Instructions[UniqueIndex(m,test)];}
    void Reset(MethodDefinition m){m.Body=new MethodBody(m);}
    void WriteAny(MethodDefinition m,string[] ids,MethodReference test,bool loadArg){
        Reset(m);var il=m.Body.GetILProcessor();var yes=Instruction.Create(OpCodes.Ldc_I4_1);
        foreach(string id in ids){if(loadArg)il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldstr,id);il.Emit(OpCodes.Call,test);il.Emit(OpCodes.Brtrue,yes);}
        il.Emit(OpCodes.Ldc_I4_0);il.Emit(OpCodes.Ret);il.Append(yes);il.Emit(OpCodes.Ret);
    }
    MethodDefinition NumOr(string name,TypeReference type,int a,int b,bool isLong){
        var m=NewMethod(name,module.TypeSystem.Boolean,type);var il=m.Body.GetILProcessor();
        il.Emit(OpCodes.Ldarg_0);EmitInt(il,a);if(isLong)il.Emit(OpCodes.Conv_I8);il.Emit(OpCodes.Ceq);
        il.Emit(OpCodes.Ldarg_0);EmitInt(il,b);if(isLong)il.Emit(OpCodes.Conv_I8);il.Emit(OpCodes.Ceq);il.Emit(OpCodes.Or);il.Emit(OpCodes.Ret);return m;
    }
    MethodDefinition WorldCheck(string name, TypeReference type, int oldWorldValue,MethodDefinition texture, bool isLong, bool isString){
        var m=NewMethod(name,module.TypeSystem.Boolean,type,module.TypeSystem.Boolean);var il=m.Body.GetILProcessor();var extra=Instruction.Create(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Ldarg_1);il.Emit(OpCodes.Brtrue,extra);il.Emit(OpCodes.Ldarg_0);
        if(isString){il.Emit(OpCodes.Ldstr,WorldHash);il.Emit(OpCodes.Call,strEq);}else{EmitInt(il,oldWorldValue);if(isLong)il.Emit(OpCodes.Conv_I8);il.Emit(OpCodes.Ceq);}
        il.Emit(OpCodes.Ret);il.Append(extra);il.Emit(OpCodes.Call,texture);il.Emit(OpCodes.Ret);return m;
    }
    void InsertAfter(MethodDefinition m,Instruction at,MethodReference helper){m.Body.GetILProcessor().InsertAfter(at,Instruction.Create(OpCodes.Call,helper));}
    void AddMods(){
        var m=NewMethod("AddExpansionMods62",module.TypeSystem.Void);var il=m.Body.GetILProcessor();
        var cctor=Method(".cctor");var modsField=Field(program,"Mods");var modCtor=mod.Methods.Single(x=>x.IsConstructor&&!x.IsStatic&&!x.HasParameters);
        var add=(MethodReference)cctor.Body.Instructions.First(x=>Operand(x).Contains("List`1<Program/Mod>::Add(!0)")).Operand;
        foreach(var row in NewMods){il.Emit(OpCodes.Ldsfld,modsField);il.Emit(OpCodes.Newobj,modCtor);
            foreach(var pair in new[]{new[]{"Id",row[0]},new[]{"Group","WORLD"},new[]{"Title",row[1]},new[]{"Blurb",row[2]}}){il.Emit(OpCodes.Dup);il.Emit(OpCodes.Ldstr,pair[1]);il.Emit(OpCodes.Stfld,Field(mod,pair[0]));}
            il.Emit(OpCodes.Dup);il.Emit(OpCodes.Ldc_I4_1);il.Emit(OpCodes.Stfld,Field(mod,"Untested"));il.Emit(OpCodes.Callvirt,add);}
        il.Emit(OpCodes.Ret);InsertAfter(cctor,Unique(cctor,x=>x.OpCode==OpCodes.Stsfld&&Operand(x).EndsWith("Program::Mods",StringComparison.Ordinal)),m);
    }
    void AddLocalizedExpansion(){
        string[][] texts={
            new[]{"Gen4 cherry seasons","Cerezos Gen4 por estación","Cerejeiras Gen4 por estação","Cerisiers Gen4 par saison","Gen4-Kirschbäume nach Jahreszeit","Gen4 季節の桜","Gen4 季节樱树"},
            new[]{"Three more seasonal cherry canopy textures, separate trial.","Tres texturas estacionales de copas de cerezo, prueba separada.","Mais três texturas sazonais de copas de cerejeira, teste separado.","Trois textures saisonnières de cimes de cerisiers, test séparé.","Drei weitere saisonale Kirschbaumkronen, separater Test.","季節の桜の樹冠テクスチャ3種の個別テスト。","三种季节樱树树冠纹理，独立测试。"},
            new[]{"Gen4 cherry bark","Corteza de cerezo Gen4","Casca de cerejeira Gen4","Écorce de cerisier Gen4","Gen4-Kirschbaumrinde","Gen4 桜の樹皮","Gen4 樱树树皮"},
            new[]{"Three high-detail cherry trunk and bark textures, separate trial.","Tres texturas detalladas de troncos y corteza de cerezo, prueba separada.","Três texturas detalhadas de troncos e cascas, teste separado.","Trois textures détaillées de troncs et d’écorce, test séparé.","Drei detaillierte Kirschbaumstamm- und Rindentexturen, separater Test.","桜の幹と樹皮の高精細テクスチャ3種の個別テスト。","三种高精度樱树树干和树皮纹理，独立测试。"},
            new[]{"Gen4 tree detail","Detalle de árboles Gen4","Detalhes de árvores Gen4","Détails des arbres Gen4","Gen4-Baumdetails","Gen4 樹木の細部","Gen4 树木细节"},
            new[]{"47 additional tree atlas and bark textures, experimental.","47 texturas adicionales de árboles y corteza, experimental.","47 texturas adicionais de árvores e casca, experimental.","47 textures supplémentaires d’arbres et d’écorce, expérimental.","47 weitere Baum- und Rindentexturen, experimentell.","樹木と樹皮の追加テクスチャ47種、実験的。","47 种额外树木和树皮纹理，实验性。"},
            new[]{"Gen4 groundcover","Vegetación baja Gen4","Vegetação rasteira Gen4","Végétation basse Gen4","Gen4-Bodendecker","Gen4 地表植生","Gen4 地被植物"},
            new[]{"Four high-detail groundcover textures, experimental.","Cuatro texturas detalladas de vegetación baja, experimental.","Quatro texturas detalhadas de vegetação rasteira, experimental.","Quatre textures détaillées de végétation basse, expérimental.","Vier detaillierte Bodendeckertexturen, experimentell.","地表植生の高精細テクスチャ4種、実験的。","四种高精度地被纹理，实验性。"},
            new[]{"Gen4 festival grass","Césped del festival Gen4","Grama do festival Gen4","Herbe du festival Gen4","Gen4-Festivalgras","Gen4 フェスティバルの芝生","Gen4 庆典草地"},
            new[]{"Festival grass surface detail, separate trial.","Detalle del césped del festival, prueba separada.","Detalhes da grama do festival, teste separado.","Détails de l’herbe du festival, test séparé.","Festivalgras-Details, separater Test.","フェスティバルの芝生の細部の個別テスト。","庆典草地表面细节，独立测试。"},
        };
        var m=NewMethod("AddExpansionText62",module.TypeSystem.Void);var il=m.Body.GetILProcessor();var cctor=Method(".cctor");var field=Field(program,"NewText");
        var add=(MethodReference)cctor.Body.Instructions.First(x=>Operand(x).Contains("Dictionary`2<System.String,System.String[]>::Add(!0,!1)")).Operand;
        foreach(var row in texts){il.Emit(OpCodes.Ldsfld,field);il.Emit(OpCodes.Ldstr,row[0]);EmitInt(il,6);il.Emit(OpCodes.Newarr,module.TypeSystem.String);for(int i=0;i<6;i++){il.Emit(OpCodes.Dup);EmitInt(il,i);il.Emit(OpCodes.Ldstr,row[i+1]);il.Emit(OpCodes.Stelem_Ref);}il.Emit(OpCodes.Callvirt,add);}
        il.Emit(OpCodes.Ret);InsertAfter(cctor,Unique(cctor,x=>x.OpCode==OpCodes.Stsfld&&Operand(x).EndsWith("Program::NewText",StringComparison.Ordinal)),m);
    }
    void AddWorldRows(string rowsFile){
        var m=NewMethod("AddExpansionTextures62",module.TypeSystem.Void);var il=m.Body.GetILProcessor();var cctor=Method(".cctor");
        var add=(MethodReference)cctor.Body.Instructions.First(x=>Operand(x).Contains("Dictionary`2<System.String,Program/WorldFile56>::Add(!0,!1)")).Operand;
        var ctor=world.Methods.Single(x=>x.IsConstructor&&!x.IsStatic&&x.Parameters.Count==4);var field=Field(program,"WorldFiles56");var paths=new HashSet<string>(StringComparer.OrdinalIgnoreCase);int count=0;
        var oldPaths=new HashSet<string>(cctor.Body.Instructions.Where(x=>x.OpCode==OpCodes.Ldstr).Select(Operand),StringComparer.OrdinalIgnoreCase);
        foreach(string line in File.ReadAllLines(rowsFile)){if(String.IsNullOrWhiteSpace(line))continue;var row=line.Split('\t');Require(row.Length==5&&ExtraIds.Contains(row[0]),"invalid expansion row");Require(row[2].StartsWith("mediapc/tracks/brio/",StringComparison.Ordinal)&&!row[2].Contains("..")&&!oldPaths.Contains(row[2])&&paths.Add(row[2]),"duplicate or unsafe new path "+row[2]);
            il.Emit(OpCodes.Ldsfld,field);il.Emit(OpCodes.Ldstr,row[2]);il.Emit(OpCodes.Ldstr,row[0]);il.Emit(OpCodes.Ldstr,row[1]);EmitInt(il,Int32.Parse(row[3],CultureInfo.InvariantCulture));il.Emit(OpCodes.Ldstr,row[4]);il.Emit(OpCodes.Newobj,ctor);il.Emit(OpCodes.Callvirt,add);count++;}
        Require(count==newCount-37,"Expansion row count mismatch");il.Emit(OpCodes.Ret);InsertAfter(cctor,Unique(cctor,x=>x.OpCode==OpCodes.Stsfld&&Operand(x).EndsWith("Program::WorldFiles56",StringComparison.Ordinal)),m);
    }
    void PatchSelection(){
        var extra=Method("IsExtra58");strEq=(MethodReference)extra.Body.Instructions.First(x=>Operand(x).Contains("System.String::op_Equality")).Operand;
        var uses=Method("UsesExtras58");contains=(MethodReference)uses.Body.Instructions.First(x=>Operand(x).Contains("Enumerable::Contains")).Operand;
        WriteAny(extra,ExtraIds,strEq,true);WriteAny(uses,ExtraIds,contains,true);
        var allPicked=NewMethod("PickedExpansion62",module.TypeSystem.Boolean);WriteAny(allPicked,ExtraIds,Method("PickedExtra58"),false);
        var refresh=Method("RefreshMap56");int n=UniqueIndex(refresh,x=>x.OpCode==OpCodes.Ldstr&&Operand(x)=="plants4");var il=refresh.Body.Instructions;
        Require(Operand(il[n+1]).Contains("PickedExtra58")&&il[n+2].OpCode.FlowControl==FlowControl.Cond_Branch&&Operand(il[n+3])=="ground4"&&Operand(il[n+4]).Contains("PickedExtra58"),"RefreshMap56 layout differs");
        Set(il[n],OpCodes.Call,allPicked);for(int j=1;j<=4;j++)Nop(il[n+j]);
        var left=NewMethod("FoliageColumn62",module.TypeSystem.Boolean,module.TypeSystem.String);WriteAny(left,new[]{"plants4","cherry62","bark62","trees62"},strEq,true);
        var assemble=Method("Assemble56");n=UniqueIndex(assemble,x=>x.OpCode==OpCodes.Ldstr&&Operand(x)=="plants4");il=assemble.Body.Instructions;
        Require(Operand(il[n+1]).Contains("op_Equality"),"Assemble56 layout differs");Nop(il[n]);Set(il[n+1],OpCodes.Call,left);
    }
    void PatchValidation(){
        var len=NumOr("TextureLength62",module.TypeSystem.Int64,OldTextureSize,newSize,true);
        var count=NumOr("TextureCount62",module.TypeSystem.Int32,37,newCount,false);
        var hash=NewMethod("TextureHash62",module.TypeSystem.Boolean,module.TypeSystem.String);WriteAny(hash,new[]{OldTextureHash,newHash},strEq,true);
        var worldLen=WorldCheck("WorldLength62",module.TypeSystem.Int64,WorldSize,len,true,false);
        var worldHash=WorldCheck("WorldHash62",module.TypeSystem.String,0,hash,false,true);
        var worldCount=WorldCheck("WorldCount62",module.TypeSystem.Int32,145,count,false,false);
        var load=Method("LoadWorldGroup58");var ins=load.Body.Instructions;
        int n=UniqueIndex(load,x=>IsInt(x,OldTextureSize));Require(IsInt(ins[n-3],WorldSize)&&ins[n-5].OpCode==OpCodes.Ldarg_1&&ins[n+2].OpCode==OpCodes.Beq_S,"world size validation differs");
        Set(ins[n-4],OpCodes.Call,worldLen);for(int j=n-3;j<=n+1;j++)Nop(ins[j]);ins[n+2].OpCode=OpCodes.Brtrue_S;
        n=UniqueIndex(load,x=>x.OpCode==OpCodes.Ldstr&&Operand(x)==OldTextureHash);Require(Operand(ins[n-2])==WorldHash&&ins[n-4].OpCode==OpCodes.Ldarg_1&&ins[n+2].OpCode==OpCodes.Brfalse_S,"world hash validation differs");
        Set(ins[n-3],OpCodes.Call,worldHash);for(int j=n-2;j<=n+1;j++)Nop(ins[j]);ins[n+2].OpCode=OpCodes.Brtrue_S;
        n=UniqueIndex(load,x=>IsInt(x,37));Require(IsInt(ins[n-2],145)&&ins[n-4].OpCode==OpCodes.Ldarg_1&&ins[n+1].OpCode==OpCodes.Beq_S,"world count validation differs");
        Set(ins[n-3],OpCodes.Call,worldCount);for(int j=n-2;j<=n;j++)Nop(ins[j]);ins[n+1].OpCode=OpCodes.Brtrue_S;
        var member=Method("TextureMember58");ins=member.Body.Instructions;
        var constants=ins.Where(x=>IsInt(x,OldTextureSize)).ToList();Require(constants.Count==2,"texture member length checks differ");
        var first=constants[0];n=ins.IndexOf(first);Require(ins[n+2].OpCode==OpCodes.Beq_S,"texture length branch differs");var getLength=(MethodReference)ins[n-1].Operand;
        Set(first,OpCodes.Call,len);Nop(ins[n+1]);ins[n+2].OpCode=OpCodes.Brtrue_S;
        n=ins.IndexOf(constants[1]);Set(ins[n],OpCodes.Ldarg_0,null);Set(ins[n+1],OpCodes.Callvirt,getLength);
        n=UniqueIndex(member,x=>x.OpCode==OpCodes.Ldstr&&Operand(x)==OldTextureHash);Require(Operand(ins[n+1]).Contains("op_Equality"),"texture hash branch differs");Set(ins[n],OpCodes.Call,hash);Nop(ins[n+1]);
        var expansion=Method("ExpansionMember58");ins=expansion.Body.Instructions;n=UniqueIndex(expansion,x=>IsInt(x,OldTextureSize));Require(ins[n+2].OpCode==OpCodes.Beq_S,"expansion member length branch differs");Set(ins[n],OpCodes.Call,len);Nop(ins[n+1]);ins[n+2].OpCode=OpCodes.Brtrue_S;
        var extract=Method("ExtrasMember58");Set(Unique(extract,x=>IsInt(x,OldTextureSize)),OpCodes.Ldc_I4,newSize);
        int limits=0;foreach(string name in new[]{"ReadRar57","SelectedArchive58","BoundZip58","ExtrasMember58","ReadCore58"})foreach(var x in Method(name).Body.Instructions.Where(x=>IsInt(x,OldLimit))){Set(x,OpCodes.Ldc_I4,newLimit);limits++;}Require(limits==6,"archive bounds count differs: "+limits);
    }
    static byte[] ReplaceAscii(byte[] data,string before,string after,out int replacements){
        byte[] a=Encoding.ASCII.GetBytes(before),b=Encoding.ASCII.GetBytes(after);Require(a.Length==b.Length,"stamp length differs");replacements=0;
        for(int i=0;i<=data.Length-a.Length;i++){bool yes=true;for(int j=0;j<a.Length;j++)if(data[i+j]!=a[j]){yes=false;break;}if(yes){Buffer.BlockCopy(b,0,data,i,b.Length);replacements++;i+=a.Length-1;}}
        return data;
    }
    void PatchResources(string listFile){
        var input=File.ReadAllLines(listFile).Where(x=>!String.IsNullOrWhiteSpace(x)).Select(x=>x.Split('\t')).ToDictionary(x=>x[0],x=>x);
        int patched=0,stamps=0,version=0;
        for(int index=0;index<module.Resources.Count;index++){
            var res=module.Resources[index] as EmbeddedResource;if(res==null)continue;byte[] raw=null;string[] row;
            if(input.TryGetValue(res.Name,out row)){raw=res.GetResourceData();Require(Hash(raw)==row[1].ToUpperInvariant(),"resource base hash mismatch: "+res.Name);raw=File.ReadAllBytes(row[2]);Require(Hash(raw)==row[3].ToUpperInvariant(),"candidate resource hash mismatch: "+res.Name);patched++;}
            if(res.Name=="ver"){raw=res.GetResourceData();Require(Encoding.ASCII.GetString(raw)=="61","embedded version differs");raw=Encoding.ASCII.GetBytes("62");version++;}
            if(res.Name.EndsWith(".xaml",StringComparison.OrdinalIgnoreCase)||res.Name.EndsWith(".xml",StringComparison.OrdinalIgnoreCase)){
                if(raw==null)raw=res.GetResourceData();int n;ReplaceAscii(raw,"5.4.5","5.4.6",out n);stamps+=n;if(n==0&&!input.ContainsKey(res.Name))raw=null;}
            if(raw!=null)module.Resources[index]=new EmbeddedResource(res.Name,res.Attributes,raw);
        }
        Require(patched==5&&version==1&&stamps>0,"unexpected resource patch counts");Console.WriteLine("Replaced {0} marker resources, updated {1} textual version stamps",patched,stamps);
        foreach(var t in module.Types.SelectMany(Types))foreach(var m in t.Methods.Where(x=>x.HasBody))foreach(var i in m.Body.Instructions.Where(x=>x.OpCode==OpCodes.Ldstr&&Operand(x).Contains("5.4.5")))i.Operand=Operand(i).Replace("5.4.5","5.4.6");
        module.Assembly.Name.Version=new Version(5,4,6,62);
        foreach(var a in module.Assembly.CustomAttributes){for(int i=0;i<a.ConstructorArguments.Count;i++){var arg=a.ConstructorArguments[i];var s=arg.Value as string;if(s!=null&&s.Contains("5.4.5"))a.ConstructorArguments[i]=new CustomAttributeArgument(arg.Type,s.Replace("5.4.5.61","5.4.6.62").Replace("5.4.5","5.4.6"));}}
    }
    static IEnumerable<TypeDefinition> Types(TypeDefinition t){yield return t;foreach(var n in t.NestedTypes.SelectMany(Types))yield return n;}
    void Run(string[] args){
        Require(args.Length==7,"input output resource.tsv rows.tsv size hash count");var inputHash=Hash(File.ReadAllBytes(args[0]));Require(inputHash==LightSha||inputHash==FullSha,"input differs from signed public Build 61");
        newSize=Int32.Parse(args[4],CultureInfo.InvariantCulture);newHash=args[5].ToUpperInvariant();newCount=Int32.Parse(args[6],CultureInfo.InvariantCulture);Require(newCount==95&&newSize>OldTextureSize&&newHash.Length==64,"bad expanded pack metadata");
        newLimit=checked((int)Math.Max(OldLimit,(long)newSize+471405605+33554432));
        using(var a=AssemblyDefinition.ReadAssembly(args[0],new ReaderParameters{ReadingMode=ReadingMode.Immediate})){module=a.MainModule;program=module.Types.Single(x=>x.Name=="Program");mod=program.NestedTypes.Single(x=>x.Name=="Mod");world=program.NestedTypes.Single(x=>x.Name=="WorldFile56");
            PatchSelection();AddMods();AddLocalizedExpansion();AddWorldRows(args[3]);PatchValidation();PatchResources(args[2]);a.Write(args[1]);}
        Console.WriteLine("Build 62 patched: "+args[1]+" SHA256 "+Hash(File.ReadAllBytes(args[1])));Console.WriteLine("Pack bounds protected by exact old/new sizes, hashes and counts; archive limit "+newLimit);
    }
}

