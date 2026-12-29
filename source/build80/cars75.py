"""Build 75: the list now comes from badge75/cars75.json (wider lens and badge rules, see badge75/cars75.py).
Car changes of 6.0.0.74: black badges that also blacken chrome, black chrome on the Skyline and Fairlady, smoked tails for the
cars that had none, lightly smoked front lights. Puts the list from badge-work/cars74.json into both installers and adds the row.
Run after badges.py. Running it again replaces the list and changes nothing else."""
import json,re,base64,gzip,struct,io,sys,zipfile
from pathlib import Path
H=Path(__file__).resolve().parent; B=H/'badge75'; sys.path.insert(0,str(B)); sys.path.insert(0,str(B/'lib'))
from cars74 import build,black,sha,G,mats
SRC=Path(sys.argv[1]) if len(sys.argv)>1 else H.parent/'src'
X=json.load(open(B/'cars75.json')); old={v['car']:v for v in json.load(open(B/'catalog73.json'))}; slug=lambda c:re.sub('[^a-z0-9]','',c.lower())
CH={'NIS_Fairlady432Z_69':('chrome60fairlady','VML-NISFairlady432Z69Smoke'),'NIS_Skyline2000GTR_71':('chrome60skyline','VML-NISSkyline2000GTR71Smoke')}
V=[];seen={}
for car,st,g in X:
    for k in('badges','chrome','tails','lights'):
        if not g[k]: continue
        if k=='badges':
            o=old.get(car); i,e=(o['id'],o['ext']) if o else ('badge61'+slug(car),'VHO-Emblems-'+car)
            if o: assert o['stock']==st,car
        elif k=='chrome': i,e=CH[car]
        elif k=='tails': i,e='smoke74'+slug(car),'VHO-Tails-'+car+'-Smoke'
        else: i,e='head74'+slug(car),'VHO-FrontLights-'+car
        for f in g[k]: q=(car.lower(),f['member'].lower()); assert q not in seen,(q,seen[q],i); seen[q]=i
        V.append((i,car,e,st,g[k]))
assert len({v[0] for v in V})==len(V); N=len(V)
o=io.BytesIO(); I=lambda n:o.write(struct.pack('<i',n))
def T(s):
    b=s.encode('utf-8'); n=len(b)
    while n>127: o.write(bytes([n&127|128])); n>>=7
    o.write(bytes([n])+b)
I(N)
for v in V:
    for s in v[:4]: T(s)
    I(len(v[4]))
    for f in v[4]:
        for k in('member','inp','out','prev'): T(f[k])
        I(f['len']); I(len(f['edits']))
        for a,r,x in f['edits']: I(a);I(r);T(x)
blob=base64.b64encode(gzip.compress(o.getvalue(),9,mtime=0)).decode()
n={k:sum(bool(x[2][k]) for x in X) for k in('badges','tails','lights')}
OLDT={q[1] for b in re.split(r'new Vehicle\(',''.join(l for l in (SRC/'Full.6.0.cs').read_text(encoding='utf-8-sig').splitlines(True) if len(l)<500000))[1:] for q in [re.match(r'"([^"]+)", "([^"]+)", "([^"]+)"',b)] if q and q[3].endswith('Smoke')}; assert len(OLDT)==107,len(OLDT)
TAILS=len(OLDT|{x[0] for x in X if x[2]['tails']})
def one(s,a,b):
    assert s.count(a)==1,(s.count(a),a[:100]); return s.replace(a,b)
def rims(s):
    """chrome rims inside files the Smoked tails switch owns on the Skyline and Fairlady"""
    for car,_,g in X:
        for m,inp,ids in g['rims']:
            z=zipfile.ZipFile(G+car+'.zip'); d=z.read(m); assert sha(d)==inp
            q=re.compile(r'new VehicleFile\("'+re.escape(m)+r'", "'+inp+r'", "([0-9A-F]{64})", (?:"([0-9A-F]{64})", )?(\d+)((?:, new MaterialEdit\(\d+, \d+, "[^"]*"\))+)\)'); h=q.findall(s); assert len(h)==1,(m,len(h))
            out,prev,_,ed=h[0]; r=bytearray();p=0
            for a,k,x in re.findall(r'MaterialEdit\((\d+), (\d+), "([^"]*)"\)',ed): a,k=int(a),int(k); r+=d[p:a]+base64.b64decode(x); p=a+k
            r=bytes(r+d[p:]); assert sha(r)==out
            if prev: continue
            f,_=build(r,{i:black for i in ids}); A,C=mats(d),mats(f); W={i:c for i,(a,b) in enumerate(zip(A,C)) if a[4] and (c:=f[b[4][0]:b[4][0]+b[4][1]])!=d[a[4][0]:a[4][0]+a[4][1]]}
            f2,E=build(d,{i:(lambda _,w=w:w) for i,w in W.items()}); assert f2==f
            s=q.sub(lambda _:'new VehicleFile("%s", "%s", "%s", "%s", %d%s)'%(m,inp,sha(f),out,len(f),''.join(', new MaterialEdit(%d, %d, "%s")'%(a,k,base64.b64encode(x).decode()) for a,k,x in E)),s)
    return s
