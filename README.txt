BUBBL 0.2 — plovoucí strom poznámek pro Windows
================================================

AKTUALIZACE Z 0.1
1. Ukonči staré Bubbl přes ikonu u hodin > Ukončit Bubbl.
2. Rozbal nový ZIP celý do nové složky. Můžeš také přepsat zdrojové
   soubory v původní složce, ale v tom případě spusť Sestavit.cmd,
   aby se přepsalo staré EXE.
3. V nové složce spusť Spustit.cmd. První spuštění sestaví Bubbl.exe.
4. Poznámky i profily z 0.1 se zachovávají: obě verze používají stejný
   soubor %LOCALAPPDATA%\Bubbl\profiles.json. Doporučujeme zálohu.
5. Pokud máš zapnutý autostart a používáš novou složku, vypni a znovu
   zapni autostart v novém Bubbl, aby Windows spouštěly nové EXE.

Windows 10/11, .NET Framework 4.7.2 nebo 4.8 a jeho C# kompilátor.
Bez externích knihoven, internetu a administrátorských práv.
Při chybě sestavení pošli sestaveni.log.

NOVINKY
- U skutečného profilu se při aktivaci okna zobrazí jen drobná kulatá
  ikona jeho EXE, pokud ji lze načíst. Jinak neutrální tečka. Bubbl ji
  umisťuje vlevo od systémových tlačítek v titulku okna. U vlastních
  titulků (např. některé prohlížeče) použije odhad. Je to nezávislý
  overlay, ne skutečné tlačítko vložené do cizí aplikace.
- Kliknutí na ikonu rozbalí nebo sbalí poznámky; kořen stromu může
  sbalit strom také. Ikona sleduje polohu aktivního okna.
- Tažení využívá celou pracovní plochu monitoru. Rozsah není omezen
  původním obdélníkem 1000 x 660. Tyto souřadnice zůstávají pouze jako
  kompatibilní jednotky pro uložené pozice.
- Přesun se omezuje pouze podle právě uchopené bubliny, ne podle
  potomků. Ostatní bubliny mohou při přesunu větve dočasně skončit
  mimo monitor. Pravé tlačítko na ikoně/kořeni > Vrátit celý strom na
  obrazovku přemístí strom zpět a dle potřeby zmenší rozestupy.
- Při vytvoření potomka píšeš přímo do nové bubliny. Enter uloží,
  Escape zruší, kliknutí mimo editor uloží neprázdný text. Prázdná
  bublina se zahodí. Hotové texty se dále needitují.
- Pravé tlačítko > Odstranit: koncová bublina se smaže přímo, u větve
  s potomky se ještě vyžádá potvrzení.

OVLÁDÁNÍ
- Ikona u titulku: rozbalit / sbalit strom.
- Kořen: sbalit / rozbalit, případně návrat z izolované větve.
- Ostatní bubliny: izolace větve, opakovaný klik návrat k celému stromu.
- Tažení středu: přesun bubliny a potomků.
- Tažení okraje: nový potomek, text přímo uvnitř.
- Pravé tlačítko: dokončení, odstranění nebo návrat stromu na obrazovku.
- Ukázka v přehledu stále začíná rozbalená a nemá ikonu u titulku.
  Ukončení ukázky přes pravé tlačítko na bublině nebo tray menu.

PROFILY A DATA
Přidat program > vyber skutečný EXE. Spustit otevře program; při aktivaci
jeho okna se objeví ikona. Při přepnutí nebo fullscreenu se overlay skrývá.
Import JSON nahradí vybraný strom po potvrzení. Export uloží jeden strom.
Data: %LOCALAPPDATA%\Bubbl\profiles.json; záloha profiles.json.bak.
Odstranění profilu nemění samotný program. Přehled se zavřením schová do
lišty; ukončení Bubbl je v nabídce u hodin.

OMEZENÍ
- Balíček obsahuje zdrojový kód a lokální sestavení, nikoli hotové EXE.
  WPF nelze v tomto linuxovém prostředí zkompilovat ani spustit.
- Umístění ikony, předávání fokusu při psaní, průchod kliků a chování při
  různých DPI a vlastních titulcích vyžadují praktické ověření na Windows.
- Overlay je pro pracovní plochu monitoru aktivního okna, ne pro celý
  virtuální desktop přes všechny monitory. Fullscreen detekce je odhad.
- Žádná injekce do her. Průchod kliků mezi bublinami je záměr; vykreslené
  spojnice mohou stále kliky zachytit. Aplikace se zvýšenými právy mohou
  omezit detekci procesu/fokus. Fyzika a animace dosud nejsou součástí.
- Po uložení se dlouhé texty mohou zkrátit ve zobrazení; data obsahují
  celý zadaný text (nejvýše 180 znaků). Velikost bublin je zatím pevná.
