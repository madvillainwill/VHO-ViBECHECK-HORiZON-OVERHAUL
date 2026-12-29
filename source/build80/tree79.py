"""Tree menus: how they look and move.
 Pause menu   a main row shows its list at once; Up and Down stay in the column you are in; the column you are not in is faded.
 Garage       the arrow keys stop on the main row (its list opens beside it) instead of jumping into the list.
 Everywhere   the picked row is one flat violet with white text and a white edge; the lines are white; the edge is the same on all four sides.
Files: left4 PauseMenu, DestinationMenu, Upgrades, SkillTree; afterhours SelectUpgradeArea, SelectUpgradePart, TuningOptions; mono TuningOptions, SkillTree.
The pause menus of mono and pause4 have no tree, so they are not touched.
Usage: item_tree79.py <src> <res>"""
import sys,re
from pathlib import Path
import xml.dom.minidom as X
MARK='VHO_Tree79'
SHIP=Path(__file__).resolve().parents[3]/'ship'
PICK='#FF5B21B6'; WHITE='#FFFFFFFF'; DIM='#80000000'
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:120]); return t.replace(a,b)
def part(t,a,b,f):                              # change only what lies between a and the next b
    assert t.count(a)==1,(t.count(a),a); i=t.index(a); j=t.index(b,i)+len(b); return t[:i]+f(t[i:j])+t[j:]
SEL='{Binding (AttachedTileMenu.TileMenuNavigationManager).SelectedTile.(TileMenuNavigationManager.%s), RelativeSource={RelativeSource AncestorType=Page}, FallbackValue=%d}'
def dt(b,v,s): return '<DataTrigger Binding="%s" Value="%s">%s</DataTrigger>'%(b,v,s)
def md(cs,s): return '<MultiDataTrigger><MultiDataTrigger.Conditions>'+''.join('<Condition Binding="%s" Value="%s"/>'%c for c in cs)+'</MultiDataTrigger.Conditions>%s</MultiDataTrigger>'%s
def st(p,v,n=None): return '<Setter %sProperty="%s" Value="%s"/>'%('TargetName="%s" '%n if n else '',p,v)
SELF='{Binding (TileMenuNavigationManager.%s), RelativeSource={RelativeSource Self}}'
def on(k): return [(SEL%('GridX',0),0),(SEL%('GridWidth',0),k)]      # main row k is picked: only main rows are 1 to 6 wide in column 0
def cover(): return '<Border x:Name="VHO_Dim79" Background="%s" IsHitTestVisible="False" Visibility="Collapsed"/>'%DIM
SHOW=st('Visibility','Visible','VHO_Dim79'); HIDE=st('Visibility','Collapsed','VHO_Dim79')
# "a list is in use" = the picked tile is not in column 0. Then every row is out of reach of the keys, except the main column's own row and the
# rows of the list itself (their own trigger, further down, gives it back). The mouse still reaches all. Same rule as VHO_ClosedParent59 in the garage.
INLIST=('{Binding (AttachedTileMenu.TileMenuNavigationManager).SelectedTile.(TileMenuNavigationManager.GridX), RelativeSource={RelativeSource AncestorType=Page}, FallbackValue={x:Static CompareResult.LessThan}, Converter={CompareConverter Value=0}}','{x:Static CompareResult.GreaterThan}')
AWAY=md([INLIST,('{Binding IsMouseOver, RelativeSource={RelativeSource Self}}','False')],st('Focusable','False'))
BACK=st('Focusable','True')
def close(t): i=t.rindex('</'); return t[:i]+'<!-- %s -->'%MARK+t[i:]