MAKES={'343':'343 Industries','AC':'Alumicraft','AH':'Austin-Healey','APO':'Apollo','ARI':'Ariel','AZM':'Autozam','BAC':'BAC','CAN':'Can-Am','CIT':'Citroën','DAT':'Datsun','DEL':'DeLorean','DET':'De Tomaso','EUN':'Eunos','EXO':'Exomotive','FIA':'Fiat','FUN':'Funco','GIN':'Ginetta','GMA':'GMA','HEN':'Hennessey','HOL':'Holden','JIM':'Jimco','KTM':'KTM','LIN':'Lincoln','LUC':'Lucid','MEY':'Meyers','MG':'MG','NOB':'Noble','OPE':'Opel','PEE':'Peel','PEN':'Penhall','POL':'Polaris','RAD':'Radical','REL':'Reliant','RIM':'Rimac','RJ':'RJ Anderson','SAL':'Saleen','SHE':'Shelby','SIE':'Sierra Cars','SUN':'Sunbeam','TVR':'TVR','ULT':'Ultima','VAU':'Vauxhall','VIP':'SRT','WUL':'Wuling','ZEN':'Zenvo'}
MAKES['PG']='Traffic'   # the game's own traffic trucks and buses
def page(s,n):
    """the car options page: the car list stays shut until it is opened, one line per make with its real name, translated counts"""
    s=s.replace('		box.Checked += delegate { details.IsExpanded = true; };\n','')
    s=s.replace('StackPanel makes = new StackPanel(); details.Content = makes;','StackPanel makes = new StackPanel(); details.Content = new ScrollViewer { Content = makes, MaxHeight = 260, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };')
    s=s.replace("CarsIn(\"tails\").GroupBy(v => v.Car.Split('_')[0]).OrderBy(g => g.Key)","CarsIn(\"tails\").GroupBy(v => v.Car.StartsWith(\"CHR_Cuda\", StringComparison.OrdinalIgnoreCase) ? \"PLY\" : v.Car.Split('_')[0].ToUpperInvariant()).OrderBy(g => makeNames.ContainsKey(g.Key) ? makeNames[g.Key] : g.Key, StringComparer.OrdinalIgnoreCase)")
    s=s.replace("GroupBy(v => v.Car.Split('_')[0].ToUpperInvariant())","GroupBy(v => v.Car.StartsWith(\"CHR_Cuda\", StringComparison.OrdinalIgnoreCase) ? \"PLY\" : v.Car.Split('_')[0].ToUpperInvariant())").replace(', { "CHR", "Chrysler" }','')
    w='details.Content = new ScrollViewer { Content = makes, MaxHeight = 260, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };'
    s=s.replace(w,'ScrollViewer roll = new ScrollViewer { Content = makes, MaxHeight = 260, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }; details.Content = roll;\n		roll.PreviewMouseWheel += delegate(object o, MouseWheelEventArgs e) { if (e.Delta < 0 ? roll.VerticalOffset >= roll.ScrollableHeight : roll.VerticalOffset <= 0) { ScrollViewer page = Find<ScrollViewer>("ListScroll"); e.Handled = true; page.ScrollToVerticalOffset(page.VerticalOffset - e.Delta * 0.4); } }; // at its end the wheel moves the page')
    s=s.replace('ScrollToVerticalOffset(page.VerticalOffset - e.Delta); }','ScrollToVerticalOffset(page.VerticalOffset - e.Delta * 0.4); }') # same step as the rest of the page
    a='Expander details = new Expander { Header = "Supported cars", Foreground = Brush("#BEB3DB"), Margin = new Thickness(10,5,0,0) };\n'
    if a in s: s=one(s,a,a.replace('Header = "Supported cars", ','')+'		UiText(delegate { details.Header = T("Supported cars"); });\n')
    i=s.index('var makeNames = '); j=s.index('\n',i); L=s[i:j]; have=set(re.findall(r'\{ "([^"]+)", "',L)); add=''.join(', { "%s", "%s" }'%q for q in sorted(MAKES.items()) if q[0] not in have); k=L.rindex(' };'); s=s[:i]+L[:k]+add+L[k:]+s[j:]
    pre={x[0].split('_')[0].upper() for x in X if x[2]['tails']}; have|=set(MAKES)|{'CHR'}; assert pre<=have,pre-have
    W=['variantes','variantes','variantes','Varianten','種類','款']; T1=['Tinte ligero. ','Tonalidade leve. ','Teinte légère. ','Leicht getönt. ','薄いスモーク。','轻度着色。']; c=lambda k:[('%d %s.'%(k,w)) if i<4 else '%d%s。'%(k,w) for i,w in enumerate(W)]
    E=[('%d variants.'%v,c(v)) for v in(n['badges'],TAILS)]+[('Lightly tinted. %d variants.'%n['lights'],[a+b for a,b in zip(T1,c(n['lights']))])]
    E+=[('Black badges',['Emblemas negros','Emblemas pretos','Logos noirs','Schwarze Embleme','ブラックエンブレム','黑色车标']),('Supported cars',['Autos compatibles','Carros compatíveis','Voitures compatibles','Unterstützte Autos','対応車種','支持的车辆']),('Reworked dashboards',['Tableros rediseñados','Painéis redesenhados','Tableaux de bord retravaillés','Überarbeitete Armaturen','改良メーターパネル','重制仪表盘'])]
    B=''.join('			{ "%s", new string[6] { %s } }, // VHO_Counts74\n'%(k,', '.join('"%s"'%q for q in v)) for k,v in E)
    s=''.join(q for q in s.splitlines(True) if not q.endswith('// VHO_Counts74\n')); a='			{\n				"Smoked front lights",\n'; return one(s,a,B+a)
