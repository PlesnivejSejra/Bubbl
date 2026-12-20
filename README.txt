BUBBL 0.8.1 — plovoucí strom poznámek pro Windows
================================================

AKTUALIZACE
1. Ukonči staré Bubbl přes ikonu u hodin > Ukončit Bubbl.
2. Rozbal nový ZIP celý do nové složky. Při přepsání původní složky
   spusť Sestavit.cmd, aby se přepsalo staré EXE.
3. V nové složce spusť Spustit.cmd. První spuštění sestaví Bubbl.exe.
4. Poznámky i profily z 0.2/0.3 se načtou ze stejného souboru:
   %LOCALAPPDATA%\Bubbl\profiles.json. Při prvním uložení se vytvoří
   také záloha profiles.json.pre-v03. Starší verzi nepoužívej nad novým
   formátem pozic; pro návrat obnov tuto zálohu.
5. Autostart při změně složky vypni a znovu zapni v nové verzi.

NOVINKY 0.8.1
- Po spuštění minimalizovat do lišty: volba vedle autostartu.
- Platí od dalšího spuštění; přehled otevřeš dvojklikem na ikonu u hodin.
- Nastavení je nezávislé na autostartu a nemění poznámky.

NOVINKY 0.8
- Čeština a angličtina; výchozí volba podle jazyka Windows.
- Jazyk / Language v přehledu: Automaticky, Čeština, English.
- Změna se projeví po ukončení a opětovném spuštění Bubbl.
- Nastavení jazyka je v %LOCALAPPDATA%\Bubbl\language.txt.
- Texty poznámek ani jejich uložený formát se nemění.

OPRAVA 0.7.1
- Opraveny dve kolize nazvu lokalnich promennych (CS0136).
- Funkce a format dat jsou beze zmeny.

NOVINKY 0.7
- Strom se rozbaluje a sbaluje animací (220 ms); potomci při tažení
  větve jemně následují rodiče. U stromů nad 150 bublin je pružnost
  při tažení vypnuta kvůli výkonu. Jemná lokální korekce překryvu
  a přichytávání k okrajům po puštění nemění okolní nepřesouvané větve.
- Pravé tlačítko: běžná, důležitá (červená), rozpracovaná (zlatá),
  hotová (zelená). Prostřední tlačítko přepíná hotovo/otevřeno.
  Zelená část obvodu ukazuje podíl hotových potomků v celé větvi.
- Titulková ikona: počet otevřených poznámek, červený okraj při důležité
  poznámce, zelený při dokončení všech. Hover ukáže až 6 poznámek.
  Klik rozbalí strom; dvojklik vytvoří poznámku přímo v bublině.
  Tažením změníš pozici ikony pro profil; pravým klikem ji lze vrátit
  nebo otevřít nastavení profilu.
- Ctrl+Alt+B vytvoří poznámku pro aktivní aplikaci (profil se případně
  vytvoří automaticky). Funguje pouze pro rozpoznaná okna mimo fullscreen;
  při kolizi zkratky s jinou aplikací se v přehledu zobrazí upozornění.
- Shift+tažení bubliny na jinou bublinu: přesune ji včetně potomků pod
  nového rodiče. Přetažení na vlastní potomky je zakázáno. Při puštění
  mimo platný cíl se větev vrátí do původního umístění.
- Přehled: hledání napříč aplikacemi a poznámkami, filtr Vše/Otevřené/Hotové,
  odškrtávání poznámek bez spuštění aplikace, řádek pro rychlé přidání
  (Enter, vybraná poznámka je rodičem), jemný indikátor dokončení.
  Seznam aplikací se řadí podle posledního použití. Pravý sloupec lze skrýt.
- Před prvním uložením se vytvoří profiles.json.pre-v07. Nová pole JSON
  jsou volitelná a existující profily, texty, polohy a velikosti se zachovají.
- Bez odkládání, undo, obrázků, odkazů, režimu soustředění a dalších kontextů.
- Statická kontrola zdrojů a balíčku; běh WPF a kompilace vyžadují Windows.

NOVINKY 0.6
- Čisté bezrámečkové hlavní okno s vlastní titulní lištou a zaoblenými
  rohy, ovládáním minimalizace, maximalizace a skrytí do lišty.
- Seznamy bez vnějších rámečků, zaoblené karty, tlačítka, posuvníky,
  rozbalovací strom, zaškrtávátko a pole v nastavení profilu.
- Okno lze přetahovat za volnou část titulku, dvojklikem maximalizovat
  a měnit jeho velikost tažením za okraje nebo rohy.
- Systémové dialogy (výběr souboru, potvrzení) zůstávají nativní.
- Motiv Theme.xaml je při sestavení zabudován do EXE. Overlay, JSON,
  počítání poznámek a spouštění programů zůstávají beze změny.
- WPF vzhled a chování okna nebyly v Linuxu prakticky otestovány.

NOVINKY 0.5
- Vlastní ikona Bubbl (Bubbl.ico, také PNG) je součástí EXE, hlavního
  okna, hlavního panelu a ikony v systémové liště.
- Moje aplikace: ikona programu, počet všech poznámek, otevřených
  a dokončených. Kořenová bublina se do počtu nezahrnuje.
- Jedním klikem vybereš profil a zobrazíš jeho poznámky ve středním
  panelu. Hierarchie je rozbalená, větve lze sbalit. Hotové poznámky
  jsou zelené a přeškrtnuté. Náhled je pouze pro čtení.
