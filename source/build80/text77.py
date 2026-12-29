"""Build 77, package "text77": plain words and the right tab name. Usage: python item_text77.py <src folder> <res folder>"""
import sys
from pathlib import Path
E=[('Words2("1080p gameplay reference · earlier layout", 11,','Words2("In-game picture from an earlier version", 11,'),
('"Wet Look tire shine, wheel blur removal and 50–200 backfire."','"Glossy tires, sharp wheels at speed and bigger backfires."'),
('"Brillo de neumáticos Wet Look, ruedas sin desenfoque y petardeo de 50 a 200."','"Neumáticos brillantes, ruedas nítidas a alta velocidad y llamas de escape más grandes."'),
('"Brilho Wet Look nos pneus, rodas sem desfoque e estouros de 50 a 200."','"Pneus brilhantes, rodas nítidas em alta velocidade e chamas de escape maiores."'),
('"Pneus brillants Wet Look, roues sans flou et retours de flamme de 50 à 200."','"Pneus brillants, roues nettes à grande vitesse et retours de flamme plus grands."'),
('"Wet-Look-Reifenglanz, scharfe Räder und Fehlzündungen von 50 bis 200."','"Glänzende Reifen, scharfe Räder bei hohem Tempo und größere Fehlzündungsflammen."'),
('"タイヤに光沢を追加し、ホイールのブラーを除去。バックファイアは50～200。"','"タイヤに光沢を追加し、高速でもホイールをくっきり表示。バックファイアの炎も大きくなります。"'),
('"湿亮轮胎、移除车轮模糊、排气回火间隔 50–200。"','"亮泽轮胎、高速时车轮依然清晰、回火火焰更大。"'),
('Puedes quitarlo en JUEGO.','Puedes quitarlo en QOL.'),('Desative em JOGO.','Desative em QOL.'),('Désactivez-le dans JEU.','Désactivez-le dans QOL.'),('Abschalten unter SPIEL.','Abschalten unter QOL.'),('「ゲーム」でオフにできます。','「QOL」でオフにできます。'),('可在“游戏”中关闭。','可在“QOL”中关闭。'),
('Elige el diseño de los menús en Juego.','Elige el diseño de los menús en QOL.'),('Escolha o layout dos menus em Jogo.','Escolha o layout dos menus em QOL.'),('Choisissez la disposition des menus dans Jeu.','Choisissez la disposition des menus dans QOL.'),('Wähle das Menülayout unter Spiel.','Wähle das Menülayout unter QOL.'),('メニューの配置は「ゲーム」で別に選べます。','メニューの配置は「QOL」で別に選べます。'),('可在“游戏”中单独选择菜单布局。','可在“QOL”中单独选择菜单布局。')]
OLD='Put a compatible 2.0.1 ZIP or folder in audio, then select Rescan.'; NEW='Browse to the 2.0.1 pack ZIP, or put its folder in audio and select Rescan.'
H=[('Guarda el ZIP 2.0.1 o el paquete extraído en audio y pulsa Volver a buscar.','Pulsa Examinar y elige el ZIP 2.0.1, o guarda la carpeta en audio y pulsa Volver a buscar.'),
('Coloque o ZIP 2.0.1 ou o pacote extraído em audio e clique em Buscar de novo.','Clique em Procurar e escolha o ZIP 2.0.1, ou coloque a pasta em audio e clique em Buscar de novo.'),
('Placez le ZIP 2.0.1 ou le pack extrait dans audio et cliquez sur Rechercher.','Cliquez sur Parcourir et choisissez le ZIP 2.0.1, ou placez le dossier dans audio et cliquez sur Rechercher.'),
('ZIP oder entpacktes Paket 2.0.1 in audio ablegen und Neu suchen wählen.','Mit Durchsuchen das ZIP 2.0.1 wählen oder den Ordner in audio ablegen und Neu suchen wählen.'),
('2.0.1 の ZIP または展開したパックを audio フォルダーに入れ、再スキャンしてください。','「参照」で 2.0.1 の ZIP を選ぶか、展開したフォルダーを audio に入れて再スキャンしてください。'),
('将 2.0.1 ZIP 或已解压的包放入 audio 文件夹并重新扫描。','点击“浏览”选择 2.0.1 ZIP，或将文件夹放入 audio 并重新扫描。')]
for ed in('Light','Full'):
    p=Path(sys.argv[1])/(ed+'.6.0.cs'); s=p.read_bytes().decode('utf-8'); n=0
    for a,b in E:
        if b in s and a not in s: continue
        assert s.count(a)==1,(ed,s.count(a),a); s=s.replace(a,b); n+=1
    if OLD in s: print('hint used in',s.count(OLD),'places'); s=s.replace(OLD,NEW)
    for a,b in H:
        if a in s: assert s.count(a)==1; s=s.replace(a,b); n+=1
    p.write_bytes(s.encode('utf-8')); print('text fixes:',ed,n)