for ed in('Full','Light'):
    p=SRC/(ed+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in raw else '\n'; s=raw.replace('\r\n','\n')
    i=s.index('Vehicle[] Definitions61()'); m=re.compile(r'FromBase64String\("([A-Za-z0-9+/=]+)"').search(s,i); s=s[:m.start(1)]+blob+s[m.end(1):]
    s,k=re.subn(r'if \(num != \d+\) // VHO_Badges74','if (num != %d) // VHO_Badges74'%N,s); assert k==1
    if 'VHO_Cars74' not in s:
        s=one(s,'				list.Add(new Vehicle(id, text, externalId, stock, array));\n				Mods.Add(new Mod\n','				list.Add(new Vehicle(id, text, externalId, stock, array));\n				if (id.StartsWith("chrome60", StringComparison.Ordinal)) continue; // VHO_Cars74: has its own entry\n				Mods.Add(new Mod\n')
        s=one(s,'return new Vehicle[116]','return new Vehicle[114]')
        for f in('fairlady','skyline'):
            s=one(s,'			Chrome60_chrome60%s(),\n'%f,''); s,k=re.subn(r'\tprivate static Vehicle Chrome60_chrome60%s\(\)\n\t\{\n[^\n]*\n\t\}\n\n?'%f,'',s); assert k==1
        s=one(s,'		if (BadgeId61(v.Id))\n		{\n			return group == "badges";\n','		if (v.Id.StartsWith("head74", StringComparison.Ordinal)) return group == "lights";\n		if (BadgeId61(v.Id))\n		{\n			return group == "badges";\n')
        s=one(s,'new[] { "both", "tails", "interiors", "dashboards", "chrome" }','new[] { "both", "tails", "lights", "interiors", "dashboards", "chrome" }')
        s=one(s,'choice != "tails" && choice != "interiors"','choice != "tails" && choice != "lights" && choice != "interiors"')
        s=one(s,'		AddRow(EnhancedRow56("tails"));\n','		AddRow(EnhancedRow56("tails"));\n		AddRow(EnhancedRow56("lights"));\n')
        s=s.replace('Title = "Chrome delete", Blurb = "Rear chrome delete."','Title = "Chrome blackout", Blurb = "Chrome trim in black."')
        s=one(s,'key == "tails" ? "Smoked tails" : key == "interiors"','key == "tails" ? "Smoked tails" : key == "lights" ? "Smoked front lights" : key == "interiors"'); s=one(s,'key == "chrome" ? "Chrome delete"','key == "chrome" ? "Chrome blackout"')
        s=one(s,'key == "tails" ? "107 variants." : key == "interiors"','key == "tails" ? "%d variants." : key == "lights" ? "Lightly tinted. %d variants." : key == "interiors"'%(TAILS,n['lights']))
        s=one(s,'{ "HON", "Honda" } };','{ "HON", "Honda" }, { "MER", "Mercedes-Benz" }, { "BMW", "BMW" }, { "POR", "Porsche" }, { "FOR", "Ford" }, { "CHE", "Chevrolet" }, { "DOD", "Dodge" }, { "AUD", "Audi" }, { "VW", "Volkswagen" }, { "FER", "Ferrari" }, { "LAM", "Lamborghini" }, { "LEX", "Lexus" }, { "MCL", "McLaren" }, { "AST", "Aston Martin" }, { "JAG", "Jaguar" }, { "JEE", "Jeep" }, { "GMC", "GMC" }, { "HYU", "Hyundai" }, { "REN", "Renault" }, { "PEU", "Peugeot" }, { "LOT", "Lotus" }, { "PAG", "Pagani" }, { "KOE", "Koenigsegg" }, { "BUG", "Bugatti" }, { "ALF", "Alfa Romeo" }, { "ACU", "Acura" }, { "LAN", "Lancia" }, { "LR", "Land Rover" }, { "VOL", "Volvo" }, { "PON", "Pontiac" }, { "PLY", "Plymouth" }, { "MIN", "MINI" }, { "MAS", "Maserati" }, { "BEN", "Bentley" }, { "ROL", "Rolls-Royce" }, { "CAD", "Cadillac" }, { "BUI", "Buick" }, { "INF", "Infiniti" }, { "TES", "Tesla" }, { "RIV", "Rivian" }, { "RAM", "Ram" } };')
        s=one(s,'StackPanel names = new StackPanel(); models.Content = names;\n			foreach (Vehicle vehicle in make.OrderBy(v => v.Car)) names.Children.Add(Words2(vehicle.Car, 12.5, "#BEB3DB"));','string cars = string.Join("\\n", make.Select(v => v.Car).OrderBy(c => c).ToArray());\n			models.Content = new TextBlock { Text = cars, FontSize = 12.5, Foreground = Brush("#BEB3DB"), TextWrapping = TextWrapping.Wrap };')
        t='			{\n				"Smoked tails",\n				new string[6] {'; s=one(s,t,'			{\n				"Smoked front lights",\n				new string[6] { "Faros delanteros ahumados", "Faróis dianteiros fumê", "Phares avant fumés", "Getönte Frontscheinwerfer", "スモークヘッドライト", "熏黑前灯" }\n			},\n			{\n				"Chrome blackout",\n				new string[6] { "Cromados en negro", "Cromados em preto", "Chromes en noir", "Chrom in Schwarz", "クロームのブラック化", "镀铬件黑化" }\n			},\n'+t)
    s,k=re.subn(r'"\d+ variants\."(?! : key == "lights"|, new string)','"%d variants."'%n['badges'],s); assert k==1,k
    s=re.sub(r'"\d+ variants\." : key == "lights" \? "Lightly tinted\. \d+ variants\."','"%d variants." : key == "lights" ? "Lightly tinted. %d variants."'%(TAILS,n['lights']),s)
    s=s.replace('make.Select(v => v.Car).OrderBy(c => c).ToArray()','make.Select(v => v.Car).Distinct().OrderBy(c => c).ToArray() /* VHO_Cars75 */'); assert s.count('VHO_Cars75')==1
    s=s.replace('" · " + make.Count(), Foreground','" · " + make.Select(v => v.Car).Distinct().Count(), Foreground')
    s=page(s,n); s=rims(s); p.write_bytes(s.replace('\n',nl).encode('utf-8')); print(ed,'vehicles',N,n,'tails in all',TAILS,'list',len(blob)>>10,'KB')
