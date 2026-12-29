"""1992 Supra 2.0GT: white dials and a clock on the radio, under Reworked dashboards.   item_dash80.py <src> <res>"""
import sys
from pathlib import Path
OLD='Corvette ZR-1 (1995): white LCD.'; NEW='Corvette ZR-1 (1995): white LCD. Supra 2.0GT (1992): white dials, clock on the radio.'
W=['Corvette ZR-1 (1995): LCD blanco. Supra 2.0GT (1992): esferas blancas, reloj en la radio.','Corvette ZR-1 (1995): LCD branco. Supra 2.0GT (1992): mostradores brancos, relógio no rádio.','Corvette ZR-1 (1995) : LCD blanc. Supra 2.0GT (1992) : cadrans blancs, horloge sur la radio.','Corvette ZR-1 (1995): weißes LCD. Supra 2.0GT (1992): weiße Instrumente, Uhr im Radio.','コルベット ZR-1（1995）：白LCD。スープラ 2.0GT（1992）：白メーター、ラジオに時計。','科尔维特 ZR-1（1995）：白色LCD。Supra 2.0GT（1992）：白色仪表，收音机显示时钟。']
def main(src,res):
    for e in('Light','Full'):
        p=Path(src)/(e+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in raw[:4000] else '\n'; s=raw.replace('\r\n','\n')
        def rep(a,b):
            nonlocal s; assert s.count(a)==1,(s.count(a),a[:80]); s=s.replace(a,b)
        if 'dash80' in s.split('private static bool InGroup(Vehicle v, string group)')[1][:900]: continue
        a='		if (DashboardIds.Contains(v.Id)) return group == "dashboards" || group == "both";\n'
        rep(a,'		if (v.Id.StartsWith("dash80", StringComparison.Ordinal)) return group == "dashboards" || group == "both";\n'+a)
        rep('"%s"'%OLD,'"%s"'%NEW); k=s.index('			{ "Badge style", new string[6]'); s=s[:k]+'			{ "%s", new string[6] { %s } },\n'%(NEW,', '.join('"%s"'%x for x in W))+s[k:]
        p.write_bytes(s.replace('\n',nl).encode('utf-8'))
    print('dash80: ok')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
