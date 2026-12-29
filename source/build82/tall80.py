"""Taller minimap, race and free roam apart.   item_tall80.py <src> <res>"""
import sys,re
from pathlib import Path
import xml.dom.minidom as X
MARK='VHO_Tall80'; H0,H1=526,600; F0,F1=723.25,825; K=H1/H0; U=0.743801652892562; SIDE=541.2*(K-1)/2
RACE='CoopShowcase DriftRun FlagRush HorizonStory Infected Job King Session SplitTime StarScoringRace StarScoringRacePvP StuntParty TeamFlagRush TeamInfected TeamKing TeamP2PRace TeamRace TeamSplitTime TeamStreetRace Touge'.split()
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:120]); return t.replace(a,b)
def save(p,raw,t): X.parseString(t.encode('utf-8')); p.write_bytes((b'\xef\xbb\xbf' if raw.startswith(b'\xef\xbb\xbf') else b'')+t.encode('utf-8'))
def num(x): return ('%.4f'%x).rstrip('0').rstrip('.')
def anna(p):
    raw=p.read_bytes(); t=raw.decode('utf-8-sig')
    if MARK in t: return
    t=rep(t,'x:Key="A_Double_Map_Height">526<','x:Key="A_Double_Map_Height">600<'); t=t.replace('723.25','825')
    for k,v in(('MinDistance',500),('MaxDistance',700),('MaxiumProjectionSize',2400)):
        t,n=re.subn(r'(x:Key="A_Double_MiniMap_%s">)%d(?:\.0)?<'%(k,v),lambda m:m[1]+num(v*K)+'<',t); assert n==1,k
    a='<Grid RenderTransformOrigin="0.5,0.5"><Grid.RenderTransform><ScaleTransform ScaleX="1.3" ScaleY="1.3"/></Grid.RenderTransform> <!-- VHO_Zoom74 -->'
    t=rep(t,a,a.replace('<Grid R','<Grid Margin="-%s,0" R'%num(SIDE),1)+'<!-- VHO_Tall80 -->')
    t=t.replace('local:BindingProxy.A="0.72"','local:BindingProxy.A="%s"'%num(1-(1-.72)/K)); t=rep(t,'KeyTime="0:0:1.44" Value="526"','KeyTime="0:0:1.44" Value="600"')
    t=rep(t,'Y="-650.455413"','Y="%s"'%('%.6f'%(-650.455413+H1-H0)),t.count('Y="-650.455413"'))
    if 'VHO_Chat74' in t:
        i=t.index('<!-- VHO_Chat74 -->'); s=t.rindex('<Grid HorizontalAlignment="Left" VerticalAlignment="Top" Width="270" Height="58" IsHitTestVisible="False" ZPanel.ZIndex="11">',0,i); e=t.index('<!-- VCCC 43: no bottom gap -->',i); b=t[s:e]
        at=lambda x,y:'<TranslateTransform X="%s" Y="%s"/>'%(num((x-9.5)*U),num((y-784.5)*U))      # 1600p px -> units from the map's top left; the map's lower edge is y 1590.. of the screen
        b=re.sub(r'<Grid\.OpacityMask>.*?</Grid\.OpacityMask>','<Grid.OpacityMask><LinearGradientBrush StartPoint="0.5,0" EndPoint="0.5,1"><GradientStop Offset="0" Color="#00FFFFFF"/><GradientStop Offset="0.035" Color="#38FFFFFF"/><GradientStop Offset="0.135" Color="#FFFFFFFF"/><GradientStop Offset="1" Color="#FFFFFFFF"/></LinearGradientBrush></Grid.OpacityMask>',b,count=1,flags=re.S)
        b=rep(b,'<Grid.RenderTransform><TranslateTransform X="9" Y="-74.27"/></Grid.RenderTransform>','<Grid.Style><Style TargetType="Grid"><Setter Property="RenderTransform"><Setter.Value>'+at(10,10)+'</Setter.Value></Setter><Style.Triggers><DataTrigger Binding="{Binding Tag, RelativeSource={RelativeSource FindAncestor, AncestorType={x:Type local:HUDAnnaControl}}}" Value="Race"><Setter Property="RenderTransform"><Setter.Value>'+at(396,10)+'</Setter.Value></Setter></DataTrigger></Style.Triggers></Style></Grid.Style>')
        b=rep(b,' Height="58"',' Height="116"',b.count(' Height="58"')); b=rep(b,'MaxHeight="58"','MaxHeight="116"')
        t=t[:s]+b+t[e:]
    save(p,raw,t)
