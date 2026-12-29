"""Car card effects follow speed, traction control, ABS, shake and jumps.   item_live80.py <src> <res>"""
import math,random,re,sys
from pathlib import Path
import xml.dom.minidom as X
sys.path.insert(0,str(Path(__file__).resolve().parent))
from item_pausefx79 import spark,end,keys,G,tint
import item_smoke80 as S
MARK='VHO_Live80'; HUD='mod_hud_mediapc_UI_Scenes_Anthem_A_Hud.xaml'; SKILL='mod_skillhud_mediapc_UI_Controls_HUDSkillControl.xaml'
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:110]); return t.replace(a,b)
SP=lambda n:'{Binding DataContext.%s, ElementName=VCCC_Speedo, FallbackValue=False}'%n
CV=lambda x,y,s,k:'<Canvas Width="0" Height="0" Margin="{Binding CarId, Converter={StaticResource %s}}" HorizontalAlignment="Left" VerticalAlignment="Top">%s</Canvas>'%(k,s)
CYC=(.95,.66,.46,.33,.24); INK=('A6E3D2FF','B8C9A6FF','CCF1EAFF','CC9FF3E6','B8FFFFFF')
def crescent(r,a0,a1,w):
    """a sickle along a circle: thin tail, thick head"""
    n=9; P=[]; Q=[]
    for i in range(n+1):
        a=math.radians(a0+(a1-a0)*i/n); h=w*(i/n)**.8*(1 if i<n else .15); P.append((r+(r+h/2)*math.cos(a),r+(r+h/2)*math.sin(a))); Q.append((r+(r-h/2)*math.cos(a),r+(r-h/2)*math.sin(a)))
    return 'M '+' L '.join('%.1f,%.1f'%p for p in P+Q[::-1])+' Z'
def wheel(k,cx,cy,rx,ry,turn):
    """the arcs of one step on one tyre: a turning ring, squeezed to the tyre's oval"""
    R=30.0; r=R*(.98-.09*(k%3)); o=''
    for q in range(2 if k<4 else 3): o+='<Path Data="%s" Fill="#%s" Stretch="None" Margin="%.1f,%.1f,0,0" HorizontalAlignment="Left" VerticalAlignment="Top"/>'%(crescent(r,q*360/(2 if k<4 else 3)+k*37+turn,q*360/(2 if k<4 else 3)+k*37+turn+48+k*7,2.6+.25*k),INK[k-1],R-r,R-r)
    ring='<Grid Width="60" Height="60" RenderTransformOrigin="0.5,0.5" IsHitTestVisible="False"><Grid.RenderTransform><TransformGroup><RotateTransform/></TransformGroup></Grid.RenderTransform>%s%s</Grid>'%(S.run(keys(G+'[0].(RotateTransform.Angle)',[(0,0),(CYC[k-1],-360)]),CYC[k-1]),o)
    return '<Grid Canvas.Left="%g" Canvas.Top="%g" Width="60" Height="60" RenderTransformOrigin="0.5,0.5" IsHitTestVisible="False"><Grid.RenderTransform><ScaleTransform ScaleX="%g" ScaleY="%g"/></Grid.RenderTransform>%s</Grid>'%(cx-30,cy-30,rx/30,ry/30,ring)
REAR=(-1,-24,16.5,24.5); FRONT=(-23,-26,27,31.5)
def wheels(k): return '<Grid IsHitTestVisible="False">%s%s%s</Grid>'%(S.gate(k),CV(0,0,wheel(k,*REAR,0),'VHO_TireAt'),CV(0,0,wheel(k,*FRONT,60),'VHO_FrontFoot80'))
def fade(name,on,off):
    """a Grid style: comes in fast while the game's light is on, goes out slowly after it (the light flickers)"""
    a=lambda v,s:'<local:BeginUIStoryboard><local:UIStoryboard><DoubleAnimation Storyboard.TargetProperty="Opacity" To="%g" Duration="0:0:%.2f"/></local:UIStoryboard></local:BeginUIStoryboard>'%(v,s)
    return '<Grid.Style><Style TargetType="Grid"><Setter Property="Opacity" Value="0"/><Style.Triggers><DataTrigger Binding="%s" Value="True"><DataTrigger.EnterActions>%s</DataTrigger.EnterActions><DataTrigger.ExitActions>%s</DataTrigger.ExitActions></DataTrigger></Style.Triggers></Style></Grid.Style>'%(SP(name),a(1,on),a(0,off))