def pause(t):
    # lines
    t=rep(t,'Stroke="#FF414958"','Stroke="%s"'%WHITE,8); t=rep(t,'Background="#FF7129BE"','Background="%s"'%WHITE,6)
    # the row box: one edge, wide enough to always fill a whole pixel at 66% UI scale (this tree is drawn at 0.704)
    t=rep(t,'<Border x:Name="VHO_QuietRim59" IsHitTestVisible="False" CornerRadius="0" BorderBrush="#FF000000" BorderThickness="1"/>','',5)
    t=rep(t,'<Border x:Name="StrokeHighlight" BorderThickness="1.35" ','<Border x:Name="StrokeHighlight" BorderThickness="2.9" SnapsToDevicePixels="True" ',2)
    t=rep(t,'Background="#FF9299A5" Height="1.35"/>','Background="%s" Height="3"/>'%WHITE+cover(),2)
    # picked row
    a='<ControlTemplate\n        TargetType="FZButton" x:Key="AH_CampaignTile">'; t=rep(t,a,'<SolidColorBrush x:Key="VHO_PickEdge79" Color="%s"/>\n            '%WHITE+a)
    focus='<DataTrigger Binding="{Binding IsKeyboardFocused, RelativeSource={RelativeSource AncestorType={Type ContentControl}}}" Value="True"><Setter TargetName="RowText" Property="Color" Value="#FFFFFFFF"/></DataTrigger>'
    t=rep(t,focus,focus.replace('</DataTrigger>',st('Color',PICK,'PickedFill')+'</DataTrigger>'),5)
    last='<Trigger Property="IsKeyboardFocused" Value="True"><Setter TargetName="StrokeHighlight" Property="Opacity" Value="1"/><Setter TargetName="StrokeHighlight" Property="BorderBrush" Value="{DynamicResource VHO_MenuFocusBrush60}"/></Trigger></ControlTemplate.Triggers>'
    new='<Trigger Property="IsMouseOver" Value="True">'+HIDE+'</Trigger><Trigger Property="IsKeyboardFocused" Value="True">'+st('Opacity','1','StrokeHighlight')+st('BorderBrush','{StaticResource VHO_PickEdge79}','StrokeHighlight')+HIDE+'</Trigger></ControlTemplate.Triggers>'
    # main rows: faded while a list is in use, the open one less
    def main(s):
        tr=dt(*INLIST,SHOW)+''.join(md([(SELF%'GridWidth',k),(SEL%('GridX',0),k)],st('Opacity','0.5','VHO_Dim79')) for k in range(1,7))
        return rep(s,last,tr+new)
    t=part(t,'x:Key="AH_CampaignTile"','</ControlTemplate>',main)
    # list rows: also out while their main row is picked, faded then; a lock on locked ones, above the fade
    def rows(s):
        s=rep(s,cover(),cover()+'<FZMaterial x:Name="VHO_Lock79" ImageSource="/ForzaUI;component/Textures/Anthem/Icons/TiledMenus/SlotMenu/Locked.png" Color="%s" Width="38" Height="30" Margin="20,0,0,0" HorizontalAlignment="Left" VerticalAlignment="Center" IsHitTestVisible="False" Visibility="Collapsed"/>'%WHITE)
        out=st('Opacity','1','VHO_Fold')+st('IsHitTestVisible','True','VHO_Fold')
        tr=''.join(md([(SELF%'GridX',k)]+on(k),out) for k in range(1,7))+dt(SEL%('GridX',1),0,SHOW)+dt(SELF%'LockState','{x:Static LockState.Locked}',st('Visibility','Visible','VHO_Lock79'))
        old=st('IsHitTestVisible','True','VHO_Fold')+'</MultiDataTrigger>'; s=rep(s,old,old.replace('</',BACK+'</'),6)      # the six that open a list
        s=rep(s,'<ControlTemplate.Triggers>','<ControlTemplate.Triggers>\n        '+AWAY)
        return rep(s,last,tr+new)
    t=part(t,'x:Key="VHO_ListTile"','</ControlTemplate>',rows)
    t=part(t,'x:Key="VML_TreeOption"','</DataTemplate>',lambda s:rep(s,'<DataTemplate.Triggers>','<DataTemplate.Triggers>'+dt('{Binding (TileMenuNavigationManager.LockState), RelativeSource={RelativeSource AncestorType=FZButton}}','{x:Static LockState.Locked}',st('Color','#FF9298A6','RowText'))))
    def offer(s):
        s=rep(s,'InnerColor="#FFA970FF"','InnerColor="%s"'%WHITE); s=rep(s,'    <ContentControl x:Name="Breadcrumb"','    '+cover()+'\n    <ContentControl x:Name="Breadcrumb"')
        out=st('Opacity','1','VHO_FoldOffer')+st('IsHitTestVisible','True','VHO_FoldOffer')
        s=rep(s,'<Setter TargetName="VHO_FoldOffer" Property="IsHitTestVisible" Value="True"/></DataTrigger>','<Setter TargetName="VHO_FoldOffer" Property="IsHitTestVisible" Value="True"/>'+BACK+'</DataTrigger>')
        s=rep(s,'<ControlTemplate.Triggers>','<ControlTemplate.Triggers>\n   '+AWAY+md(on(6),out)+'\n   '+dt(SEL%('GridX',1),0,SHOW))
        return rep(s,'<Trigger Property="IsKeyboardFocused" Value="True">','<Trigger Property="IsKeyboardFocused" Value="True">'+HIDE)
    t=part(t,'x:Key="VHO_OfferTile"','</ControlTemplate>',offer)
    # the line to each list
    for k in range(1,7):
        a='<Style TargetType="Grid"><Setter Property="Visibility" Value="Collapsed"/><Style.Triggers>'+'<DataTrigger Binding="%s" Value="%d">'%(SEL%('GridX',0),k)+'<Setter Property="Visibility" Value="Visible"/></DataTrigger>'
        t=rep(t,a,a+md(on(k),st('Visibility','Visible')))
    # main rows: open look while picked; out of reach while another row's list is in use, so Up and Down stay in that list
    for k in range(1,7):
        s='<Style.Triggers>'; a='<DataTrigger Binding="%s" Value="%d"><Setter Property="ContentTemplate" Value="{StaticResource VML_OpenRow}"/>'%(SEL%('GridX',0),k)
        t=rep(t,s+a+'</DataTrigger>',s+AWAY+a+BACK+'</DataTrigger>'+md(on(k),st('ContentTemplate','{StaticResource VML_OpenRow}')))
    for n in('Settings','ExitToDesktop'): t=part(t,'x:Name="PART_Button_Campaign_%s"'%n,'</FZButton.Style>',lambda s:rep(s,'<Style.Triggers>','<Style.Triggers>'+AWAY))
    def sync(s):
        s=rep(s,'Style="{StaticResource H_Style_SyncAndExitTile}" ','')
        return rep(s,'</FZButton.Resources>','</FZButton.Resources><FZButton.Style><Style TargetType="{Type FZButton}" BasedOn="{StaticResource H_Style_SyncAndExitTile}"><Style.Triggers>'+AWAY+'</Style.Triggers></Style></FZButton.Style>')
    t=part(t,'x:Name="PART_Button_Campaign_SyncAndExit"','<FZButton.DataContext>',sync)
    return rep(t,'<!-- VHO_TreeGrid73 -->','<!-- VHO_TreeGrid73 --><!-- %s -->'%MARK)