def hud(p):
    raw=p.read_bytes(); t=raw.decode('utf-8-sig')
    if MARK in t: return
    a='<local:HUDAnnaControl.RenderTransform><ScaleTransform ScaleX="1.25" ScaleY="1.25"/></local:HUDAnnaControl.RenderTransform>'
    assert 'HUDAnnaControl}"' not in t
    t=rep(t,a,'<!-- VHO_Tall80 --><local:HUDAnnaControl.Style><Style TargetType="{x:Type local:HUDAnnaControl}"><Style.Triggers>'+''.join('<DataTrigger Binding="{Binding DataContext.DisplayMode, ElementName=VML_Board}" Value="{x:Static local:MiniLeaderboardDisplayMode.%s}"><Setter Property="Tag" Value="Race"/></DataTrigger>'%m for m in RACE)+'</Style.Triggers></Style></local:HUDAnnaControl.Style>'+a); save(p,raw,t)
def pause(p):
    raw=p.read_bytes(); t=raw.decode('utf-8-sig')
    if MARK in t: return
    t=t.replace('723.25','825'); t=rep(t,'Margin="4,0,0,739.25"','Margin="4,0,0,841"'); t,n=re.subn(r'(MinDistance=")400("\s+MaxDistance=")400"',lambda m:m[1]+num(400*K)+m[2]+num(400*K)+'"',t); assert n==1
    m=re.findall(r'<MapCustomRenderElement\s+Alpha="1\.0"\s+ClipToBounds="True"\s+MapId="default"\s+MapProfile="\{Binding ActiveMapProfile',t); assert len(m)==1,m; t=rep(t,m[0],'<!-- VHO_Tall80 -->'+m[0].replace('ClipToBounds','Margin="-%s,0" ClipToBounds'%num(SIDE))); save(p,raw,t)
def cs(t):
    t=rep(t,'			num6 = (mini ? 170 : 707);','			num6 = (mini ? 170 : 806.5);	// VHO_Tall80'); t=rep(t,'			num4 = 912.52;','			num4 = (mini ? 912.52 : 813.02);'); t=rep(t,'(1590 - 707 * 0.70)','(1590 - 806.5 * 0.70)')
    i=t.index('	private static byte[] PauseMap80('); j=t.index('\n	}\n',i); b=t[i:j]
    b=re.sub(r'\t\tdouble hold = .*?\n','\t\tdouble hold = 0.66 / ui;\n',b); b=re.sub(r'\t\tdouble room = .*?\n','\t\tdouble room = 1.0 - 825.0 * Math.Max(0.0, size - 1.0) * hold / 812.0;\n',b); b=rep(b,'739.25','841'); b=rep(b,'723.25','825'); t=t[:i]+b+t[j:]
    a='	private static Place[] Decode(string '; i=t.index(a); k=t.index('{',i)+1; v=re.match(r'\s*private static Place\[\] Decode\(string (\w+)',t[i:])[1]
    t=t[:k]+'\n		'+v+' = ('+v+' ?? "").Replace(",-1032,70,1,0;mini:1,0,100,1,0", ",-962,70,1,0;mini:1,0,100,1,0");	// the Lite layout of builds before the taller map'+t[k:]
    a='			list.Add(Tuple.Create("TranslateTransform X=\\"987.063388\\" Y=\\"-650.455413\\""'; i=t.index(a); j=t.index('\n',i)+1; l=t[i:j]; assert l.count('Y=\\"-650.455413\\"')==2
    t=t[:i]+'			string y80 = Encoding.UTF8.GetString(b).Contains("Y=\\"-576.455413\\"") ? "-576.455413" : "-650.455413";\n'+l.replace('Y=\\"-650.455413\\"','Y=\\"" + y80 + "\\"')+t[j:]
    # see-ahead map on: messages start right of it
    a='		return t.Insert(at, s);\n'; i=t.index('	private static string AheadMap80('); j=t.index(a,i)
    t=t[:j]+'		t = t.Insert(at, s);\n		return t.Replace("<TranslateTransform X=\\"%s\\" Y=\\"%s\\"/>", "<TranslateTransform X=\\"%s\\" Y=\\"%s\\"/>");\n'%(num(.5*U),num((10-784.5)*U),num(386.5*U),num((10-784.5)*U))+t[j+len(a):]
    return t
def main(src,res):
    R=Path(res)
    for v in('sharp','map_clear'): anna(R/('mod_%s_mediapc_UI_Controls_HUDAnnaControl.xaml'%v))
    hud(R/'mod_hud_mediapc_UI_Scenes_Anthem_A_Hud.xaml'); pause(R/'mod_left4_mediapc_UI_Scenes_Anthem_A_PauseMenu.xaml')
    for p in sorted(Path(src).glob('*.6.0.cs')):
        raw=p.read_bytes(); t=raw.decode('utf-8-sig'); crlf='\r\n' in t; t=t.replace('\r\n','\n')
        if MARK in t: continue
        t=cs(t); p.write_bytes((b'\xef\xbb\xbf' if raw[:3]==b'\xef\xbb\xbf' else b'')+(t.replace('\n','\r\n') if crlf else t).encode('utf-8'))
    print('tall80: ok')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
