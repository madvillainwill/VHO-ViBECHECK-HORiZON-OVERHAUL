"""Build 69: chevron "4A" (sheet69.py draws it) and layers on the minimap. Starts from build 68; writes only inside menu69.
Free roam, bottom to top: strangers, friends, convoy, you. A friend in your convoy counts as convoy.
Races and events keep build 68's order. Everyone else's car stays under the event icons, which the game draws together at 200."""
from pathlib import Path
import hashlib,re
import xml.dom.minidom as X
here=Path(__file__).resolve().parent; src=here.parent/'menu68'; out=here/'patched-resources'
name='mod_mapicons_mediapc_UI_MapProfiles_MapIncludes_MapIncludeHudVehicles.xml'
sheet='mod_mapicons_mediapc_UI_Textures_hires_data_bound_Horizon_Map_icons_MapIcons_ForteMapIconSheet.swatchbin'
t=(src/'patched-resources'/name).read_bytes().decode('utf-8')
FR='<OrFilter><Filter tag="game_state" value="free_roam" /><Filter tag="local_player_game_state" value="free_roam" /></OrFilter>'
CV='<OrFilter><Filter tag="car_state" value="convoy" /><Filter tag="car_state" value="convoy_race_opponent" /></OrFilter>'
FD='<Filter tag="friend_state" value="friends" /><NotFilter tag="car_state" value="convoy" /><NotFilter tag="car_state" value="convoy_race_opponent" />'
RES=('<Resource key="vho_chev_layer"><DefaultValue value="0" /><Value value="5"><AndFilter>'+FR+FD+'</AndFilter></Value>'
     '<Value value="10"><AndFilter>'+FR+CV+'</AndFilter></Value></Resource>')
a='<Resource Key="vccc_chev_size_me" value="11" />'; assert t.count(a)==1; t=t.replace(a,RES+a)
for g,n in(('vehicle_player_remote_plain',5),('vho_nearby_free_roam',3)):
    i=t.index(f'<Group name="{g}">'); j=t.index('</Group>',i)
    b,k=re.subn(r'(<Symbolizer type="icon" sort_order="\d+" ?>)',r'\1<SortOrderOffset resource_key="vho_chev_layer" />',t[i:j]); assert k==n,(g,k)
    t=t[:i]+b+t[j:]
assert t.count('<SortOrderOffset')==8; X.parseString(t.encode('utf-8')); (out/name).write_bytes(t.encode('utf-8')); print('ok',name)
def fp(p):
    d=p.read_bytes(); return 'L%d:%s'%(len(d),hashlib.sha256(d[:1048576]+d[-1048576:]).hexdigest().upper()),hashlib.sha256(d).hexdigest().upper()
new,old=fp(out/sheet),fp(src/'patched-resources'/sheet); assert new[0]!=old[0]
for ed in('Light','Full'):
    s=(src/f'{ed}.6.0.cs').read_bytes().decode('utf-8-sig'); nl='\r\n' if '\r\n' in s else '\n'; s=s.replace('\r\n','\n')
    k=s.index('		if (rel == "mediapc/UI/Textures/hires/data_bound/Horizon_Map/icons/MapIcons/ForteMapIconSheet.swatchbin" && sample == "'+old[0]+'")'); e=s.index('		}\n',k)+4
    blk=s[k:e]; assert blk.count(old[0])==1 and blk.count(old[1])==1; s=s[:e]+blk.replace(old[0],new[0]).replace(old[1],new[1])+s[e:]
    for v in('AssemblyFileVersion','AssemblyVersion'):
        z=f'{v}("6.0.0.68")'; assert s.count(z)==1; s=s.replace(z,z.replace('.68','.69'))
    (here/f'{ed}.6.0.cs').write_bytes(b'\xef\xbb\xbf'+s.replace('\n',nl).encode()); print(ed,'source written')