def outline(s,color): # garage rows are drawn at full size, so the edge is 2.05
    s=rep(s,'<Border x:Name="VHO_RowOutline59" BorderThickness="1.35" ','<Border x:Name="VHO_RowOutline59" BorderThickness="2.05" SnapsToDevicePixels="True" ')
    s,n=re.subn(r'<Border x:Name="VHO_NavRim59_\w+" IsHitTestVisible="False" CornerRadius="0" BorderBrush="#FF000000" BorderThickness="1"/>','',s); assert n==1,n
    s=s.replace('#FF414958',WHITE).replace('#FF786B96',WHITE)
    a='<Trigger Property="IsKeyboardFocusWithin" Value="True"><Setter TargetName="VHO_RowOutline59" Property="Opacity" Value="1"/><Setter TargetName="VHO_RowOutline59" Property="BorderBrush" Value="{DynamicResource VHO_MenuFocusBrush60}"/></Trigger></ControlTemplate.Triggers>'
    return rep(s,a,'<Trigger Property="IsMouseOver" Value="True">'+HIDE+'</Trigger><Trigger Property="IsKeyboardFocusWithin" Value="True">'+color+st('Opacity','1','VHO_RowOutline59')+st('BorderBrush','{StaticResource VHO_PickEdge79}','VHO_RowOutline59')+HIDE+'</Trigger></ControlTemplate.Triggers>')
