"""Build 68: radar-style chevrons everywhere. Starts from build 67; writes only inside menu68.
You, friends and convoy share one size. Strangers are 25% smaller and 50% see-through."""
from pathlib import Path
import hashlib,shutil,re,sys
# Your own minimap chevron: the map draws it, so it turns with the car. Run with --hud-arrow for the old fixed one
# (that one was added because the map-drawn arrow shrank and blinked in estates, build 400).
MAPARROW="--hud-arrow" not in sys.argv
import xml.dom.minidom as X
here=Path(__file__).resolve().parent;src=here.parent/'menu67';o=here/'orig';out=here/'patched-resources'
sheet='mod_mapicons_mediapc_UI_Textures_hires_data_bound_Horizon_Map_icons_MapIcons_ForteMapIconSheet.swatchbin'
for p in (src/'patched-resources').iterdir():
    if p.name not in (sheet,sheet.replace('hires_','')):shutil.copy2(p,out/p.name)
def edit(name,reps):
    base=src/'patched-resources'/name
    b=(base if base.exists() else o/name).read_bytes()
    if base.exists():assert b==(o/name).read_bytes(),name
    t=b.decode('utf-8')
    for a,c,n in reps:
        assert t.count(a)==n,(name,t.count(a),a);t=t.replace(a,c)
    if 'HudVehicles' in name and MAPARROW:
        i=t.index('<Group name="vehicle_player_local_plain">');j=t.index('</Group>',i);g=t[i:j];z='<Texture resource_key="atlas_texture" />'
        assert g.count(z)==1;t=t[:i]+g.replace(z,'<Texture resource_key="vccc_driver_chevron_sheet" />')+t[j:]
    X.parseString(t.encode('utf-8'));(out/name).write_bytes(t.encode('utf-8'));print('ok',name)
M='mod_mapicons_mediapc_UI_MapProfiles_MapIncludes_'
f='<Filter tag="friend_state" value="friends" />';cv='<Filter tag="car_state" value="convoy" />';cr='<Filter tag="car_state" value="convoy_race_opponent" />'
# Small and see-through only for free-roam strangers; race and event opponents keep full size and visibility.
fr='<OrFilter><Filter tag="game_state" value="free_roam" /><Filter tag="local_player_game_state" value="free_roam" /></OrFilter>'
STR='<AndFilter>'+fr+''.join(q.replace('<Filter','<NotFilter') for q in(f,cv,cr))+'</AndFilter>'
def cond(key,mine,other):
    return f'<Resource key="{key}"><DefaultValue resource_key="{mine}" /><Value resource_key="{other}">{STR}</Value></Resource>'
edit(M+'MapIncludeHudVehicles.xml',[
 ('<Resource Key="vccc_chev_grey" r="222" g="226" b="232" a="255" />','<Resource Key="vccc_chev_grey" r="222" g="226" b="232" a="255" /><Resource Key="vho_chev_stranger" r="222" g="226" b="232" a="128" />',1),
 ('<DefaultValue resource_key="vccc_chev_grey" />','<DefaultValue resource_key="vccc_chev_grey" /><Value resource_key="vho_chev_stranger">'+STR+'</Value>',1),
 ('<DefaultValue resource_key="vccc_chev_size_other" />','<DefaultValue resource_key="vccc_chev_size_me" /><Value resource_key="vccc_chev_size_other">'+STR+'</Value>',1),
 ('<Resource Key="vccc_chev_size_me" value="17" />','<Resource Key="vccc_chev_size_me" value="11" />',1),
 ('<Resource Key="vccc_chev_size_other" value="17" />','<Resource Key="vccc_chev_size_other" value="8.25" /><Resource Key="vho_chev_far_me" value="13.6" /><Resource Key="vho_chev_far_other" value="10.2" />'+cond('vho_chev_far','vho_chev_far_me','vho_chev_far_other'),1),
 ('<TransformScale order="100" value="17"/>','<TransformScale order="100" resource_key="vccc_chev_size"/>',2),
 ('<TransformScale order="100" value="21"/>','<TransformScale order="100" resource_key="vho_chev_far"/>',2),
 ('<TransformScale order="100" value="13" />','<TransformScale order="100" value="8.25" />',1)]+([
 ('<TransformScale order="100" value="0.01" /> <!-- VML: the HUD draws my arrow -->','<TransformScale order="100" resource_key="vccc_chev_size_me" /> <!-- the map draws my arrow, so it turns with the car -->',1),
 ('<ColourPrimary resource_key="vccc_hidden" /> <!-- the HUD draws my arrow -->','<ColourPrimary r="171" g="60" b="248" a="255" />',1),
 ('<ColourSecondary resource_key="vccc_hidden" />','<ColourSecondary r="171" g="60" b="248" a="255" />',1)] if MAPARROW else []))
