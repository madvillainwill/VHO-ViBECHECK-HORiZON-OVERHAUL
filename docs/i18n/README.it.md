<h2 align="center">ViBECHECK HORiZON OVERHAUL</h2>

<p align="center"><b>Un nuovo HUD, mappe disegnate a mano e un menu di pausa più pulito per Forza Horizon 6 su PC.</b><br>Scegli i dettagli delle auto e le schermate di caricamento.</p>

<p align="center"><sub>L'app è in 7 lingue (non ancora in italiano). Questa pagina è in 9:<br><a href="../README.md">English</a> · <a href="README.es.md">Español</a> · <a href="README.pt-BR.md">Português</a> · <a href="README.fr.md">Français</a> · <a href="README.de.md">Deutsch</a> · <b>Italiano</b> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh-CN.md">简体中文</a></sub></p>

Scegli **Light** o **Full**. Entrambe includono **Overhauled signage** e **Enhanced cars**.

| Download · VHO 5.4.4 Beta | Dimensioni | Contenuto |
| --- | ---: | --- |
| [**Light**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.4-beta/VHO-5.4.4-Light.zip) | 135 MB | Mappa Gen2 con possibilità di caricare Gen4 da uno ZIP o un RAR. |
| [**Full**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.4-beta/VHO-5.4.4-Full.zip) | 688 MB | Mappa Gen4 e texture incluse. VHO le rileva automaticamente. |
| [**Gen4 · HD-Map.zip**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.4-beta/HD-Map.zip) | 554 MB | Aggiunge a Light la mappa Gen4, la vegetazione e le superfici. Lascia lo ZIP compresso. |

<p align="center">
  <sub>Windows 10/11 &nbsp;·&nbsp; Xbox app / PC Game Pass</sub><br>
  <sub>Firmato digitalmente da vibecheck, LLC. Per verificare: clic destro sull’EXE → Proprietà → Firme digitali.</sub>
</p>

<p align="center"><a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/"><img src="../images/set/hud.jpg" width="100%" alt="HUD di guida, screenshot del gioco"></a><br><sub>Screenshot di gioco, VHO 5.2. Gli altri nomi sono cambiati. <a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/">Esplora l'HUD ↗</a></sub></p>

<a id="quick-start"></a>

1. Chiudi FH6. Se hai installato la vecchia mappa HD separatamente, rimuovila prima con il suo strumento di ripristino.
2. Estrai lo ZIP del programma di installazione una volta. Apri la cartella `VHO 5.4.4 Light` o `VHO 5.4.4 Full`. Tieni tutte le cartelle accanto a `VHO.exe` e lascia compressi gli ZIP interni.
3. Apri `VHO.exe` e scegli un HUD con terreno. Se **Light** non trova Gen4, seleziona `HD-Map.zip` o un RAR compatibile in **HUD → Browse…**. Attiva **HD Maps (Gen4)** per il terreno Gen4 e premi **APPLY**. La percentuale indica l’avanzamento totale. Il conteggio dei file riguarda il passaggio in corso.

VHO controlla i file, salva gli originali quando serve, installa le modifiche e verifica il risultato. Può volerci un minuto.

**Aggiornare?** Scarica il nuovo ZIP e ripeti gli stessi 3 passaggi. Non eliminare la vecchia cartella di VHO. Lì ci sono i tuoi backup.

<sub>In FH6, imposta la scala dell'interfaccia utente al 66% e i due cursori della zona sicura tutti a sinistra.</sub>

**Attenzione:** le mod possono far bannare un account o un PC. A me è successo durante i test, quindi usale a tuo rischio.

**Vuoi annullare una modifica?** Togli la spunta e premi **APPLY**. Per rimuovere tutto, scegli **TOOLS → Remove installed mods**.

---

<details>
<summary><b>Novità di VHO 5.4.4 Beta</b></summary>

- Nella schermata del titolo, i comandi appaiono in alto a sinistra. Le versioni di FH6 e VHO restano in basso a sinistra.
- Sulla scheda dell’HUD il nome segue l’inclinazione dell’auto. Il punteggio drift è più vicino alle notifiche delle abilità. VHO nasconde l’avviso in inglese «Festival Playlist Drift Zone Complete».
- La minimappa vista dall’alto ruota con l’auto. In guida libera prova due stati aggiuntivi degli indicatori di amici e convoglio presi dalla mappa di pausa. Resta da verificare in gioco se le frecce spariscono ancora per un istante.

**In entrambe le edizioni**