def garage(t):
    t=rep(t,'        <DataTemplate x:Key="VML_GarageRowText">','        <SolidColorBrush x:Key="VHO_PickEdge79" Color="%s"/><!-- %s -->\n        <DataTemplate x:Key="VML_GarageRowText">'%(WHITE,MARK))
    end=re.compile(r'(<Border x:Name="VHO_RowOutline59"[^>]*/>)')
    def row(o):
        def f(s):
            s=outline(s,st('Color',PICK,'RowFill')); s,n=end.subn(lambda m:m[1]+cover(),s); assert n==1
            return rep(s,'<ControlTemplate.Triggers>','<ControlTemplate.Triggers>'+dt(SEL%('GridX',0),1,SHOW+(st('Opacity','0.5','VHO_Dim79') if o else '')))
        return f
    t=part(t,'x:Key="VML_GarageRowClosed"','</ControlTemplate>',row(0)); t=part(t,'x:Key="VML_GarageRowOpen"','</ControlTemplate>',row(1))
    def tile(s):
        s=outline(s,st('Color',PICK,'BackgroundMaterial')+st('Opacity','1','BackgroundMaterial')); s,n=end.subn(lambda m:m[1]+cover(),s); assert n==1
        s=rep(s,'''                <Trigger Property="TileMenuNavigationManager.InitialSelection" Value="True">
                    <Setter TargetName="LineUp" Property="Visibility" Value="Collapsed"/>
                </Trigger>''','                '+''.join(dt(SELF%'GridY',y,st('Visibility','Collapsed','LineUp')) for y in(1,5,10,17,22)))
        s=rep(s,'''<Setter TargetName="BackgroundMaterial" Property="Color" Value="#F0000000" />''','''<Setter TargetName="BackgroundMaterial" Property="Color" Value="#F0000000" /><Setter TargetName="VHO_RowOutline59" Property="Opacity" Value="0.2"/>''',2)
        return rep(s,'<ControlTemplate.Triggers>','<ControlTemplate.Triggers>'+dt(SEL%('GridX',1),0,SHOW))
    t=part(t,'x:Key="VML_GarageTileTemplate"','</ControlTemplate>',tile)
    t=part(t,'x:Key="VML_GarageTileText"','</DataTemplate>',lambda s:rep(s,'Opacity="0.6"','Opacity="1"'))
    # My Character has two open rows, one for each place it can stand. One row that moves, like its own list does, so there is always exactly one to land on
    a='<FZButton PropertySetter.Property="{x:Null}" Grid.Column="0" Grid.Row="%d" Grid.ColumnSpan="1" Grid.RowSpan="4" TileMenuNavigationManager.GridX="0" TileMenuNavigationManager.GridY="%d" TileMenuNavigationManager.GridWidth="1" TileMenuNavigationManager.GridHeight="4" TileMenuNavigationManager.TileState="{Binding IsInHouse, RelativeSource={RelativeSource AncestorType=Page}, Converter={StaticResource %s}, FallbackValue={Static TileState.%s}}" BindingProxy.A="{Binding NotificationBadgeCharacterTab'
    one=a%(4,17,'A_Converter_BooleanToTileState_Inverse','Enabled'); two=a%(5,22,'A_Converter_BooleanToTileState','Disabled')
    i=t.index(two); assert t.count(two)==1 and t.count(one)==1 and t.index(one)<i; j=t.index('</FZButton>',i)+len('</FZButton>'); assert 'VML_GarageRowOpen' in t[i:j]; t=t[:i].rstrip()+t[j:]
    i=t.index(one); j=t.index('</FZButton>',i); s=t[i:j]; assert 'VML_GarageRowOpen' in s
    s=rep(s,one,'<FZButton PropertySetter.Property="{x:Null}" Grid.Column="0" Grid.ColumnSpan="1" Grid.RowSpan="4" TileMenuNavigationManager.GridX="0" TileMenuNavigationManager.GridWidth="1" TileMenuNavigationManager.GridHeight="4" BindingProxy.A="{Binding NotificationBadgeCharacterTab')
    s=rep(s,'<Setter Property="Template" Value="{StaticResource VML_GarageRowOpen}"/>','<Setter Property="TileMenuNavigationManager.GridY" Value="17"/><Setter Property="Grid.Row" Value="4"/><Setter Property="Template" Value="{StaticResource VML_GarageRowOpen}"/>')
    s=rep(s,'<Style.Triggers>','<Style.Triggers><DataTrigger Binding="{Binding IsInHouse, RelativeSource={RelativeSource AncestorType=Page}, FallbackValue=False}" Value="True"><Setter Property="TileMenuNavigationManager.GridY" Value="22"/><Setter Property="Grid.Row" Value="5"/></DataTrigger>')
    s,n=re.subn(r'\s*<Condition Binding="\{Binding IsInHouse, [^>]*Value="False"/>','',s); assert n==1
    t=t[:i]+s+t[j:]
    # landing: the open main row of each group, not the first row of its list
    n=0; out=[]; pos=0; m=list(re.finditer(r'<(?:local:)?FZButton\b[^>]*?\s*TileMenuNavigationManager\.InitialSelection="True"',t)); assert len(m)==5,len(m)
    for x in m: s=t[x.start():x.end()]; assert 'x:Name="PART_Button_' in s; out.append(t[pos:x.start()]+re.sub(r'\s*TileMenuNavigationManager\.InitialSelection="True"$','',s)); pos=x.end()
    t=''.join(out)+t[pos:]
    parts=t.split('<FZButton PropertySetter.Property="{x:Null}" Grid.Column="0" '); assert len(parts)==6,len(parts)
    assert all('Value="{StaticResource VML_GarageRowOpen}"' in p.split('</FZButton>')[0] for p in parts[1:])
    return rest('<FZButton PropertySetter.Property="{x:Null}" TileMenuNavigationManager.InitialSelection="True" Grid.Column="0" '.join(parts))
