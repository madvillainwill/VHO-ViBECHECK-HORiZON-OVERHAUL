"""Build 79, items 1, 2, 3 and 14.
 1  Settings screen opened from the title screen: the prompt row sits at the far left, right under "Welcome, <name>".
    Opened from the in-game pause menu it stays where pause has it (the player card is in that corner).
 2  Button prompts: no purple fill, no box around the key name, plain light grey border; the border alone lights up.
 3  Scrollbar: violet at the top to teal at the bottom, on the bar itself.
14  Car choice menu: 4 rows. The installer works the tile size out per screen, so this is a change in both editions' code.
Usage: python item_settings79.py <src folder> <res folder>.  A second run changes nothing.
Needs items/picks/settings79/A_OptionsMenu.xaml (the game's own settings screen, untouched)."""
import sys
from pathlib import Path
import xml.dom.minidom as X
MARK='VHO_Settings79'
GREY='#FFB4B9C2'; LIT='#FFA970FF'
STY='mod_mono_mediapc_UI_Resources_Anthem_Global_DefaultStyles.xaml'
KITS=['mod_%s_mediapc_UI_Resources_Anthem_Global_KitParts.xaml'%v for v in('left4','mono')]
OPT='mod_mono_mediapc_UI_Scenes_Anthem_A_OptionsMenu.xaml'; OPTLINE=OPT+'\tmod:mono:mediapc/UI/Scenes/Anthem/A_OptionsMenu.xaml'
SPLASH='mod_startlist_mediapc_UI_Scenes_Anthem_A_Splash.xaml'
STOCK=Path(__file__).resolve().parent/'settings79'/'A_OptionsMenu.xaml'
# the row's own place is 584,8; "Welcome" starts at 68 and its line ends at 72 (A_Splash)
DX,DY=68-584,72-8
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:120]); return t.replace(a,b)
def styles(t):
    # controller prompts: only the frame changes, the button pictures stay as they are
    t=rep(t,'<Border x:Name="VHO_Pad61" Background="#E9000000" BorderThickness="1.35" CornerRadius="4" Margin="0,0,9,0" IsHitTestVisible="False" Visibility="Collapsed" BorderBrush="#FFA970FF"/>',
            '<Border x:Name="VHO_Pad61" Background="#E9000000" BorderThickness="1.35" CornerRadius="4" Margin="0,0,9,0" IsHitTestVisible="False" Visibility="Collapsed" BorderBrush="%s"/>'%GREY)
    i=t.index('<ControlTemplate x:Key="A_ControlTemplate_ControllerButtonControl_Keyboard"'); j=t.index('</ControlTemplate>',i); k=t[i:j]
    k=rep(k,'Visibility="Collapsed" BorderBrush="#FFA970FF"><Border x:Name="VHO_KeyFill73" Background="#47A970FF" CornerRadius="2.65" Visibility="Collapsed"/></Border>',
            'Visibility="Collapsed" BorderBrush="%s"/><!-- %s: the border lights up, nothing fills -->'%(GREY,MARK))
    k=rep(k,'<Setter TargetName="VHO_KeyFill73" Property="Visibility" Value="Visible"/>','<Setter TargetName="VHO_Key61" Property="BorderBrush" Value="%s"/><Setter TargetName="VHO_Key61" Property="BorderThickness" Value="2.4"/>'%LIT)
    k=rep(k,'<local:FZMaterial x:Name="OutlineShadow"\n','<local:FZMaterial x:Name="OutlineShadow" Visibility="Collapsed"\n')
    # the key name keeps a soft dark backing only where it stands alone (no frame around the whole prompt)
    k=rep(k,'<local:FZMaterial Color="#FF08090C"\n','<local:FZMaterial x:Name="VHO_KeyBack79" Color="#B0000000"\n')
    a=k.index('<local:FZMaterial Preset="{StaticResource A_FZMaterialPresetRoundtangleStroke_FlatPanel_Thin_Inner_All}"\n'); b=k.index('Color="#B8BFC5D0" Margin="-0.5"/>',a)+len('Color="#B8BFC5D0" Margin="-0.5"/>')
    assert k.count('Color="#B8BFC5D0"')==1 and b-a<260; k=k[:a].rstrip(' ')+k[b:].lstrip('\n')
    k=rep(k,'<local:FZMaterial x:Name="Shine" Margin="-0.5" Opacity="0">','<local:FZMaterial x:Name="Shine" Margin="-0.5" Opacity="0" Visibility="Collapsed">')
    k=rep(k,'<Setter TargetName="VHO_Key61" Property="Visibility" Value="Visible"/>','<Setter TargetName="VHO_Key61" Property="Visibility" Value="Visible"/><Setter TargetName="VHO_KeyBack79" Property="Color" Value="#00000000"/>')
    assert 'VHO_KeyFill73' not in k
    return t[:i]+k+t[j:]
