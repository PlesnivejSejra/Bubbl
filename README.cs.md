# Bubbl

[English](README.md) · **Čeština**

<p align="center"><img src="Bubbl.png" width="96" alt="Ikona Bubbl"></p>

**Kontextové poznámky pro Windows. Otevři program, udělej úkol, bublina zmizí.**

Bubbl je minimalistický správce poznámek navázaných na aplikace a hry. Místo klasických lístků používá interaktivní strom kruhových bublin nad aktivním oknem. Funguje lokálně, bez účtu a bez cloudu.

## Stav projektu

**0.8.1** přidává možnost spuštění do lišty. Automatické sestavení na Windows, kontroly lokalizace a ukládání volby prošly. Interaktivní chování při spuštění zbývá ověřit. Poslední verze výslovně potvrzená autorem jako funkční je **0.8**, která přidává české a anglické rozhraní. Funkčnost ve Windows potvrdil autor; automatické sestavení a kontroly lokalizace prošly. Historie Git je rekonstrukcí dochovaných snímků, ne původními commity. Podrobnosti viz [CHANGELOG](CHANGELOG.md) a [historie importu](docs/HISTORIE.md).

## Funkce

- Poznámky přiřazené k EXE, automatické rozpoznání otevřených aplikací a jejich ikon.
- Malá ikona u titulku aktivního okna, rozbalení a izolace větví.
- Nový potomek tažením za okraj, psaní přímo do bubliny.
- Přesun větví, individuální velikost, lokální JSON, více monitorů.
- Barevné stavy, animace, ukazatel dokončení, globální zkratka.
- Bezrámečkový tmavý přehled, vyhledávání a správa poznámek bez spuštění programu.

## Stažení a spuštění

Hotové balíčky pro Windows najdeš v sekci [Releases](https://github.com/PlesnivejSejra/Bubbl/releases). Pokud je u vydání dostupný ZIP s aplikací, rozbal celý archiv a spusť `Bubbl.exe`. Soubor `Ukazka.json` ponech vedle EXE pro funkci Vyzkoušet bubliny.

**Jazyk:** Verze 0.8 podporuje češtinu a angličtinu. Automaticky použije češtinu na českých Windows, jinak angličtinu. V přehledu lze jazyk změnit tlačítkem **Jazyk / Language**. Poté Bubbl ukonči přes ikonu u hodin a znovu spusť. Existující poznámky a názvy aplikací se nepřekládají. Verze 0.7.1 je pouze česky.

**Spuštění (0.8.1):** Zaškrtni **Po spuštění minimalizovat do lišty**, aby se při dalším spuštění Bubbl přehled nezobrazil, a to i při přihlášení do Windows, pokud je zapnutý autostart. Obě volby jsou nezávislé. Přehled otevřeš dvojklikem na ikonu u hodin. Poznámky i globální zkratka zůstanou aktivní.

## Sestavení ze zdrojového kódu

Windows 10/11, .NET Framework 4.7.2 nebo 4.8 a dostupný kompilátor C#. Bez externích knihoven.

1. Ukonči staré Bubbl přes ikonu u hodin.
2. V kořeni repozitáře spusť `Sestavit.cmd` a poté `Spustit.cmd`. První spuštění může sestavit EXE samo, pokud ještě neexistuje.
3. V hlavním okně přidej profil dvojklikem na otevřenou aplikaci, případně vyber EXE ručně.
4. Aktivuj příslušné okno a klikni na malou titulkovou bublinu.

Při chybě sestavení zkontroluj `sestaveni.log`. Při změně instalační složky vypni a znovu zapni autostart. Podrobný původní návod je v [README.txt](README.txt).

## Ovládání

| Gesto | Akce |
|---|---|
| Klik na ikonu / kořen | Rozbalit nebo sbalit strom |
| Klik na poznámku | Izolovat větev / návrat |
| Tažení středu | Přesun větve |
| Tažení okraje | Nový potomek |
| Enter / Escape | Uložit / zrušit novou poznámku |
| Ctrl + kolečko | Změnit velikost bubliny |
| Shift + tažení na jinou bublinu | Změnit rodiče |
| Prostřední tlačítko | Hotovo / otevřeno |
| Pravé tlačítko | Kontextové akce |
| Ctrl + Alt + B | Nová poznámka pro aktivní aplikaci |
| Dvojklik na titulkovou ikonu | Rychlá nová poznámka |

## Data a soukromí

Data: `%LOCALAPPDATA%\Bubbl\profiles.json`. Před aktualizací doporučujeme zálohu této složky. Verze 0.7 vytváří `profiles.json.pre-v07`. Starší verzi nepoužívej nad novým formátem bez obnovy odpovídající zálohy. Osobní poznámky a logy nepatří do GitHubu. Volba jazyka a spuštění do lišty jsou uloženy odděleně v `%LOCALAPPDATA%\Bubbl\language.txt` a `%LOCALAPPDATA%\Bubbl\start-minimized.txt`.

## Struktura

- `Bubbl.cs`: WPF overlay, správce aplikací, Win32 integrace, ukládání a hlavní okno.
- `Theme.xaml`: grafický motiv.
- `Localization.cs`, `lang/cs.json`, `lang/en.json`: lokalizace a zabudované překladové slovníky.
- `Bubbl.ico`, `Bubbl.png`: ikona aplikace.
- `Sestavit.cmd`, `Spustit.cmd`: sestavení a spuštění.
- `Ukazka.json`: ukázkový strom.
- `prototypes/Bubbl.html`: poslední HTML prototyp; starší verze jsou v tazích `prototype-v*`.
- `docs/`: historie a ruční testovací scénáře.
- `AGENTS.md`: pravidla dalšího vývoje.

## Filozofie

Rychlý klik a zápis. Žádné trvalé ovládací prvky na bublinách, povinný cloud, obrázkové či odkazové bubliny, odkládání nebo komplikovaný úkolovník. Nové funkce nesmí zpomalovat běžné používání.

## Známá omezení

Fullscreen se rozpoznává odhadem. Smíšené DPI, kompatibilita s různými titulky oken a průchod kliků kolem spojnic vyžadují praktické ověření. WPF nebylo ve vývojovém linuxovém prostředí spuštěno. Automatický build nenahrazuje test interakce s okny Windows.

## Licence

Bubbl je dostupný pod licencí [MIT](LICENSE).
