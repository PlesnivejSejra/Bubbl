# Bubbl

**Kontextové poznámky pro Windows. Otevři program, udělej úkol, bublina zmizí.**

Bubbl je minimalistický správce poznámek navázaných na konkrétní aplikace a hry. Místo klasických lístků používá interaktivní strom kruhových bublin nad aktivním oknem. Funguje lokálně, bez účtu a bez cloudu.

## Stav projektu

Poslední připravená verze: **0.7.1** (oprava dvou chyb kompilace CS0136). Verze 0.6 byla uživatelem potvrzena jako funkční; verze 0.7.1 ještě nemá potvrzený běh ve Windows. Zdrojová historie je připravována k importu; samotná dokumentace neznamená, že je zde již kompletní zdrojový kód.

## Funkce

- Poznámky přiřazené k EXE, automatické rozpoznání otevřených aplikací a jejich ikon.
- Malá ikona u titulku aktivního okna, rozbalení a izolace větví.
- Nový potomek tažením za okraj, psaní přímo do bubliny.
- Přesun větví, individuální velikost, lokální JSON, více monitorů.
- Barevné stavy, animace, ukazatel dokončení, globální zkratka.
- Bezrámečkový tmavý přehled, vyhledávání a správa poznámek bez spuštění programu.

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

## Sestavení

Windows 10/11, .NET Framework 4.7.2 nebo 4.8 a dostupný kompilátor C#. Po importu zdrojů spusť v kořeni repozitáře `Sestavit.cmd` a následně `Spustit.cmd`. Při chybě zkontroluj `sestaveni.log`. Bez externích knihoven.

Data: `%LOCALAPPDATA%\Bubbl\profiles.json`. Při aktualizaci nejdřív ukonči starou verzi. Osobní poznámky nepatří do GitHubu.

## Filozofie

Rychlý klik a zápis. Žádné trvalé ovládací prvky na bublinách, povinný cloud, obrázkové či odkazové bubliny, odkládání nebo komplikovaný úkolovník. Nové funkce nesmí zpomalovat běžné používání.

## Známá omezení

Fullscreen se rozpoznává odhadem. Smíšené DPI a kompatibilita s různými titulky oken vyžadují praktické ověření. WPF nebylo ve vývojovém linuxovém prostředí spuštěno. Licence zatím nebyla vlastníkem zvolena.
