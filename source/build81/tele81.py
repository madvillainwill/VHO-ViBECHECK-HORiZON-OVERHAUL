"""Purple telemetry with a teal echo on a gear change.   item_tele81.py <src> <res>"""
import re,sys
from pathlib import Path
import xml.dom.minidom as X
F='mod_telemetry_mediapc_UI_Scenes_Anthem_A_Telemetry.xaml'; MARK='<!-- VHO_Tele81 -->'; PURPLE,TEAL='#FFA970FF','#FF26E0C4'; LONG=1.26
GEAR=['R','N']+[str(i) for i in range(1,11)]
def cond(busy): return '<MultiDataTrigger><MultiDataTrigger.Conditions><Condition Binding="{Binding Opacity, ElementName=VHO_TeleShift}" Value="1"/><Condition Binding="{Binding Opacity, %s}" Value="0"/></MultiDataTrigger.Conditions><MultiDataTrigger.EnterActions>'%busy
END='</MultiDataTrigger.EnterActions></MultiDataTrigger>'
def keys(*k): return '<BeginStoryboard><Storyboard><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="Opacity" FillBehavior="Stop" Duration="0:0:%s">%s</DoubleAnimationUsingKeyFrames></Storyboard></BeginStoryboard>'%(k[-1][0],''.join('<DiscreteDoubleKeyFrame KeyTime="0:0:%s" Value="%s"/>'%q for q in k))
SHIFT='<Decorator x:Name="VHO_TeleShift" Width="0" Height="0"><Decorator.Style><Style TargetType="{x:Type Decorator}"><Setter Property="Opacity" Value="0"/><Style.Triggers>'+''.join('<DataTrigger Binding="{Binding Gear}" Value="%s"><DataTrigger.EnterActions>%s</DataTrigger.EnterActions></DataTrigger>'%(g,keys(('0',1),('0.1',0))) for g in GEAR)+'</Style.Triggers></Style></Decorator.Style></Decorator>'
BUSY='<Decorator x:Name="VHO_TeleBusy" Width="0" Height="0"><Decorator.Style><Style TargetType="{x:Type Decorator}"><Setter Property="Opacity" Value="0"/><Style.Triggers>'+cond('RelativeSource={RelativeSource Self}')+keys(('0',0),('0.04',1),(str(LONG),0))+END+'</Style.Triggers></Style></Decorator.Style></Decorator>'
def patch(t):
    pat=re.compile(r'<local:FZTextBlock Text="(VIBECHECK|TUNING)"((?:(?!</local:FZTextBlock>).)*?)<Style\.Triggers>((?:(?!</local:FZTextBlock>).)*?\{Binding Gear\}(?:(?!</local:FZTextBlock>).)*?)</Style\.Triggers></Style></local:FZTextBlock\.Style></local:FZTextBlock>',re.S); seen=[]
    def f(m):
        word,head,b=m[1],m[2],m[3]; T=re.findall(r'<DataTrigger Binding="\{Binding Gear\}" Value="(\w+)"><DataTrigger\.EnterActions>(.*?)</DataTrigger\.EnterActions></DataTrigger>',b,re.S)
        assert [g for g,_ in T]==GEAR and len({x for _,x in T})==1; act=T[0][1]; tail='</Style.Triggers></Style></local:FZTextBlock.Style></local:FZTextBlock>'; n=len(re.findall(r' Color="#\w+"',head)); assert n==1
        paint=lambda h,c:re.sub(r' Color="#\w+"',' Color="%s"'%c,h); go=cond('ElementName=VHO_TeleBusy')
        rest=re.search(r'<Setter Property="Opacity" Value="([\d.]+)"/>',head)[1]; seen.append((word,rest))
        if rest=='0': return '<local:FZTextBlock Text="%s"%s<Style.Triggers>%s'%(word,paint(head,TEAL),go+act+END+tail)
        # the word itself: stays purple; a teal copy lies over it while the echo runs
        still='<local:FZTextBlock Text="%s"%s</Style></local:FZTextBlock.Style></local:FZTextBlock>'%(word,paint(head,PURPLE).replace('Value="0.3"/>','Value="0.42"/>').replace('Value="0.7"/>','Value="0.85"/>'))
        over=paint(head,TEAL).replace('<Setter Property="Opacity" Value="%s"/>'%rest,'<Setter Property="Opacity" Value="0"/>').replace(' Effect="{StaticResource VML_Effect_TeleGlow}"','')
        return still+'<local:FZTextBlock Text="%s"%s<Style.Triggers>%s<BeginStoryboard><Storyboard><DoubleAnimation Storyboard.TargetProperty="Opacity" From="1" To="0" Duration="0:0:1.2" FillBehavior="Stop"/></Storyboard></BeginStoryboard>%s'%(word,over,go,END+tail)
    t=pat.sub(f,t); assert seen==[('VIBECHECK','0')]*3+[('VIBECHECK','0.3')]+[('TUNING','0')]*3+[('TUNING','0.7')],seen
    a='<!-- VML fix_batch16 v1: Moire -->'; assert t.count(a)==1; return t.replace(a,a+MARK+SHIFT+BUSY)
def main(res):
    p=Path(res)/F; raw=p.read_bytes(); bom=raw[:3]==b'\xef\xbb\xbf'; t=raw.decode('utf-8-sig')
    if MARK not in t: t=patch(t); X.parseString(t.encode('utf-8')); p.write_bytes((b'\xef\xbb\xbf' if bom else b'')+t.encode('utf-8'))
    print('tele81: ok')
if __name__=='__main__': main(sys.argv[2])