- Dvojklik nebo Spustit otevře program; seznam otevřených aplikací
  zůstává vpravo. Formát dat a overlay jsou beze změny.

NOVINKY 0.4
- Hlavní okno má dva seznamy: Moje aplikace a Právě otevřené aplikace.
- Bubbl načítá viditelná okna Windows (včetně minimalizovaných),
  jejich názvy a skutečné cesty k EXE přímo z běžících procesů.
  Více oken stejného EXE se zobrazí jako jedna aplikace.
- Dvojklik na aplikaci v pravém seznamu nebo Přidat vybranou vytvoří
  profil s hlavní bublinou, bez dialogu pro vyhledávání souboru.
  Již přidaná aplikace se označí a dvojklik vybere existující profil.
- Seznam ukazuje ikonu EXE, název aplikace, název okna a v tooltipu
  cestu k EXE a názvy oken. Obnovuje se při otevření/aktivaci přehledu
  a každé 3 sekundy, dokud je přehled aktivní. Lze obnovit i ručně.
- Ruční výběr EXE zůstává pro dosud nespouštěné programy.
- Okna bez dostupné cesty k EXE nebo okna sdílených hostitelů UWP
  se nepřidávají automaticky; počet takových oken se zobrazí pod seznamem.
  Spuštění některých her i nadále vyžaduje launcher nebo argumenty,
  které lze doplnit v nastavení profilu. Bubbl je sám neodhadne.
- Formát poznámek z 0.3 se nemění. Ovládání overlaye zůstává stejné.

NOVINKY 0.3
- Ctrl + kolečko nad poznámkovou bublinou: změní jen její velikost,
  včetně kořene. Nahoru zvětšení, dolů zmenšení. Změna se ihned uloží.
  Text se přizpůsobí velikosti. Výchozí průměry jsou 80 / 64 / 52 DIP.
  Povolený průměr je 32 až 360 DIP (max. podle dostupných monitorů).
  Ikona u titulku zůstává malá a její velikost se nemění.
- Odstraněn Viewbox a pevná velikost okna. Overlay používá skutečné
  rozměry virtuální plochy všech monitorů a její aktuální DPI převod.
  Poznámky lze přesouvat mezi monitory, mimo hlavní panel a mezery
  mezi monitory. Uchopenou bublinu neblokují její potomci.
- Při puštění větve se potomci mimo pracovní plochu vrátí do nejbližší
  dostupné oblasti. V krajním případě se mohou překrýt.
- Při změně rozlišení nebo konfigurace monitorů se obnoví overlay,
  souřadnice se přepočítají poměrně k nové velikosti a případné bubliny
  mimo viditelnou plochu se přesunou zpět. Změny během editace či tažení
  se aplikují po dokončení gesta. Skryté profily se upraví při otevření.
- JSON ukládá radius pro každou poznámku a layoutWidth/layoutHeight
  pro profil. Staré pozice jsou při prvním zobrazení převedeny z původní
  souřadnicové soustavy. Import/export podporuje nový i starší formát.

OVLÁDÁNÍ
- Ikona u titulku: rozbalit / sbalit strom. Její ikona pochází z EXE.
- Kořen: sbalit / rozbalit, případně návrat z izolované větve.
- Ostatní bubliny: izolace větve, opakovaný klik návrat k celému stromu.
- Tažení středu: přesun bubliny a potomků.
- Tažení okraje: nový potomek; text se píše přímo uvnitř.
- Enter uloží, Escape zruší. Hotový text se dále needituje.
- Ctrl + kolečko: velikost jednotlivé bubliny.
- Pravé tlačítko: dokončení, odstranění nebo návrat stromu na obrazovku.
- Ukázka v přehledu začíná rozbalená a nemá ikonu u titulku.
  Ukončení přes pravé tlačítko na bublině nebo tray menu.

PROFILY A DATA
Dvojklik v seznamu otevřených aplikací přidá profil. Vybrat EXE ručně
slouží pro ostatní programy. Spustit otevře program; při aktivaci
jeho okna se objeví ikona. Při přepnutí nebo fullscreenu se overlay skrývá.
Import JSON nahradí vybraný strom po potvrzení. Export uloží jeden strom.
Data: %LOCALAPPDATA%\Bubbl\profiles.json; záloha profiles.json.bak.
Odstranění profilu nemění samotný program. Přehled se zavřením schová do
lišty; ukončení Bubbl je v nabídce u hodin.

OMEZENÍ A DIAGNOSTIKA
- Windows 10/11, .NET Framework 4.7.2 nebo 4.8 a jeho C# kompilátor.
  Bez externích knihoven, internetu a administrátorských práv.
  Balíček obsahuje zdroj a lokální sestavení, nikoli hotové EXE.
  WPF nebylo v linuxovém prostředí zkompilováno ani spuštěno.
- Při chybě sestavení pošli sestaveni.log. Pokud pohyb stále omezuje
  neviditelná hranice, pošli %LOCALAPPDATA%\Bubbl\overlay-layout.log.
- Ctrl+kolečko nad neaktivním overlayem může záviset na nastavení
  Windows pro posouvání neaktivních oken při najetí myší.
- Smíšené DPI monitorů vyžaduje praktický test; proces je system-DPI-aware,
  není zatím per-monitor-DPI-aware. Fullscreen detekce je odhad.
- Žádná injekce do her. Průchod kliků mezi bublinami je záměr; vykreslené
  spojnice mohou stále kliky zachytit. Animace a jednoduchá lokální korekce překryvu jsou experimentální.