edit(M+'MapIncludeSharedResources.xml',[
 ('<Resource key="vho_my_arrow" value="0.4" factor="1" />','<Resource key="vho_my_arrow" value="0.25" factor="1" /><Resource key="vho_other_arrow" value="0.1875" factor="1" />',1),
 ('<Resource key="vho_my_arrow" value="0.16" />','<Resource key="vho_my_arrow" value="0.16" /><Resource key="vho_other_arrow" value="0.12" />',1)])
q='<TransformScale value="0.25" factor="1" /> <!-- VML fix_chevrons v1'
edit(M+'MapIncludeMainVehicles.xml',[
 (q+': AI racers','<TransformScale resource_key="vho_other_arrow" /> <!-- VML fix_chevrons v1: AI racers',1),
 (q+' -->','<TransformScale resource_key="vho_people_arrow" /> <!-- VML fix_chevrons v1 -->',2),
 (' <!-- half your size -->','',1),
 ('r="222" g="226" b="232" a="191" />','r="222" g="226" b="232" a="255" /><Resource Key="vho_pm_stranger" r="222" g="226" b="232" a="128" />',1),
 ('<DefaultValue resource_key="vccc_pm_people_other" />','<DefaultValue resource_key="vccc_pm_people_other" /><Value resource_key="vho_pm_stranger">'+STR+'</Value>',1),
 ('r="0" g="184" b="172" a="191" />','r="0" g="184" b="172" a="255" />',1),
 ('r="132" g="248" b="215" a="191" />','r="132" g="248" b="215" a="255" />'+cond('vho_people_arrow','vho_my_arrow','vho_other_arrow'),1)])
for v,a,b in(('map_none','0.86','0.5556'),('map_clear','0.86','0.5556'),('sharp','0.86','0.5556'),('map_mini','1.30','0.8398')):
    edit(f'mod_{v}_mediapc_UI_Controls_HUDAnnaControl.xaml',[
     (f'<Grid.LayoutTransform><ScaleTransform ScaleX="{a}" ScaleY="{a}"/></Grid.LayoutTransform>\n'.replace('\n',''),f'<Grid.LayoutTransform><ScaleTransform ScaleX="{b}" ScaleY="{b}"/></Grid.LayoutTransform>',1),
     (' Fill="#F8000000" Stroke="#F8000000" StrokeThickness="0.85"/>',' Fill="#C0000000"/>',1)]+([
     ('IsHitTestVisible="False"> <!-- Player marker beneath','IsHitTestVisible="False" Visibility="Collapsed"> <!-- the map draws my arrow --> <!-- Player marker beneath',1)] if MAPARROW else []))
r='<Viewbox Stretch="Uniform" Visibility="{Binding ProximityCarType, Converter={StaticResource VML_RadarIsOther}}">'
edit('mod_radar_mediapc_UI_Controls_HUDProximityRadarControl.xaml',[(r,r.replace('<Viewbox ','<Viewbox Width="12" Opacity="0.5" '),1)])
d=(out/sheet).read_bytes();fp='L%d:%s'%(len(d),hashlib.sha256(d[:1048576]+d[-1048576:]).hexdigest().upper());full=hashlib.sha256(d).hexdigest().upper()
old=(o/sheet).read_bytes();assert hashlib.sha256(old[:1048576]+old[-1048576:]).hexdigest().upper().startswith('9BEFD101C816')
assert fp!='L%d:%s'%(len(old),hashlib.sha256(old[:1048576]+old[-1048576:]).hexdigest().upper())
for ed in('Light','Full'):
    s=(src/f'{ed}.6.0.cs').read_bytes().decode('utf-8-sig');nl='\r\n' if '\r\n' in s else '\n';s=s.replace('\r\n','\n')
    k=s.index('		if (rel == "mediapc/UI/Textures/hires/data_bound/Horizon_Map/icons/MapIcons/ForteMapIconSheet.swatchbin" && sample');e=s.index('		}\n',k)+4
    blk=s[k:e];new=re.sub(r'L2097292:[0-9A-F]{64}',fp,blk);new=re.sub(r'return "[0-9A-F]{64}"',f'return "{full}"',new);assert new!=blk and full in new and fp in new
    s=s[:e]+new+s[e:];n=s.count('6.0.0.67');assert n==2;s=s.replace('6.0.0.67','6.0.0.68')
    (here/f'{ed}.6.0.cs').write_bytes(b'\xef\xbb\xbf'+s.replace('\n',nl).encode());print(ed,'source written')