def spin():
    r=random.Random(901); life=.7; o=''.join(S.puff(r,r.uniform(0,12),r.uniform(-10,-3),r.uniform(46,78),r.uniform(-74,-34),round(r.uniform(58,74)),life*r.uniform(.92,1.08),round(life*i/4,2),1.0,k0=.4) for i in range(4))
    s=''
    for i in range(4): L=r.uniform(.26,.36); s+=spark(r,150+r.uniform(-4,8),150+r.uniform(-5,1),r.uniform(56,88),r.uniform(60,110),r.uniform(18,28),tint(r),[round(r.uniform(.02,.8-L-.03),2)],L,.8,hot=i%2==0)
    return '<Grid IsHitTestVisible="False">%s%s</Grid>'%(fade('IsTCROn',.08,.7),CV(0,0,o+'<Grid Canvas.Left="-150" Canvas.Top="-150" Width="300" Height="300" IsHitTestVisible="False">%s</Grid>'%s,'VHO_TireAt'))
def lock():
    r=random.Random(902); life=.6; f=lambda n:''.join(S.puff(r,r.uniform(0,10),r.uniform(-3,1),r.uniform(26,50),r.uniform(-20,-8),round(r.uniform(28,38)),life,round(life*i/n,2),.8,k0=.4,flat=.7) for i in range(n))
    return '<Grid IsHitTestVisible="False">%s%s%s</Grid>'%(fade('IsABSOn',.08,.6),CV(0,0,f(2),'VHO_TireAt'),CV(0,0,f(3),'VHO_FrontFoot80'))
AIR='{Binding Path=(local:BindingProxy.A), ElementName=VHO_SkillSignal58}'
def once(body,name): return '<DataTrigger Binding="%s" Value="Air"><DataTrigger.EnterActions><local:BeginUIStoryboard x:Name="%s">%s</local:BeginUIStoryboard></DataTrigger.EnterActions><DataTrigger.ExitActions><StopStoryboard BeginStoryboardName="%s"/></DataTrigger.ExitActions></DataTrigger>'%(AIR,name,body,name)
N=[0]
def shot(s):
    """the same pieces, but they fire once, when the jump is called"""
    def f(m):
        N[0]+=1; return '<Grid.Style><Style TargetType="Grid"><Style.Triggers>%s</Style.Triggers></Style></Grid.Style>'%once(m[1].replace(' RepeatBehavior="Forever"',''),'VHO_Air80_%d'%N[0])
    return re.sub(r'<FrameworkElement\.Triggers><EventTrigger RoutedEvent="FrameworkElement\.Loaded"><local:BeginUIStoryboard>(.*?)</local:BeginUIStoryboard></EventTrigger></FrameworkElement\.Triggers>',f,s,flags=re.S)
HIT=.16
def landing():
    r=random.Random(903); o=''
    for tyre,n in(('VHO_TireAt',6),('VHO_FrontFoot80',5)):
        s=''.join(spark(r,150+r.uniform(-8,10),150+r.uniform(-4,1),(30+58*i/(n-1)) if i%3 else -r.uniform(40,75),r.uniform(56,118),r.uniform(18,32),tint(r),[round(HIT+r.uniform(0,.06),2)],r.uniform(.34,.5),.9,hot=i%2==0) for i in range(n))
        d=''.join(S.puff(r,r.uniform(-4,8),r.uniform(-3,1),dx,r.uniform(-20,-8),round(r.uniform(34,46)),.75,HIT,.95,k0=.3,flat=.6) for dx in(-34,40,66))
        o+=CV(0,0,d+'<Grid Canvas.Left="-150" Canvas.Top="-150" Width="300" Height="300" IsHitTestVisible="False">%s</Grid>'%s,tyre)
    return o
