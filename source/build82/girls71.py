"""Bulma and Lenore take turns on the skill feed. Usage: python girls71.py <patched-resources folder>
Adds one patched file, 10 pictures (5 x normal + hires, Lenore V3: 1 wave, 2 stand, 3 dip, 4 land, 5 air) and their lines in new-resources.tsv. Safe to run twice.
Normal chain endings: four 20 s turns with 10 s breaks in a 2-minute loop (was 8 s in 24 s).
Personal best: always someone, Bulma for a minute, then Lenore for a minute."""
import sys,shutil,hashlib,re
from pathlib import Path
import xml.dom.minidom as X
here=Path(__file__).resolve().parent;out=Path(sys.argv[1]);assert out.is_dir()
src=here.parent/'release-review/embedded/HUDSkillControl.xaml';NAME='mod_skillhud_mediapc_UI_Controls_HUDSkillControl.xaml'
SHA='00518d563bb9cbb0f3d6c0f9426d36c9d0f5df067bdbc7820e4a313f5eb76f2a'
raw=src.read_bytes();assert hashlib.sha256(raw).hexdigest()==SHA,'base file changed'
t=raw.decode('utf-8-sig');bom=raw[:3]==b'\xef\xbb\xbf'
def once(a,b,n=1):
    global t
    assert t.count(a)==n,(t.count(a),a[:90]);t=t.replace(a,b)
LOOP=120
def gate(key,on,off):
    k=[(0,0)] if on else [(0,1)]
    if on:k+=[(on,0),(on+.3,1)]
    k+=[(off,1),(off+.3,0)] if off<LOOP else [(LOOP-.3,1),(LOOP,0)]
    k+=[(LOOP,1 if not on and key.endswith('Best1') else 0)] if off<LOOP else []
    if key.endswith('Best1'):k[-1:]=[(LOOP-.3,0),(LOOP,1)]
    f=''.join(f'<LinearDoubleKeyFrame KeyTime="0:{int(s//60)}:{s%60:05.2f}" Value="{v}"/>' for s,v in k)
    return(f'<Style x:Key="{key}" TargetType="{{x:Type Grid}}"><Setter Property="Opacity" Value="0"/><Style.Triggers><EventTrigger RoutedEvent="FrameworkElement.Loaded"><local:BeginUIStoryboard>'
      f'<local:UIStoryboard RepeatBehavior="Forever"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="Opacity">{f}</DoubleAnimationUsingKeyFrames></local:UIStoryboard></local:BeginUIStoryboard></EventTrigger></Style.Triggers></Style>')
i=t.index('<Style x:Key="VHO_Style_PopNow"');j=t.index('</Style>',i)+8
t=t[:i]+gate('VHO_Style_Turn1',0,20)+gate('VHO_Style_Turn2',30,50)+gate('VHO_Style_Turn3',60,80)+gate('VHO_Style_Turn4',90,110)+gate('VHO_Style_Best1',0,60)+gate('VHO_Style_Best2',60,120)+t[j:]
def pic(n):return(f'<FZMaterial ImageSource="/ForzaUI;component/Textures/Data_Bound/Horizon_Map/icons/MapIcons/{n}.png" ShouldWaitForImageSource="False" Visibility="{{Binding Downloaded, RelativeSource={{RelativeSource Self}}, Converter={{StaticResource A_FZBooleanToVisibilityConverter}}}}"/>')
def frame(name,n,mirror=False):return f'<Grid x:Name="{name}" Opacity="0">{pic(n)}</Grid>'
def pop(name,left,top,w,h,ang,inner):return(f'<Canvas><Grid x:Name="{name}" Canvas.Left="{left}" Canvas.Top="{top}" Width="{w}" Height="{h}" Opacity="0" RenderTransformOrigin="0.5,1"><Grid.RenderTransform><TransformGroup><ScaleTransform ScaleX="1" ScaleY="1"/><RotateTransform Angle="{ang}"/><TranslateTransform/></TransformGroup></Grid.RenderTransform>{inner}</Grid></Canvas>')
# normal chain endings: all three new poses stay in the corner Bulma's peace sign already uses
a='<Grid Style="{StaticResource VHO_Style_PopNow}">';k=t.index(a);e=t.index('</Canvas></Grid></Canvas></Canvas>',k);assert 0<e-k<1500
t=t[:k]+a.replace('PopNow','Turn1')+t[k+len(a):e]+'</Canvas></Grid>'+\
  '<Grid Style="{StaticResource VHO_Style_Turn2}">'+pop('VHO_PopLenore',-94,-104,100,128,3,pic('VHOn1'))+'</Grid>'+\
  '<Grid Style="{StaticResource VHO_Style_Turn3}">'+pop('VHO_PopSit',-82,-100,76,124.13,-3,frame('VHO_PopS1','VHOg1')+frame('VHO_PopS2','VHOg4'))+'</Grid>'+\
  '<Grid Style="{StaticResource VHO_Style_Turn4}">'+pop('VHO_PopJump',-82,-100,76,124.13,0,''.join(frame(f'VHO_PopJ{x}',f'VHOn{y}') for x,y in((1,3),(2,5),(3,4),(4,2))))+'</Grid>'+\
  t[e+len('</Canvas></Grid>'):]
