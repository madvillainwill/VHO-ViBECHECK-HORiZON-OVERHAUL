"""Your own minimap arrow turns with the car again.
The map draws it with the same size rule as every other player's arrow; the HUD's fixed one is switched off.
Usage: item_chevron79.py <src> <res>"""
import sys
from pathlib import Path
import xml.dom.minidom as X
MARK='VHO_CarArrow79'
SIZE='15.2'   # measured in the game: 28.8 drew it 104 wide, the build before drew it 55 wide (28.8 x 55 / 104)
VEH='mod_mapicons_mediapc_UI_MapProfiles_MapIncludes_MapIncludeHudVehicles.xml'
def rep(t,a,b): assert t.count(a)==1,(t.count(a),a[:90]); return t.replace(a,b)
def vehicles(t):
    # friends and convoy the same size as mine, strangers three quarters of it, as before
    t=rep(t,'<Resource Key="vccc_chev_size_me" value="22" />','<Resource Key="vccc_chev_size_me" value="%s" />'%SIZE); t=rep(t,'<Resource Key="vccc_chev_size_other" value="16.5" />','<Resource Key="vccc_chev_size_other" value="11.4" />')
    i=t.index('<Group name="vehicle_player_local_plain">'); j=t.index('</Group>',i); b=t[i:j]
    b=rep(b,'<TransformScale order="100" value="0.01" /> <!-- the HUD draws my arrow -->','<TransformScale order="100" value="%s" /> <!-- %s: the map draws my arrow, so it turns with the car -->'%(SIZE,MARK))
    for c in('ColourPrimary','ColourSecondary'): b=rep(b,'<%s resource_key="vccc_hidden" />'%c,'<%s r="171" g="60" b="248" a="255" />'%c)
    assert '<TransformIconOrientation order="150" />' in b and 'vccc_hidden' not in b
    return t[:i]+b+t[j:]
# the driving map stopped at a hard right edge, the paused one melts away. Same four edge brushes
# as the pause map now. The friends' arrows at the map's edge are drawn outside these, so they stay solid.
import re
SHIP=Path(__file__).resolve().parents[3]/'ship'
BR=r'<LinearGradientBrush x:Key="%s"[^>]*>.*?</LinearGradientBrush>'
def fade(t):
    P=(SHIP/'mod__left4__mediapc_UI_Scenes_Anthem_A_PauseMenu.xaml').read_bytes().decode('utf-8'); n=0
    for k in('VCCC_Brush_RectangularMapAlpha','VML_Brush_MapCorner','VML_Brush_MapLowerEdge','VML_Brush_MapFrameFade'):
        new=re.findall(BR%k,P,re.S); old=re.findall(BR%k,t,re.S); assert len(new)==1 and len(old)<=1,(k,len(new),len(old))
        if old: t=t.replace(old[0],new[0]); n+=1
    assert n>=3,n; return t
def hud(t):
    t=fade(t)
    return rep(t,'Style="{StaticResource VCCC_Style_HideInCopter}"> <!-- VHO_Estate73 -->','Visibility="Collapsed"> <!-- VHO_Estate73 --> <!-- %s: the map draws it -->'%MARK)
def main(res):
    new=[]
    for n,f in [(VEH,vehicles)]+[('mod_%s_mediapc_UI_Controls_HUDAnnaControl.xaml'%v,hud) for v in('sharp','map_clear','map_mini','map_none')]:
        p=Path(res)/n; raw=p.read_bytes(); crlf=b'\r\n' in raw; t=raw.decode('utf-8').replace('\r\n','\n')
        if MARK in t: print('already done',n); continue
        t=f(t); X.parseString(t.encode('utf-8')); new.append((p,t.replace('\n','\r\n') if crlf else t))
    for p,t in new: p.write_bytes(t.encode('utf-8'))
    print('chevron79:',len(new),'files')
if __name__=='__main__': main(sys.argv[2])