def body():
    """the car picture: hums while it rolls, takes the game's own shake, and drops and bounces on a landing"""
    hum='<DataTrigger Binding="{Binding DataContext.SpeedLessOrEqualOne, ElementName=VCCC_Speedo, FallbackValue=True}" Value="False"><DataTrigger.EnterActions><local:BeginUIStoryboard x:Name="VHO_Hum80"><local:UIStoryboard Duration="0:0:0.44" RepeatBehavior="Forever">%s</local:UIStoryboard></local:BeginUIStoryboard></DataTrigger.EnterActions><DataTrigger.ExitActions><StopStoryboard BeginStoryboardName="VHO_Hum80"/></DataTrigger.ExitActions></DataTrigger>'%keys(G+'[0].(TranslateTransform.Y)',[(0,0),(.08,-.7),(.17,.3),(.27,-.5),(.36,.4),(.44,0)])
    drop=once('<local:UIStoryboard Duration="0:0:0.70">%s%s</local:UIStoryboard>'%(keys(G+'[1].(TranslateTransform.Y)',[(0,0),(.07,-9),(HIT,4.5),(.27,-3.5),(.38,2),(.5,-1),(.7,0)]),keys(G+'[2].(RotateTransform.Angle)',[(0,0),(.07,-1.6),(HIT,.9),(.3,-.5),(.45,.2),(.7,0)])),'VHO_Drop80')
    v=lambda n:'{Binding DataContext.Vibration.%s, ElementName=VCCC_Speedo, FallbackValue=0}'%n
    return ('<Grid.RenderTransform><TransformGroup><TranslateTransform/><TranslateTransform/><RotateTransform/><TranslateTransform X="%s" Y="%s"/></TransformGroup></Grid.RenderTransform><Grid.Style><Style TargetType="Grid"><Style.Triggers>%s%s</Style.Triggers></Style></Grid.Style>'%(v('OffsetX'),v('OffsetY'),hum,drop))
def feet(t):
    tab=lambda k:re.search(r'<local:MappingConverter x:Key="%s" Default="([^"]*)">(.*?)</local:MappingConverter>'%k,t,re.S)
    a,b=tab('VHO_TireAt'),tab('VHO_FrontTireAt'); A,B=[dict(re.findall(r'Key="(\d+)" Value="([^"]*)"',m[2])) for m in(a,b)]; assert set(A)==set(B) and len(A)>100
    def f(r,q): r=[float(x) for x in r.split(',')]; x=float(q.split(',')[0]); return '%.1f,%.1f,0,0'%(x,r[1]+.21*(r[0]-x))
    e=re.search(r'<local:MappingConverterEntry Key="\d+" Value="[^"]*"/>',a[2]); assert e
    s='<local:MappingConverter x:Key="VHO_FrontFoot80" Default="%s">%s</local:MappingConverter>'%(f(a[1],b[1]),''.join('<local:MappingConverterEntry Key="%s" Value="%s"/>'%(k,f(A[k],B[k])) for k in A))
    return t.replace(b[0],b[0]+s,1)
def patch(t,live=True):
    N[0]=0; f=(lambda s:S.moving(s).replace('VHO_Smk80_','VHO_Whl80_')) if live else (lambda s:s); g=shot if live else (lambda s:s); S.N[0]=0
    t=feet(t); i=t.rindex('<Grid',0,t.index('x:Name="VHO_CarFloor"')+1); j=t.index('>',i)+1; assert t[j:].startswith('<local:FZMaterial'); assert 'RenderTransformOrigin' not in t[i:j]
    t=t[:j-1]+' RenderTransformOrigin="0.5,0.5">'+body()+t[j:]; e=end(t,i,'Grid')
    t=t[:e]+'<!-- %s --><Grid x:Name="VHO_Live80" ZPanel.ZIndex="3" Width="720" Height="172" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False" Visibility="{Binding Visibility, ElementName=VML_DrivingThumbnail, FallbackValue=Collapsed}">%s</Grid>'%(MARK,f(''.join(wheels(k) for k in range(1,6))+spin()+lock())+g(landing()))+t[e:]
    a='<local:HUDSkillControl HUDData.Type="HUDStatusSkill"'; return rep(t,a,a+' x:Name="VHO_SkillSignal58"')
