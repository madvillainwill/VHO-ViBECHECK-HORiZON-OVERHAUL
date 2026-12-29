"""Your own minimap arrow turns with the car again.
The map draws it with the same size rule as every other player's arrow; the HUD's fixed one is switched off.
Usage: item_chevron79.py <src> <res>"""
import sys
from pathlib import Path
import xml.dom.minidom as X
MARK='VHO_CarArrow79'
SIZE='28.8'   # 22 x 1.7 / 1.3: the size it had on screen, because the map picture itself is drawn 1.3x bigger
VEH='mod_mapicons_mediapc_UI_MapProfiles_MapIncludes_MapIncludeHudVehicles.xml'
def rep(t,a,b): assert t.count(a)==1,(t.count(a),a[:90]); return t.replace(a,b)
def vehicles(t):
    i=t.index('<Group name="vehicle_player_local_plain">'); j=t.index('</Group>',i); b=t[i:j]
    b=rep(b,'<TransformScale order="100" value="0.01" /> <!-- the HUD draws my arrow -->','<TransformScale order="100" value="%s" /> <!-- %s: the map draws my arrow, so it turns with the car -->'%(SIZE,MARK))
    for c in('ColourPrimary','ColourSecondary'): b=rep(b,'<%s resource_key="vccc_hidden" />'%c,'<%s r="171" g="60" b="248" a="255" />'%c)
    assert '<TransformIconOrientation order="150" />' in b and 'vccc_hidden' not in b
    return t[:i]+b+t[j:]
def hud(t):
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
