"""Seasonal card effects and tire-aware speed-line clipping for VHO 5.4.8."""
from pathlib import Path
import io
import math
import os
import re
import sys
import zipfile
import xml.etree.ElementTree as ET

from PIL import Image

ROOT = Path(__file__).resolve().parent
THUMBS = Path(os.environ["FH6_THUMBNAILS"])
source = ROOT / "source-resources"
target = ROOT / "card-resources"
target.mkdir(exist_ok=True)
hud = (source / "A_Hud.xaml").read_text("utf-8-sig")

def replace_once(s, old, new):
    assert s.count(old) == 1, (old[:80], s.count(old))
    return s.replace(old, new, 1)

def end_element(s, i):
    depth = 0
    for m in re.finditer(r'<!--.*?-->|<(/?)([A-Za-z_][\w:.]*)((?:[^<>"]|"[^"]*")*?)(/?)>', s[i:], re.S):
        if m[0].startswith("<!--"):
            continue
        if m[1]:
            depth -= 1
        elif not m[4]:
            depth += 1
        if depth == 0:
            return i + m.end()
    raise ValueError("Unclosed element")

def table(key):
    m = re.search(r'<local:MappingConverter x:Key="VHO_'+key+r'" Default="([^"]*)">(.*?)</local:MappingConverter>', hud, re.S)
    return m[1], dict(re.findall(r'Key="(\d+)" Value="([^"]*)"',m[2]))

def get(key, car):
    default, entries = table(key)
    return list(map(float, entries.get(car, default).split(",")))

def front_contact(im):
    alpha = im.transpose(Image.Transpose.FLIP_LEFT_RIGHT).getchannel("A")
    pixels = alpha.load()
    hull = []
    for x in range(alpha.width):
        for y in range(alpha.height - 1, 2, -1):
            if pixels[x, y] >= 250 and pixels[x, y-2] >= 250:
                while len(hull) > 1:
                    u,v = hull[-2:]
                    if (v[1]-u[1])*(x-u[0]) > (y-u[1])*(v[0]-u[0]):
                        break
                    hull.pop()
                hull.append((x,y))
                break
    _, front, rear = max((math.hypot(v[0]-u[0], v[1]-u[1]),u,v)
                         for u,v in zip(hull,hull[1:]) if v[1]<u[1])
    return front, rear

fronts, relative = {}, {}
with zipfile.ZipFile(THUMBS) as archive:
    images = {str(int(n.split("_")[0])): n for n in archive.namelist() if n.endswith("_Big.webp")}
    for car in table("TireAt")[1]:
        rear_x,rear_y,*_ = get("TireAt",car)
        if car in images:
            with Image.open(io.BytesIO(archive.read(images[car]))) as im:
                front,rear = front_contact(im)
            floor,at,w = get("FloorAt",car),get("CarAt",car),get("CarWide",car)[0]
            # Contact is the bottom-center of the tire. A 40-source-pixel offset
            # reaches its rear edge. Clamp the rare three-wheeler at the rear hub.
            x = min(rear_x-3, floor[0]+at[0]+(front[0]+40)*w/670)
        else:
            x = rear_x-85
        fronts[car] = (x,0)
        relative[car] = (rear_x-x,rear_y)
assert len(fronts)==131 and sum(car in images for car in fronts)==130
def mapping(name, values, default):
    def position(p): return f"{p[0]:.1f},{p[1]:.1f},0,0"
    return (f'<local:MappingConverter x:Key="{name}" Default="{position(default)}">'
            + "".join(f'<local:MappingConverterEntry Key="{car}" Value="{position(p)}"/>' for car,p in values.items())
            + "</local:MappingConverter>")

key = '<local:MappingConverter x:Key="VHO_TireAt"'
hud = replace_once(hud, key, mapping("VHO_FrontTireAt",fronts,(450,0)) +
                   mapping("VHO_RelativeRearTire",relative,(106,128)) + key)

# Reposition the complete picture and its effects while retaining the saved HUD slot.
i = hud.index('<Grid x:Name="VML_CardGrow"')
j = end_element(hud,i)
hud = hud[:i] + '<Grid Margin="-60,0,60,0">' + hud[i:j] + "</Grid>" + hud[j:]
hud = replace_once(hud, 'Clip="M -140,0 L 640,0 L 640,188 L -140,188 Z"',
                   'Clip="M -140,0 L 720,0 L 720,188 L -140,188 Z"')

# The old frame hid the effects at x616, before the new right-side space.
# Extend the fade to x690, preserve the existing vertical fade.
frame = re.compile(r'(<Grid ZPanel.ZIndex="[03]" Width="780" Height="172" Margin="-140,0,0,0"[^>]*><Grid.OpacityMask><LinearGradientBrush[^>]*>).*?(</LinearGradientBrush></Grid.OpacityMask>)',re.S)
def long_fade(m):
    stops = [(0,0),(390,0),(420,54),(450,210),(475,255),(605,255),(630,225),(655,145),(675,55),(695,0),(720,0)]
    gradient = "".join(f'<GradientStop Offset="{(x+140)/860:.6f}" Color="#{a:02X}FFFFFF"/>' for x,a in stops[1:])
    gradient = '<GradientStop Offset="0" Color="#00FFFFFF"/>'+gradient
    return m[1].replace('Width="780"','Width="860"') + gradient + m[2]