def rest(t):
    # A closed main row used to swap the whole group the moment it was picked; the new group lands on its own
    # main row with the key still down, which counts as a new press, so one tap ran on through the rows. Now the row has to stay picked for a quarter second.
    # Same trick as VML_LinkReturn in the HUD: a hidden element's opacity reaches 1, and that is what the trigger watches. Enter still opens at once.
    names=re.findall(r'IsKeyboardFocused, ElementName=VHO_Dest_(\w+)\}',t); assert len(names)==24==len(set(names)),len(names)
    key=lambda *k:'<BeginStoryboard HandoffBehavior="SnapshotAndReplace"><Storyboard><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="Opacity">'+''.join('<DiscreteDoubleKeyFrame KeyTime="0:0:%s" Value="%d"/>'%q for q in k)+'</DoubleAnimationUsingKeyFrames></Storyboard></BeginStoryboard>'
    timers=''.join('        <Grid x:Name="VHO_Rest79_%s" Width="1" Height="1" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False"><Grid.Style><Style TargetType="Grid"><Setter Property="Opacity" Value="0"/><Style.Triggers><DataTrigger Binding="{Binding IsKeyboardFocused, ElementName=VHO_Dest_%s}" Value="True"><DataTrigger.EnterActions>%s</DataTrigger.EnterActions><DataTrigger.ExitActions>%s</DataTrigger.ExitActions></DataTrigger></Style.Triggers></Style></Grid.Style></Grid>\n'%(n,n,key(('0',0),('0.25',1)),key(('0',0))) for n in names)
    for n in names: t=rep(t,'<DataTrigger Binding="{Binding IsKeyboardFocused, ElementName=VHO_Dest_%s}" Value="True"><DataTrigger.EnterActions><CommandAction '%n,'<DataTrigger Binding="{Binding Opacity, ElementName=VHO_Rest79_%s}" Value="1"><DataTrigger.EnterActions><CommandAction '%n)
    a='        <!-- Back goes one step up: from a list row to its open main row;'; return rep(t,a,timers+a)

INK='<StrokeHighlightControl x:Name="VHO_EntryInk59" Style="{StaticResource VHO_MenuContainerStroke60}" '
def ink(s):                                     # this stroke is drawn outside its box, so it is moved in by its own width
    s=rep(s,INK,INK+'Margin="2.05" InnerThickness="2.05" InnerColor="%s" '%WHITE)
    s,n=re.subn(r'(<StrokeHighlightControl (?:x:Name="VHO_EntryEdge74" )?Style="\{StaticResource VHO_MenuContainerStroke60\}")/>',r'\1 Margin="2.05" InnerThickness="2.05"/>',s); assert n==1,n
    return rep(s,'<Border x:Name="VHO_EntryFrame59" IsHitTestVisible="False" CornerRadius="0" BorderBrush="#FF000000" BorderThickness="1"/>','')
def vrow(s):
    s=ink(s); s,n=re.subn(r'<Border x:Name="VHO_MenuEdge60"[^>]*/>','',s); assert n==1
    return rep(s,'<Setter TargetName="VHO_EntryInk59" Property="IsEnabled" Value="True"/>','<Setter TargetName="VHO_EntryInk59" Property="IsEnabled" Value="True"/>'+st('InnerColor',WHITE,'VHO_EntryInk59')+st('Color',PICK,'BackgroundMaterial'))
