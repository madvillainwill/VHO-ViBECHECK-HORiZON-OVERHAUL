"""Car card title: bigger, tilted, on up to two lines.   item_title81.py <src> <res>"""
import re,sys
from pathlib import Path
import xml.dom.minidom as X
F='mod_hud_mediapc_UI_Scenes_Anthem_A_Hud.xaml'; MARK='VHO_Title81'
TILT=-12; BIG=1.12; MAKE=(-2,-5); MODEL=(-26,3); DOWN=8
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:120]); return t.replace(a,b)
def patch(t):
    if MARK in t: return t
    row=lambda x,y:'<ScaleTransform CenterX="346" CenterY="0" ScaleX="%g" ScaleY="%g"/><RotateTransform CenterX="346" CenterY="0" Angle="%g"/><TranslateTransform X="%g" Y="%g"/>'%(BIG,BIG,TILT,x,y)
    i=t.index('x:Name="VHO_CarName"'); p=re.compile(r'<RotateTransform CenterX="346" CenterY="0" Angle="-16"/>\s*<TranslateTransform X="(-?[\d.]+)"(?: Y="(-?[\d.]+)")?\s*/>')
    m=[q for q in p.finditer(t)]; assert len(m)==2,len(m); assert m[0].start()>i
    t=t[:m[0].start()]+row(*MAKE)+t[m[0].end():m[1].start()]+row(*MODEL)+t[m[1].end():]
    for k in('VHO_FloorAt','VHO_TireAt','VHO_FrontFoot80','VHO_TireBox81'):
        q=re.search(r'<local:MappingConverter x:Key="(?:VHO_Shared59_)?%s" Default="[^"]*">.*?</local:MappingConverter>'%k,t,re.S)
        if not q: assert k=='VHO_TireBox81',k; continue
        s,n=re.subn(r'((?:Default|Value)=")(-?[\d.]+),(-?[\d.]+),',lambda g:g[1]+'%s,%g,'%(g[2],round(float(g[3])+DOWN,1)),q[0]); assert n>100; t=t[:q.start()]+s+t[q.end():]
    t=rep(t,'Clip="M -140,0 L 720,0 L 720,188 L -140,188 Z"','Clip="M -140,-30 L 720,-30 L 720,198 L -140,198 Z"')
    n=t.count('Color="#FFF0EAFF"'); assert n==9,n; t=t.replace('Color="#FFF0EAFF"','Color="#FFFFFFFF"')
    i=t.index('x:Name="VHO_CarName"'); k=t.index('VML_BuildYear}}"',i); j=t.index('Color="#FFC9A6FF"',k); assert j-k<200; t=t[:j]+'Color="#FFB4B4B8"'+t[j+len('Color="#FFC9A6FF"'):]
    j=t.index('>',i)+1; return t[:j]+'<!-- %s -->'%MARK+t[j:]
# long names that were still one line
TWO={345:('FAIRLADY Z VERSION S','TWIN TURBO'),295:('CELICA SPORT','SPECIALTY II'),378:('LANCER EVOLUTION','VIII MR'),299:('CHEVELLE','SUPER SPORT 454'),289:('CAMARO','SUPER SPORT COUPE'),
 641:('911 GT1','STRASSENVERSION'),455:('SPRINTER TRUENO','GT APEX'),363:('IMPREZA 22B-STI','VERSION'),374:('LANCER EVOLUTION','IX MR'),323:('DELTA HF','INTEGRALE EVO'),312:('CORVETTE','STINGRAY 427'),
 458:('STRATOS HF','STRADALE'),405:('MUSTANG','SVT COBRA R'),281:('BARRACUDA','FORMULA S'),316:('COUNTACH','LP5000 QV')}
def names(t):
    if '<!-- VHO_Two81 -->' in t: return t
    def add(k,f):
        nonlocal t
        m=re.search(r'<local:MappingConverter x:Key="(?:VHO_Shared59_)?%s" Default="[^"]*">'%k,t); assert m,k; e=t.index('</local:MappingConverter>',m.end()); b=t[m.end():e]
        for c in TWO: assert 'Key="%d"'%c not in b,(k,c)
        t=t[:e]+''.join('<local:MappingConverterEntry Key="%d" Value="%s"/>'%(c,f(v)) for c,v in TWO.items())+t[e:]
    add('VHO_NameA2',lambda v:v[0]); add('VHO_NameB2',lambda v:v[1]); add('VHO_NameAtA2',lambda v:'0,5,0,0'); add('VHO_NameAtB2',lambda v:'0,29.5,40,0'); add('VHO_NameOne4',lambda v:'0')
    m=re.search(r'<local:MappingConverter x:Key="(?:VHO_Shared59_)?VHO_NameA2"',t); return t[:m.start()]+'<!-- VHO_Two81 -->'+t[m.start():]
def fit(t):
    """driving card only: no line longer than the way from the windshield to the nose"""
    for a,b,k in((302,215,'A'),(256,190,'B')):
        t,n=re.subn(r'MaxWidth="%d"( Margin="\{Binding CarId, Converter=\{StaticResource VHO_NameAt%s[012]\}\}")'%(a,k),r'MaxWidth="%d"\1'%b,t); assert n==3,(k,n)
    return rep(t,'x:Name="VML_ModelFit" MaxHeight="38" MaxWidth="302"','x:Name="VML_ModelFit" MaxHeight="38" MaxWidth="215"')
def main(res):
    k=0
    for q in sorted(Path(res).glob('*.xaml')):
        raw=q.read_bytes(); t=raw.decode('utf-8')
        if 'VHO_NameA2"' not in t or '<!-- VHO_Two81 -->' in t: continue
        t=names(t); X.parseString(t.encode('utf-8')); q.write_bytes(t.encode('utf-8')); k+=1
    print('title81: long names in',k,'screens')
    p=Path(res)/F; raw=p.read_bytes(); crlf=b'\r\n' in raw; t=raw.decode('utf-8-sig').replace('\r\n','\n'); t=fit(patch(t)) if MARK not in t else t; X.parseString(t.encode('utf-8')); assert t.count(MARK)==1
    p.write_bytes((b'\xef\xbb\xbf' if raw[:3]==b'\xef\xbb\xbf' else b'')+(t.replace('\n','\r\n') if crlf else t).encode('utf-8')); print('title81: ok')
if __name__=='__main__': main(sys.argv[2])