hud,n = frame.subn(long_fade,hud)
assert n==3,n
hud,n = re.subn(r'<Grid Width="640" Height="172" Margin="140,0,0,0"','<Grid Width="720" Height="172" Margin="140,0,0,0"',hud)
assert n==3,n

# Clip all speedline layers to the actual rear side of the front tire.
# The repeating patterns retain the original per-car rear anchor and speed gates.
for name in ("VML_Wind","VHO_SideAir"):
    marker=f'x:Name="{name}"'
    i=hud.rfind("<Grid",0,hud.index(marker))
    j=end_element(hud,i)
    block=hud[i:j]
    pos=block.index(">")+1
    content=block[pos:-7].replace("StaticResource VHO_TireAt", "StaticResource VHO_RelativeRearTire")
    clip='<Grid Width="360" Height="172" Margin="{Binding CarId, Converter={StaticResource VHO_FrontTireAt}}" HorizontalAlignment="Left" VerticalAlignment="Top" ClipToBounds="True">'
    hud=hud[:i]+block[:pos]+clip+content+"</Grid></Grid>"+hud[j:]

# Use the same live CurrentSeason property and the existing moving/standing logic.
def season_style(key,seasons,fill):
    base=f'<Style x:Key="{key}" TargetType="{{x:Type Path}}"><Setter Property="Visibility" Value="Collapsed"/><Setter Property="Fill" Value="{fill}"/><Style.Triggers>'
    return base+"".join(f'<DataTrigger Binding="{{Binding DataContext.CurrentSeason, ElementName=VML_SeasonSource}}" Value="{{x:Static local:Season.{s}}}"><Setter Property="Visibility" Value="Visible"/></DataTrigger>' for s in seasons)+"</Style.Triggers></Style>"

styles=season_style("VHO_PetalPink",("Spring","Summer"),"#FFF6A9C9")+season_style("VHO_PetalPale",("Spring","Summer"),"#FFFFDCEB")
styles+=season_style("VHO_AutumnLeaf",("Autumn",),"#FFDF8939")+season_style("VHO_WinterLeaf",("Winter",),"#FFC59A64")
styles+=season_style("VHO_Snowflake",("Winter",),"#FFF4FBFF")
hud=replace_once(hud,'<Style x:Key="VHO_LeafTint"',styles+'<Style x:Key="VHO_LeafTint"')

petal='M 5,1 C 2,-1 0,2 1,5 C 2,8 5,10 8,11 C 10,8 11,4 9,2 C 8,0 6,1 5,3 Z'
leaf='M 0,5 L 3,1 7,0 11,3 13,6 8,10 4,9 0,5 Z M 2,5 L 10,5'
flake='M 5,0 L 6,0 6,4 9,2 10,3 7,5 10,7 9,8 6,6 6,10 5,10 5,6 2,8 1,7 4,5 1,3 2,2 5,4 Z'
def shape(style,data,size):
    return f'<Path Width="{size}" Height="{size}" HorizontalAlignment="Center" VerticalAlignment="Center" Data="{data}" Stretch="Uniform" Style="{{StaticResource {style}}}"/>'

def seasonal_particles(index,size):
    petal_style="VHO_PetalPink" if index%2 else "VHO_PetalPale"
    winter=shape("VHO_WinterLeaf",leaf,size*.75) if index%4==0 else shape("VHO_Snowflake",flake,size*.72)
    return shape(petal_style,petal,size)+shape("VHO_AutumnLeaf",leaf,size)+winter

for group in ("Smoke","Leaf","Grit"):
    names=re.findall(r'x:Name="(VHO_'+group+r'\d+)"',hud)
    for name in names:
        index=int(re.search(r'\d+$',name)[0])
        at=hud.index(f'x:Name="{name}"')
        i=hud.rfind("<Grid Canvas.Left=",0,at)
        j=end_element(hud,i)
        block=hud[i:j]
        cut=block.index("</Grid.Style>")+len("</Grid.Style>")
        prefix=block[:cut]
        # Larger horizontal travel, rotating petal silhouettes and gradual fade.
        def spread(m):
            prop=m[1]; entries=m[2]
            if "TranslateTransform.X" in prop:
                entries=re.sub(r'Value="(-?[\d.]+)"',lambda a:f'Value="{float(a[1])*1.8:.3f}"',entries)
            return '<DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="'+prop+'">'+entries+'</DoubleAnimationUsingKeyFrames>'
        prefix=re.sub(r'<DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="([^"]+)">(.*?)</DoubleAnimationUsingKeyFrames>',spread,prefix,flags=re.S)
        size=(10+index%4*2) if group=="Smoke" else (10+index%3*2 if group=="Leaf" else 5+index)
        hud=hud[:i]+prefix+seasonal_particles(index,size)+"</Grid>"+hud[j:]

# Chain score scaling is applied by the installer's SlideSkill method after resource loading.
skill=(source/"HUDSkillControl.xaml").read_text("utf-8-sig")
for filename,content in (("A_Hud.xaml",hud),("HUDSkillControl.xaml",skill)):
    ET.fromstring(content)
    (target/filename).write_text(content,encoding="utf-8",newline="")
print(f"Mapped {len(fronts)} cars, 130 stock photographs, 1 fallback; {len(re.findall('VHO_Petal(?:Pink|Pale)',hud))} petal references.")
print("Wrote seasonal car card and 80% chain score.")
