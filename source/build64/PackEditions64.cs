using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;
class PackEditions64 {
 const string SourceHash="16B45382B979FA81DA96594BE117ED8178733816CE96D4AC6DBC14F73406E7A2";
 static readonly string[] Extras={"plants4","ground4","cherry62","bark62","trees62","cover62","grass62"};
 ModuleDefinition module;TypeDefinition program;bool full;
 static string S(Instruction i){return i.Operand==null?"":i.Operand.ToString();}
 static void Check(bool b,string text){if(!b)throw new InvalidDataException(text);}
 static string Hash(byte[] bytes){using(var s=SHA256.Create())return BitConverter.ToString(s.ComputeHash(bytes)).Replace("-","");}
 MethodDefinition M(string name){return program.Methods.Single(x=>x.Name==name);}
 FieldDefinition F(string name){return program.Fields.Single(x=>x.Name==name);}
 MethodReference Ref(MethodDefinition m,string s){return (MethodReference)m.Body.Instructions.First(x=>x.Operand is MethodReference&&S(x).Contains(s)).Operand;}
 void Reset(MethodDefinition m){m.Body=new MethodBody(m);}
 MethodDefinition New(string name,TypeReference ret,params TypeReference[] args){var m=new MethodDefinition(name,MethodAttributes.Private|MethodAttributes.Static|MethodAttributes.HideBySig,ret);foreach(var a in args)m.Parameters.Add(new ParameterDefinition(a));m.Body=new MethodBody(m);program.Methods.Add(m);return m;}
 void Before(MethodDefinition m,Instruction target,params Instruction[] values){var il=m.Body.GetILProcessor();foreach(var i in values)il.InsertBefore(target,i);}
 void Prepend(MethodDefinition m,params Instruction[] values){Before(m,m.Body.Instructions[0],values);}
 void Locale(string name,string[] values){Check(values.Length==7,"language count");var m=New(name,module.TypeSystem.String);var il=m.Body.GetILProcessor();il.Emit(OpCodes.Ldc_I4,7);il.Emit(OpCodes.Newarr,module.TypeSystem.String);for(int i=0;i<7;i++){il.Emit(OpCodes.Dup);il.Emit(OpCodes.Ldc_I4,i);il.Emit(OpCodes.Ldstr,values[i]);il.Emit(OpCodes.Stelem_Ref);}il.Emit(OpCodes.Call,M("M58"));il.Emit(OpCodes.Ret);}
 void Classify(){
  var cctor=M(".cctor");var flag=cctor.Body.Instructions.Single(i=>i.OpCode==OpCodes.Stsfld&&S(i).EndsWith("Program::Full58"));var prior=cctor.Body.Instructions[cctor.Body.Instructions.IndexOf(flag)-1];Check(prior.OpCode==OpCodes.Ldc_I4_0,"edition flag differs");prior.OpCode=full?OpCodes.Ldc_I4_1:OpCodes.Ldc_I4_0;
  var wants=M("WantsMap56");var eq=Ref(wants,"System.String::op_Equality");Reset(wants);var il=wants.Body.GetILProcessor();il.Emit(OpCodes.Ldsfld,F("Full58"));il.Emit(OpCodes.Ldsfld,F("PendingMap"));il.Emit(OpCodes.Ldstr,"terrain");il.Emit(OpCodes.Call,eq);il.Emit(OpCodes.And);il.Emit(OpCodes.Ret);
  var choose=M("ChooseMap56");var use=choose.Body.Instructions.Single(i=>i.OpCode==OpCodes.Ldarg_1);use.OpCode=OpCodes.Ldsfld;use.Operand=F("Full58");
  var source=M("FindSource57");Reset(source);il=source.Body.GetILProcessor();if(full){il.Emit(OpCodes.Call,M("get_FolderMaps58"));il.Emit(OpCodes.Ldstr,"Gen4.zip");il.Emit(OpCodes.Call,module.ImportReference(typeof(Path).GetMethod("Combine",new[]{typeof(string),typeof(string)})));}else il.Emit(OpCodes.Ldnull);il.Emit(OpCodes.Ret);
  var sources=M("Sources58");Reset(sources);il=sources.Body.GetILProcessor();il.Emit(full?OpCodes.Ldc_I4_1:OpCodes.Ldc_I4_0);il.Emit(OpCodes.Newarr,module.TypeSystem.String);if(full){il.Emit(OpCodes.Dup);il.Emit(OpCodes.Ldc_I4_0);il.Emit(OpCodes.Call,source);il.Emit(OpCodes.Stelem_Ref);}il.Emit(OpCodes.Ret);
  var setSource=M("SetMapSource57");Reset(setSource);il=setSource.Body.GetILProcessor();il.Emit(OpCodes.Call,source);il.Emit(OpCodes.Stsfld,F("PendingSource57"));il.Emit(OpCodes.Ret);
  var toggle=M("ToggleMap57");Reset(toggle);toggle.Body.GetILProcessor().Emit(OpCodes.Ret);
  // Keep prior receipts for upgrade/rollback. Enforce edition on the desired selection rather than changing existing records.
  var apply=M("ApplyValidated");var first=apply.Body.Instructions[0];var remove=Ref(choose,"List`1<System.String>::Remove(!0)");var normalize=New("EditionSelection64",module.TypeSystem.Void,apply.Parameters[0].ParameterType);il=normalize.Body.GetILProcessor();il.Emit(OpCodes.Ldsfld,F("Full58"));il.Emit(OpCodes.Stsfld,F("PendingMapHD56"));il.Emit(OpCodes.Call,source);il.Emit(OpCodes.Stsfld,F("PendingSource57"));if(!full){foreach(var id in Extras){il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldstr,id);il.Emit(OpCodes.Callvirt,remove);il.Emit(OpCodes.Pop);}}il.Emit(OpCodes.Ret);Prepend(apply,Instruction.Create(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Call,normalize));
  if(!full){var has=M("HasExtras58");Reset(has);il=has.Body.GetILProcessor();il.Emit(OpCodes.Ldc_I4_0);il.Emit(OpCodes.Ret);}
 }
 void Ui(){
  Locale("FullIncluded64",new[]{"Included in Full","Incluido en Full","Incluído no Full","Inclus dans Full","In Full enthalten","Full に含まれます","Full 版包含"});
  Locale("Included64",new[]{"Included","Incluido","Incluído","Inclus","Enthalten","同梱","已包含"});
  Locale("Installed64",new[]{"Installed","Instalado","Instalado","Installé","Installiert","導入済み","已安装"});
  Locale("Checking64",new[]{"Checking included map…","Verificando mapa incluido…","Verificando mapa incluído…","Vérification de la carte incluse…","Enthaltene Karte wird geprüft…","同梱マップを確認中…","正在检查附带地图…"});
  Locale("Missing64",new[]{"Re-extract Full","Vuelve a extraer Full","Extraia Full novamente","Réextrayez Full","Full erneut entpacken","Full を再展開してください","请重新解压 Full"});
  var refresh=M("RefreshMap56");var enabled=Ref(refresh,"UIElement::set_IsEnabled");var checkedSet=Ref(refresh,"ToggleButton::set_IsChecked");var nullable=Ref(refresh,"Nullable`1<System.Boolean>::.ctor");var visibility=Ref(refresh,"UIElement::set_Visibility");var textSet=Ref(refresh,"TextBlock::set_Text");var tooltip=Ref(refresh,"FrameworkElement::set_ToolTip");var opacity=Ref(refresh,"UIElement::set_Opacity");
  var editionUi=New("EditionMapUi64",module.TypeSystem.Void);var il=editionUi.Body.GetILProcessor();var status=new VariableDefinition(module.TypeSystem.String);editionUi.Body.Variables.Add(status);editionUi.Body.InitLocals=true;
  if(!full){il.Emit(OpCodes.Call,M("FullIncluded64"));}else{var included=Instruction.Create(OpCodes.Call,M("Included64"));var installed=Instruction.Create(OpCodes.Call,M("Installed64"));var missing=Instruction.Create(OpCodes.Call,M("Missing64"));var notChecking=Instruction.Create(OpCodes.Ldsfld,F("HasPack58"));var done=Instruction.Create(OpCodes.Stloc,status);il.Emit(OpCodes.Ldsfld,F("Checking58"));il.Emit(OpCodes.Brfalse,notChecking);il.Emit(OpCodes.Call,M("Checking64"));il.Emit(OpCodes.Br,done);il.Append(notChecking);il.Emit(OpCodes.Brfalse,missing);il.Emit(OpCodes.Ldsfld,F("Installed58"));il.Emit(OpCodes.Brtrue,installed);il.Append(included);il.Emit(OpCodes.Br,done);il.Append(installed);il.Emit(OpCodes.Br,done);il.Append(missing);il.Append(done);il.Emit(OpCodes.Ldloc,status);}
  il.Emit(OpCodes.Stloc,status);
  il.Emit(OpCodes.Ldsfld,F("MapBox56"));il.Emit(OpCodes.Ldc_I4_0);il.Emit(OpCodes.Callvirt,enabled);
  il.Emit(OpCodes.Ldsfld,F("MapBox56"));il.Emit(OpCodes.Ldloc,status);il.Emit(OpCodes.Callvirt,tooltip);
  il.Emit(OpCodes.Ldsfld,F("MapCaption56"));il.Emit(OpCodes.Ldloc,status);il.Emit(OpCodes.Callvirt,tooltip);
  il.Emit(OpCodes.Ldsfld,F("MapCaption56"));il.Emit(OpCodes.Ldc_R8,full?1.0:0.7);il.Emit(OpCodes.Callvirt,opacity);
  il.Emit(OpCodes.Ldsfld,F("MapName57"));il.Emit(OpCodes.Ldloc,status);il.Emit(OpCodes.Callvirt,textSet);il.Emit(OpCodes.Ldsfld,F("MapName57"));il.Emit(OpCodes.Ldloc,status);il.Emit(OpCodes.Callvirt,tooltip);
  foreach(var name in new[]{"MapBrowse57","RescanMap58","OpenFolder58","FullMap58"}){il.Emit(OpCodes.Ldsfld,F(name));il.Emit(OpCodes.Ldc_I4_2);il.Emit(OpCodes.Callvirt,visibility);}il.Emit(OpCodes.Ret);
  // Select the edition's HD setting before the existing row computes its checked state.
  var pending=refresh.Body.Instructions.First(x=>x.OpCode==OpCodes.Ldsfld&&S(x).EndsWith("Program::PendingMapHD56"));pending.Operand=F("Full58");
  var last=refresh.Body.Instructions.Last();Check(last.OpCode==OpCodes.Ret,"map refresh return");Before(refresh,last,Instruction.Create(OpCodes.Call,editionUi));
  // Normalize pending source on each normal UI refresh, including when a saved 5.4.7 profile is imported.
  var update=M("UpdateButton");var normalize=New("EditionUiSelection64",module.TypeSystem.Void);il=normalize.Body.GetILProcessor();il.Emit(OpCodes.Ldsfld,F("Full58"));il.Emit(OpCodes.Stsfld,F("PendingMapHD56"));il.Emit(OpCodes.Call,M("FindSource57"));il.Emit(OpCodes.Stsfld,F("PendingSource57"));
  if(!full){var checkType=F("MapBox56").FieldType;var cb=new VariableDefinition(checkType);var wasSelecting=new VariableDefinition(module.TypeSystem.Boolean);normalize.Body.Variables.Add(cb);normalize.Body.Variables.Add(wasSelecting);normalize.Body.InitLocals=true;var tryGet=Ref(refresh,"Dictionary`2<System.String,System.Windows.Controls.CheckBox>::TryGetValue");il.Emit(OpCodes.Ldsfld,F("Selecting"));il.Emit(OpCodes.Stloc,wasSelecting);il.Emit(OpCodes.Ldc_I4_1);il.Emit(OpCodes.Stsfld,F("Selecting"));foreach(var id in Extras){var next=Instruction.Create(OpCodes.Nop);il.Emit(OpCodes.Ldsfld,F("Checks"));il.Emit(OpCodes.Ldstr,id);il.Emit(OpCodes.Ldloca,cb);il.Emit(OpCodes.Callvirt,tryGet);il.Emit(OpCodes.Brfalse,next);il.Emit(OpCodes.Ldloc,cb);il.Emit(OpCodes.Ldc_I4_0);il.Emit(OpCodes.Callvirt,enabled);il.Emit(OpCodes.Ldloc,cb);il.Emit(OpCodes.Ldc_I4_0);il.Emit(OpCodes.Newobj,nullable);il.Emit(OpCodes.Callvirt,checkedSet);il.Append(next);}il.Emit(OpCodes.Ldloc,wasSelecting);il.Emit(OpCodes.Stsfld,F("Selecting"));}
  il.Emit(OpCodes.Ret);Prepend(update,Instruction.Create(OpCodes.Call,normalize));
  // Description rows are always explicit in Light; Full retains their existing functional descriptions.
  if(!full){var worldText=M("WorldText58");var mod=program.NestedTypes.Single(x=>x.Name=="Mod");var concat=Ref(worldText,"String::Concat(System.String,System.String,System.String)");Reset(worldText);worldText.Body.InitLocals=true;var desc=new VariableDefinition(module.TypeSystem.String);worldText.Body.Variables.Add(desc);il=worldText.Body.GetILProcessor();var normal=Instruction.Create(OpCodes.Ldloc,desc);il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldfld,mod.Fields.Single(x=>x.Name=="Blurb"));il.Emit(OpCodes.Call,M("T"));il.Emit(OpCodes.Stloc,desc);il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldfld,mod.Fields.Single(x=>x.Name=="Id"));il.Emit(OpCodes.Call,M("IsExtra58"));il.Emit(OpCodes.Brfalse,normal);il.Emit(OpCodes.Ldloc,desc);il.Emit(OpCodes.Ldstr,"\n");il.Emit(OpCodes.Call,M("FullIncluded64"));il.Emit(OpCodes.Call,concat);il.Emit(OpCodes.Ret);il.Append(normal);il.Emit(OpCodes.Ret);}
 }

 void Card(string resourceDir){
  int changed=0;
  for(int i=0;i<module.Resources.Count;i++){
   var r=module.Resources[i] as EmbeddedResource;
   if(r==null||!r.Name.EndsWith("/A_Hud.xaml",StringComparison.OrdinalIgnoreCase))continue;
   var bytes=File.ReadAllBytes(Path.Combine(resourceDir,"A_Hud.xaml"));
   module.Resources[i]=new EmbeddedResource(r.Name,r.Attributes,bytes);changed++;
  }
  Check(changed==1,"Driving card resource missing");
  var score=M("SlideSkill").Body.Instructions.Single(i=>i.OpCode==OpCodes.Ldstr&&S(i).Contains("ScaleX=\"1.9\" ScaleY=\"1.72\""));
  score.Operand=S(score).Replace("ScaleX=\"1.9\" ScaleY=\"1.72\"","ScaleX=\"1.52\" ScaleY=\"1.376\"");
  if(full){
   foreach(var name in new[]{"BuildWindow","SetupHead","SplashLinks58"})
    foreach(var i in M(name).Body.Instructions.Where(i=>i.OpCode==OpCodes.Ldstr&&(S(i)=="Light"||S(i).EndsWith("·  Light"))))
     i.Operand=S(i)=="Light"?"Full":S(i).Substring(0,S(i).Length-5)+"Full";
   const string oldText="Cell-shade Gen2 terrain minimap, with every HUD piece placed and sized.";
   const string newText="Gen4 HD terrain minimap, with every HUD piece placed and sized.";
   foreach(var m in program.Methods.Where(m=>m.HasBody))
    foreach(var i in m.Body.Instructions.Where(i=>i.OpCode==OpCodes.Ldstr&&S(i).Contains(oldText)))
     i.Operand=S(i).Replace(oldText,newText);
  }
 }
 void Run(string[] args){Check(args.Length==4,"input output light/full card resources");Check(Hash(File.ReadAllBytes(args[0]))==SourceHash,"Build64 source hash mismatch");full=args[2]=="full";Check(full||args[2]=="light","unknown edition");using(var a=AssemblyDefinition.ReadAssembly(args[0],new ReaderParameters{ReadingMode=ReadingMode.Immediate})){module=a.MainModule;program=module.Types.Single(x=>x.Name=="Program");Classify();Ui();Card(args[3]);a.Write(args[1]);}Console.WriteLine("Edition packaged: "+args[2]);}
 static int Main(string[] args){try{new PackEditions64().Run(args);return 0;}catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}

