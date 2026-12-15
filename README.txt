BUBBL 0.1 — první nativní prototyp pro Windows
================================================

Spuštění
1. Rozbal celý ZIP do stálé složky, např. Dokumenty\Bubbl.
2. Dvakrát klikni na Spustit.cmd. Při prvním spuštění sestaví Bubbl.exe
   ze zdrojového kódu pomocí kompilátoru .NET Framework 4.x v systému.
   Vyžaduje Windows 10/11 s .NET Framework 4.7.2 nebo 4.8 a jeho C#
   kompilátorem. Nevyžaduje Visual Studio, síť ani administrátorská práva.
3. Pokud se sestavení nepovede, zkontroluj sestaveni.log (a pošli jeho obsah).
4. Po úspěchu můžeš příště spouštět přímo Bubbl.exe.

První vyzkoušení
- Klikni na „Vyzkoušet bubliny“. Objeví se mapa z HTML prototypu přímo
  nad plochou či oknem. Není to obrazovka v prohlížeči.
- Pravé tlačítko na bublině > Ukončit ukázku, nebo ikona Bubbl u hodin.
- V přehledu klikni na „Přidat program“ a vyber skutečný soubor EXE.
  „Spustit“ otevře aplikaci. Je-li aktivní, objeví se její strom.
- Import JSON přijímá export Bubbl 0.3 i soubor Ukazka.json z balíčku.
  Nejprve vyber cílový profil. Import po potvrzení nahradí jeho strom.
- Automatický start lze zapnout v přehledu; změna se projeví při dalším
  přihlášení do Windows. Používá pouze klíč Run aktuálního uživatele.
- Zavření přehledu aplikaci ukryje do lišty. Ukončení je v nabídce u hodin.

Ovládání
- Klik na kořen: sbalení / rozbalení (nebo návrat z izolované větve).
- Klik na jinou bublinu: izolace větve, další klik návrat k celému stromu.
- Podržení cca 0,53 s: editace textu.
- Tažení za střed: přesun bubliny i potomků.
- Tažení za okraj: nová dceřiná bublina a dialog pro zadání textu.
- Pravé tlačítko: označení hotovo, úprava, odstranění větve s potvrzením.

Data
%LOCALAPPDATA%\Bubbl\profiles.json (automatické uložení po změně).
Soubor profiles.json.bak uchovává předchozí stav. Zálohuj oba soubory.
Export ukládá poznámky jednoho profilu, včetně jejich pozic a stavů.
Odstranění programu z přehledu odstraní jeho profil a poznámky, nikoli EXE.

Omezení této verze
- Zdrojový kód a balíček byly připraveny na Linuxu. Kompilace a skutečný
  běh WPF na Windows nebyly ověřeny; jde o vývojovou sestavu, ne finální
  instalátor. První sestavení proběhne u tebe.
- Fullscreen se rozpoznává heuristicky podle hranic okna a jeho stylu.
  Bezokrajová okna pokrývající monitor se skrývají také. Exkluzivní režimy,
  anti-cheat, aplikace s vyššími oprávněními a smíšené DPI nebyly testovány.
- Overlay neprovádí injekci do procesů. Prázdné průhledné plochy jsou
  navrženy pro průchod kliknutí; tenké vykreslené spojnice mohou zachytávat
  kliknutí. Ověření průchodu, fokusu a gest vyžaduje Windows.
- Zatím jedna sada poznámek na přesnou cestu k EXE. Pokud launcher spustí
  jiný proces hry, musíš přiřadit EXE skutečné hry.
- Animace, fyzikální kolize bublin, automatické rozmístění a Steam/GitHub
  integrace zatím nejsou součástí tohoto vydání. Pozice se ukládají v
  souřadnicích návrhové plochy, která se přizpůsobí velikosti monitoru.
- Ukázkový režim je ruční, zůstává viditelný i při přepínání programů.
  Skutečné profily se řídí aktivním oknem.

Složení balíčku
Bubbl.cs        — zdrojový kód C# / WPF
Spustit.cmd     — spouštěč, při prvním spuštění sestaví EXE
Sestavit.cmd    — ruční nové sestavení
Ukazka.json     — ukázkový strom ze schváleného HTML prototypu
README.txt      — tento návod