def kit(t):
    i=t.index('x:Key="H_Style_ScrollBar"'); j=t.index('x:Name="ThumbMaterial"',i); a=t.rindex('<FZMaterial',i,j); e='</FZMaterial.Preset>'; b=t.index('</FZMaterial>',t.index(e,j))+len('</FZMaterial>')
    old=t[a:b]; assert old.count('<FZMaterial\n')==1 and 'Color="#FF9B30FF"' in old and len(old)<900,old; assert t.count(old)==1
    new='<Border x:Name="ThumbMaterial" CornerRadius="4"><!-- %s --><Border.Background><LinearGradientBrush StartPoint="0,0" EndPoint="0,1"><GradientStop Offset="0" Color="#FFA970FF"/><GradientStop Offset="1" Color="#FF26E0C4"/></LinearGradientBrush></Border.Background></Border>'%MARK
    return t[:a]+new+t[b:]
def options(t):
    return rep(t,'''        <ContentControl
            x:Name="BottomBar"
            Style="{StaticResource A_Style_ButtonBar}">
''','''        <ContentControl
            x:Name="BottomBar">
            <!-- %s: under "Welcome" on the title screen, unmoved when opened from pause -->
            <ContentControl.Style>
                <Style TargetType="ContentControl" BasedOn="{StaticResource A_Style_ButtonBar}">
                    <Style.Triggers>
                        <DataTrigger Binding="{Binding IsInPauseFlow, RelativeSource={RelativeSource FindAncestor, AncestorType=Page}}" Value="False">
                            <Setter Property="RenderTransform">
                                <Setter.Value>
                                    <TranslateTransform X="%d" Y="%d"/>
                                </Setter.Value>
                            </Setter>
                        </DataTrigger>
                    </Style.Triggers>
                </Style>
            </ContentControl.Style>
'''%(MARK,DX,DY))
def splash(t):
    # the title screen's two framed prompts get the same plain frame
    for n,c in(('161','#FFA970FF'),('261','#FF26E0C4')):
        i=t.index('<Border x:Name="VHO_StartAction%s"'%n); j=t.index('>',i); old=t[i:j]; assert t.count(old)==1
        t=t[:i]+rep(old,'BorderBrush="%s"'%c,'BorderBrush="%s"'%GREY)+t[j:]
    return rep(t,'<!-- Align both idle hints with the first Welcome row. The game swaps states. -->','<!-- Align both idle hints with the first Welcome row. The game swaps states. --> <!-- %s: plain frames -->'%MARK)
def code(t):
    t=rep(t,'(num30 - num29) / 801.5999999999999)','(num30 - num29) / 1068.8 /* %s: 4 rows of 267.2 */)'%MARK)
    t=rep(t,'double arg5 = (num30 - num29 - 3.0 * num38) / 2.0;','double arg5 = (num30 - num29 - 4.0 * num38) / 2.0;')
    return rep(t,'"Height=\\"" + F(3.0 * num38) + "\\""','"Height=\\"" + F(4.0 * num38) + "\\""')
def main(src,res):
    src,res=Path(src),Path(res); new=[]
    def do(p,f,xml,raw=None):
        raw=p.read_bytes() if raw is None else raw; bom=raw.startswith(b'\xef\xbb\xbf'); crlf=b'\r\n' in raw; t=raw.decode('utf-8-sig').replace('\r\n','\n')
        if MARK in t: print('already done',p.name); return
        if xml: t=f(t); X.parseString(t.encode('utf-8')); out=(t.replace('\n','\r\n') if crlf else t)
        else: out=f(raw.decode('utf-8-sig'))   # code: single-line edits, line ends untouched
        assert MARK in out; new.append((p,(b'\xef\xbb\xbf' if bom else b'')+out.encode('utf-8')))
    do(res/STY,styles,True)
    for n in KITS: do(res/n,kit,True)
    do(res/SPLASH,splash,True)
    do(res/OPT,options,True,None if (res/OPT).exists() else STOCK.read_bytes())
    for ed in('Light','Full'): do(src/(ed+'.6.0.cs'),code,False)
    p=res/'new-resources.tsv'; rows=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in rows else '\n'
    if OPTLINE not in rows.replace('\r\n','\n').split('\n'):
        if rows and not rows.endswith(nl): rows+=nl
        new.append((p,(rows+OPTLINE+nl).encode('utf-8')))
    for p,b in new: p.write_bytes(b)
    print('settings79:',len(new),'files')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