def skill(t):
    """the skill feed says "Air" while a jump is on show (all four grades, in every language)"""
    i=t.index('<local:HUDControl'); a='x:Name="HUDSkillControl"'; j=t.index(a,i); t=t[:j]+'local:BindingProxy.A="{Binding Tag, ElementName=VHO_AirState80}"\n    '+t[j:]
    up='<Condition Binding="{Binding Opacity, ElementName=SkillPanel%s, Converter={StaticResource A_CompareConverter}, ConverterParameter=0}" Value="{x:Static local:CompareResult.GreaterThan}"/>'
    o=''.join('<MultiDataTrigger><MultiDataTrigger.Conditions>%s<Condition Binding="{Binding Tag.Skill, ElementName=VHO_Air%s80}" Value="{local:Loc RaceFeats.IDS_Air%d}"/></MultiDataTrigger.Conditions><Setter Property="Tag" Value="Air"/></MultiDataTrigger>'%(up%p,p,n) for p in 'AB' for n in(1,2,3,4))
    g='<!-- %s --><Grid x:Name="VHO_AirA80" Width="0" Height="0" IsHitTestVisible="False" Tag="{HUDDataBinding Skills[0]}"/><Grid x:Name="VHO_AirB80" Width="0" Height="0" IsHitTestVisible="False" Tag="{HUDDataBinding Skills[1]}"/><Grid x:Name="VHO_AirState80" Width="0" Height="0" IsHitTestVisible="False"><Grid.Style><Style TargetType="Grid"><Setter Property="Tag" Value="Idle"/><Style.Triggers>%s</Style.Triggers></Style></Grid.Style></Grid>\n        '%(MARK,o)
    a='<local:EventFire x:Name="EventFire" />'; return rep(t,a,g+a)
def main(src,res):
    done=0
    for n,fn in((HUD,patch),(SKILL,skill)):
        p=Path(res)/n; raw=p.read_bytes(); crlf=b'\r\n' in raw; bom=raw.startswith(b'\xef\xbb\xbf'); t=raw.decode('utf-8-sig'); keep=n==SKILL   # the skill file has mixed line ends and the installer looks for both kinds
        if not keep: t=t.replace('\r\n','\n')
        lone=t.count('\n')-t.count('\r\n')
        if MARK in t: continue
        t=fn(t); X.parseString(t.encode('utf-8')); names=re.findall(r'x:Name="(VHO_\w*80\w*)"',t); assert len(names)==len(set(names)),'name twice'
        p.write_bytes((b'\xef\xbb\xbf' if bom else b'')+(t.replace('\n','\r\n') if crlf and not keep else t).encode('utf-8')); done+=1
    # the installer names the skill control itself in some layouts; the name is in the file now
    a='t = SwapOne(t, "<local:HUDSkillControl HUDData.Type=\\"HUDStatusSkill\\"", "<local:HUDSkillControl HUDData.Type=\\"HUDStatusSkill\\" x:Name=\\"VHO_SkillSignal58\\"");'
    for e in('Light','Full'):
        p=Path(src)/(e+'.6.0.cs'); raw=p.read_bytes(); q=a.encode()
        if raw.count(q)==1: p.write_bytes(raw.replace(q,b'if (!t.Contains("x:Name=\\"VHO_SkillSignal58\\"")) '+q))
        else: assert b'if (!t.Contains("x:Name=\\"VHO_SkillSignal58\\"")) ' in raw,e
    print('live80:',done,'screens')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
