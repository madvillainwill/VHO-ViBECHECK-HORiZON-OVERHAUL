"""Pause menu controls: one clear landing for every pad and arrow move in the VHO tree menu."""
import re,sys,os
F=os.path.join(sys.argv[1],'mod_left4_mediapc_UI_Scenes_Anthem_A_PauseMenu.xaml'); raw=open(F,'rb').read(); s=raw.decode('utf-8')
MARK='<!-- VHO_TreeGrid73 -->'
if MARK in s: print('controls: already applied'); sys.exit()
i0=s.index('<Grid x:Name="VHO_Tree"'); head,body=s[:i0],s[i0:]
# comments hold old copies of rows: leave them alone
com=[(m.start(),m.end()) for m in re.finditer(r'<!--.*?-->',body,re.S)]
N=r'TileMenuNavigationManager\.'; tags=[]
for m in re.finditer(r'<(?:local:)?(\w+)\b[^>]*?'+N+r'GridX="\d+"[^>]*>',body):
    if any(a<=m.start()<b for a,b in com): continue
    g=lambda k:(lambda r:int(r.group(1)) if r else None)(re.search(N+k+r'="(\d+)"',m.group(0)))
    tags.append(dict(a=m.start(),b=m.end(),t=m.group(0),x=g('GridX'),y=g('GridY'),w=g('GridWidth'),h=g('GridHeight'),main='AH_CampaignTile' in m.group(0)))
mains=sorted([t for t in tags if t['x']==0],key=lambda t:t['y']); sect=[t for t in mains if t['w']<7]; tail=[t for t in mains if t['w']==7]
assert [t['w'] for t in sect]==[1,2,3,4,5,6] and len(tail)==3,[(t['w'],t['y']) for t in mains]
y=0
for k,t in enumerate(sect,1):
    L=[r for r in tags if r['x']==k]; ys=sorted({r['y'] for r in L}); n=len(ys); assert ys==list(range(t['y'],t['y']+n)) and n==t['h'],(k,ys,t)
    t['new']=(y,3*n)                       # the main row spans its list plus one blank row at the end
    for r in L:
        j=ys.index(r['y']); r['new']=(y,2*n) if j==0 else (y+2*n+j-1,1)   # the first list row is the tall one, so Right always meets it
    y+=3*n
ty=sorted({t['y'] for t in tail})
for t in tail: t['new']=(y+ty.index(t['y']),1)
total=y+len(ty)
out=body
for t in sorted(tags,key=lambda t:-t['a']):
    ny,nh=t['new']; z=re.sub(r'('+N+r'GridY=")\d+"',lambda m:m.group(1)+str(ny)+'"',t['t'],count=1)
    if t['h'] is None: z=re.sub(r'('+N+r'GridY="\d+")',lambda m:m.group(1)+' TileMenuNavigationManager.GridHeight="%d"'%nh,z,count=1)
    else: z=re.sub(r'('+N+r'GridHeight=")\d+"',lambda m:m.group(1)+str(nh)+'"',z,count=1)
    assert z.count('GridHeight=')==1 and z.count('GridY=')==1
    out=out[:t['a']]+z+out[t['b']:]
e=out.index('</Grid.RowDefinitions>'); have=out[:e].count('<RowDefinition '); assert have==41
out=out[:e]+'<RowDefinition Height="0"/>'*(total-have)+out[e:]
s=head+MARK+out
import xml.dom.minidom
open(F,'wb').write(s.encode('utf-8')); print('controls: %d rows moved, grid %d -> %d'%(len(tags),have,total))