# personal best: Lenore shares Bulma's kiss spot, entrance and hearts
p=t.index('x:Name="VHO_PopKiss"',t.index('x:Name="VHO_Pop"'));a='<Grid RenderTransformOrigin="0.5,0.5"><Grid.RenderTransform><ScaleTransform ScaleX="-1" ScaleY="1"/></Grid.RenderTransform>'
k=t.index(a,p);e=t.index('<Canvas><Grid x:Name="VHO_PopH1"',k);assert k-p<600
t=t[:k]+'<Grid Style="{StaticResource VHO_Style_Best1}">'+t[k:e]+'</Grid><Grid Style="{StaticResource VHO_Style_Best2}"><Grid RenderTransformOrigin="0.5,1"><Grid.RenderTransform><TransformGroup><ScaleTransform ScaleX="-1" ScaleY="1"/><RotateTransform Angle="-9"/></TransformGroup></Grid.RenderTransform>'+frame('VHO_PopL1','VHOn2')+frame('VHO_PopL2','VHOn3')+frame('VHO_PopL3','VHOn5')+frame('VHO_PopL4','VHOn4')+'</Grid></Grid>'+t[e:]
P={'o':'(UIElement.Opacity)','sx':'(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleX)','sy':'(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleY)','x':'(UIElement.RenderTransform).(TransformGroup.Children)[2].(TranslateTransform.X)','y':'(UIElement.RenderTransform).(TransformGroup.Children)[2].(TranslateTransform.Y)'}
def an(n,p,ks,d=False):
    f='DiscreteDoubleKeyFrame' if d else 'LinearDoubleKeyFrame'
    return f'<DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="{P[p]}" Storyboard.TargetName="{n}">'+''.join(f'<{f} KeyTime="0:0:{s}" Value="{v}"/>' for s,v in ks)+'</DoubleAnimationUsingKeyFrames>'
show=[(0,0),(.55,0),(.65,1),(2.6,1),(2.85,0)];A=''
A+=an('VHO_PopLenore','o',show)+an('VHO_PopLenore','y',[(0,56),(.55,56),(.78,-5),(.9,0),(2.55,0),(2.85,56)])
A+=an('VHO_PopSit','o',show)+''.join(an('VHO_PopSit',s,[(0,.6),(.55,.6),(.74,1.08),(.86,1)]) for s in('sx','sy'))
A+=an('VHO_PopS1','o',[(0,1),(1.4,0),(2.0,1)],1)+an('VHO_PopS2','o',[(0,0),(1.4,1),(2.0,0)],1)
A+=an('VHO_PopJump','o',show)+an('VHO_PopJump','x',[(0,60),(.55,60),(.8,0),(2.55,0),(2.85,60)])
# the lift is drawn into the pictures: stand, dip, air, land, air, land, stand
A+=an('VHO_PopJ4','o',[(0,1),(.85,0),(1.8,1)],1)+an('VHO_PopJ1','o',[(0,0),(.85,1),(1.0,0)],1)
A+=an('VHO_PopJ2','o',[(0,0),(1.0,1),(1.25,0),(1.4,1),(1.65,0)],1)+an('VHO_PopJ3','o',[(0,0),(1.25,1),(1.4,0),(1.65,1),(1.8,0)],1)
# personal best: one hop under the hearts
A+=an('VHO_PopL1','o',[(0,1),(.93,0),(1.8,1)],1)+an('VHO_PopL2','o',[(0,0),(.93,1),(1.23,0)],1)
A+=an('VHO_PopL3','o',[(0,0),(1.23,1),(1.53,0)],1)+an('VHO_PopL4','o',[(0,0),(1.53,1),(1.8,0)],1)
end='<LinearDoubleKeyFrame KeyTime="0:0:2.55" Value="0"/><LinearDoubleKeyFrame KeyTime="0:0:2.85" Value="70"/></DoubleAnimationUsingKeyFrames></Storyboard>'
once(end,end[:-13]+A+'</Storyboard>',2)
names=re.findall(r'x:Name="([^"]+)"',t);assert not[n for n in set(names) if n.startswith('VHO_Pop') and names.count(n)>1]
for n in set(re.findall(r'Storyboard.TargetName="(VHO_Pop\w+)"',t)):assert n in names,n
used=set(re.findall(r'StaticResource (VHO_Style_\w+)',t));keys=re.findall(r'x:Key="(VHO_Style_\w+)"',t);assert used<=set(keys) and len(keys)==len(set(keys)),used-set(keys)
X.parseString(t.encode('utf-8'));(out/NAME).write_bytes((b'\xef\xbb\xbf' if bom else b'')+t.encode('utf-8'))
tsv=out/'new-resources.tsv';lines=[l for l in tsv.read_text('utf-8').splitlines() if l.strip()] if tsv.exists() else []
for hi in('','hires/'):
    for n in range(1,6):
        rel=f'mod:hud:mediapc/UI/Textures/{hi}data_bound/Horizon_Map/icons/MapIcons/VHOn{n}.swatchbin';fn=rel.replace(':','_').replace('/','_')
        shutil.copyfile(here/f'out/VHOn{n}.swatchbin',out/fn);l=f'{fn}\t{rel}'
        if l not in lines:lines.append(l)
tsv.write_bytes(('\n'.join(lines)+'\n').encode('utf-8'));print('ok',len(t),'chars,',len(lines),'new resources')