- **GAME → Drive Lab** è disponibile in entrambe le edizioni. I test sono disattivati all’inizio. Scegli dettaglio e dissolvenza degli alberi lontani oppure distanza e densità dell’erba. Premi **Keep choices**, poi **APPLY**.
- Per il dettaglio degli alberi serve la versione esatta dell’archivio originale di FH6. Se hai poca memoria video, evita il dettaglio extra e l’erba fitta. Consumi e comparsa improvvisa degli oggetti sono ancora da verificare in gioco.
- La schermata di benvenuto ha righe piatte e un sottile bordo sfumato. Se non scegli foto o video di caricamento, appare la guida rapida con la Soarer.
- La finestra indica se stai usando **Light** o **Full**.
- **Full** rileva `maps/Gen4.zip` e `Custom/Textures.zip` senza selezione manuale. Gen4 è attivo alla prima installazione. Gli aggiornamenti mantengono le scelte precedenti.
  Per i RAR, usa un archivio non cifrato in un solo volume compatibile con `tar` di Windows.
- In **HUD**, **Open folder** apre la cartella e **Rescan** cerca di nuovo i pacchetti. VHO verifica tutti i 340 riquadri della mappa.
- In **GAME** puoi attivare **Gen4 foliage** e **Gen4 surfaces** separatamente. Con l’espansione per Light non devi copiare file a mano.
- Metti il tuo pacchetto audio compatibile 2.0.1 in `audio` come ZIP o cartella estratta. Premi **Rescan** e attiva **Improved audio**. Il pacchetto non è incluso in VHO.
- Il test delle luci sulla scheda dell’auto è disattivato di default.
- **CUSTOM → Enhanced cars** riunisce in una sola casella i fanali posteriori fumé per 26 auto, gli interni scuri per sei e il display LCD bianco della Corvette ZR-1 del 1995.
  La stessa casella aggiunge la finitura lucida degli pneumatici (Wet Look), elimina la sfocatura delle ruote e attiva le fiammate allo scarico (50–200).
  Se nella 5.2 avevi scelto solo alcune modifiche, restano attive finché non cambi la spunta.
  Seleziona una miniatura per ingrandirla. **Custom dashboards** elenca i display inclusi.
- **MEDIA** raccoglie le due immagini di avvio, l’icona di Bulma, fino a tre immagini di caricamento e i tuoi video per il menu e il caricamento.
- **GAME → Overhauled signage** installa o rimuove tutti i 145 file insieme. Le texture dell’ambiente sono sperimentali e FH6 potrebbe mostrare ancora quelle originali.
- **TOOLS** raccoglie le impostazioni, il registro delle attività e i comandi per rimuovere le mod.
- **Attenzione.** Con **Weather fix** attivo, ripristinare il meteo predefinito in modalità Foto può far chiudere FH6.

![Anteprima della mappa Gen4 di Tokyo nelle quattro stagioni](../images/set/gen4-seasons.jpg)

![Il menu di pausa è un elenco a sinistra.](../images/set/pause-menu.jpg)

<sub>VHO 5.2</sub>

[Tutte le modifiche (in inglese) ↗](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v5.4.4-beta)

</details>

<details>
<summary><b>Toglierlo, o qualcosa non va</b></summary>

- **Toglierlo:** TOOLS → Remove installed mods.
- **Windows avvisa sull'EXE:** è firmato da vibecheck, LLC, ma l'avviso può comparire finché la build è nuova.
- **VHO chiede i permessi di amministratore:** Windows non gli lascia scrivere nella cartella del gioco.
- **Mancano strumenti o radar:** attiva tachimetro e radar drift in FH6.
- **Un menu non va:** scheda GAME, scegli **Stock menus**, poi **APPLY**.
- **Niente traffico:** è l'opzione No Traffic nella scheda GAME.

</details>

<details>
<summary><b>Altre pagine (in inglese)</b></summary>

- [HUD Maker](../hud-maker.md)
- [Menu](../menus-and-boot.md)
- [Le tue schermate, icone e video](../custom.md)
- [Registro delle modifiche](../CHANGELOG.md)
- [README](../README.md)

</details>

---


<p align="center"><sub><a href="ROADMAP.it.md">Piani</a> &nbsp;·&nbsp; <a href="mailto:will@vibecheckcarclub.net">Segnala un problema</a> &nbsp;·&nbsp; <a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a><br>Progetto amatoriale non ufficiale. Nessun legame con Playground Games, Xbox Game Studios o Microsoft.</sub></p>