def tuning(t):
    t=part(t,'x:Key="VHO_Row"','</ControlTemplate>',vrow)
    def tab(s):
        s=rep(ink(s),' InnerColor="%s" '%WHITE,' ')   # the open group keeps its own colour, white is only for the picked row
        s=rep(s,'<FZMaterial x:Name="RowFill" Color="#D00C0E18" Preset="{Roundtangle CornerRadius=5}"/>','<FZMaterial x:Name="RowFill" Color="#D00C0E18" Preset="{Roundtangle CornerRadius=0}"/>')
        s=rep(s,'Visibility="Collapsed" IsEnabled="False" IsHitTestVisible="False"/>','Visibility="Collapsed" IsEnabled="False" IsHitTestVisible="False"/>'+cover().replace(' Visibility="Collapsed"',''))
        s=rep(s,'<Setter TargetName="VHO_EntryInk59" Property="IsEnabled" Value="True"/>','<Setter TargetName="VHO_EntryInk59" Property="IsEnabled" Value="True"/>'+HIDE)
        return rep(s,'<Trigger Property="IsMouseOver" Value="True"></Trigger>','<Trigger Property="IsMouseOver" Value="True">'+HIDE+'</Trigger>')
    t=part(t,'<Style x:Key="VHO_TuneTab"','</ControlTemplate>',tab)
    n=0
    for c in('#FF414958','#FF9788BB','#FFA3A9B3','#FF76EDD5'): n+=t.count(c); t=t.replace(c,WHITE)
    assert n==6,n
    return close(t)
def upgrades(t):
    t=part(t,'x:Key="VHO_Row"','</ControlTemplate>',vrow)
    t=rep(t,'#FF414958',WHITE,2); t=rep(t,'#FF786B96',WHITE)
    t=part(t,'x:Key="VML_GarageRow"','</DataTemplate>',lambda s:rep(s,'Opacity="0.6"','Opacity="1"'))
    return close(t)
def shop(t):
    def card(s):
        s=rep(s,'Color="#FF414958"','Color="%s"'%WHITE,2); s=rep(s,'#FF786B96',WHITE)
        s=rep(s,'<FZMaterial Color="#F0000000" Preset="{Roundtangle CornerRadius=5}"','<FZMaterial Color="#F0000000" Preset="{Roundtangle CornerRadius=0}"')
        s=rep(s,'Color="#FF10131D" Preset="{Roundtangle CornerRadius=5}"','Color="%s" Preset="{Roundtangle CornerRadius=0}"'%PICK)
        s=rep(s,'CornerRadius="5" BorderBrush="#805B5D75" BorderThickness="1.1"','CornerRadius="0" BorderBrush="#805B5D75" BorderThickness="0"')
        s=rep(s,'Margin="1.35" ContentRadius="3.65" Opacity="0.45"','Margin="2.05" InnerThickness="2.05" ContentRadius="0" Opacity="0.45"')
        return rep(s,'<Setter TargetName="VHO_Frame59" Property="BorderThickness" Value="0"/>',st('InnerColor',WHITE,'VHO_Edge')+st('Visibility','Collapsed','VHO_Frame59')+st('Visibility','Visible','VCCC_FocusFill'))
    t=part(t,'x:Key="VCCC_ShopCard"','</DataTemplate>',card)
    return close(rep(t,'#FF414958',WHITE))
def skill(t): # its colours say what is bought, open or closed, so only the open path and the picked perk turn white
    t=rep(t,'<Color x:Key="VHO_LineActive">#FFE7EAF1</Color>','<Color x:Key="VHO_LineActive">%s</Color><!-- %s -->'%(WHITE,MARK))
    return part(t,'<local:FZMaterial x:Name="VHO_PerkFocus"','/>',lambda s:rep(rep(s,'Margin="-2.5"','Margin="-5"'),'#FFAF9BFF',WHITE))

JOBS=[('left4','PauseMenu',pause),('left4','DestinationMenu',garage),('left4','Upgrades',upgrades),('left4','SkillTree',skill),
      ('afterhours','SelectUpgradeArea',shop),('afterhours','SelectUpgradePart',shop),('afterhours','TuningOptions',tuning),('mono','TuningOptions',tuning),('mono','SkillTree',skill)]
def main(res):
    res=Path(res); new=[]
    for o,n,f in JOBS:
        path='mediapc_UI_Scenes_Anthem_A_%s.xaml'%n; p=res/('mod_%s_%s'%(o,path)); src=p if p.exists() else SHIP/('mod__%s__%s'%(o,path))
        raw=src.read_bytes(); crlf=b'\r\n' in raw; t=raw.decode('utf-8').replace('\r\n','\n')
        if MARK in t: print('already done',p.name); continue
        t=f(t); X.parseString(t.encode('utf-8')); new.append((p,t.replace('\n','\r\n') if crlf else t))
    for p,t in new: p.write_bytes(t.encode('utf-8'))
    print('tree79:',len(new),'files')
if __name__=='__main__': main(sys.argv[2])
