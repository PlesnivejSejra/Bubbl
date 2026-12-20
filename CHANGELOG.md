# Historie vývoje

Historie je zpětně rekonstruována z archivů připravených během vývoje v chatu. Nejde o původní Git commity ani o potvrzení, že každá verze byla úspěšně sestavena.

| Verze | Změny |
|---|---|
| 0.8.1 | Volitelné spuštění přímo do oznamovací oblasti bez zobrazení přehledu; samostatná volba vedle autostartu, v češtině i angličtině. |
| 0.8 | Čeština a angličtina, automatický výběr podle jazyka Windows, ruční volba v přehledu s účinkem po restartu. Překlady zabudované do EXE; formát poznámek beze změny. |
| 0.7.1 | Oprava dvou kolizí lokálních proměnných CS0136; funkce a formát dat beze změny. |
| 0.7 | Animace, pružnost, korekce překryvu, stavy a ukazatele dokončení; ikonka s počtem poznámek, náhled a rychlé vytvoření; Ctrl+Alt+B, Shift+tažení, vyhledávání a správa poznámek v přehledu. |
| 0.6 | Bezrámečkové zaoblené okno, vlastní motiv Theme.xaml. Uživatel potvrdil funkčnost. |
| 0.5 | Ikona Bubbl, počty poznámek, prohlížení hierarchie bez spuštění aplikace. |
| 0.4 | Detekce otevřených oken a výběr aplikace bez ručního hledání EXE. |
| 0.3 | Velikost Ctrl+kolečkem a její uložení; virtuální plocha monitorů a přepočet poloh při změně rozlišení. |
| 0.2 | Ikona EXE u titulku, přímé psaní do bubliny, úprava hranic přesouvání. |
| 0.1 | První nativní C#/WPF verze, průhledný overlay, profily, tray, JSON a spouštění programů. |
| HTML 0.3 | Oprava kolize s window.top; uživatelem potvrzený princip ovládání. |
| HTML 0.2 | Změny inicializace, diagnostika a import JSON. |
| HTML prototyp | První interaktivní strom bublin a gesta. |

## Otevřené ověření

- Verze 0.8.1: [automatické sestavení na Windows a kontroly lokalizace a ukládání volby prošly](https://github.com/PlesnivejSejra/Bubbl/actions/runs/50619568483). Ručně ještě ověřit start s přehledem i bez něj, nezávislost na autostartu, otevření z lišty a globální zkratku před prvním otevřením přehledu.
- Funkčnost verze 0.8 ve Windows potvrdil autor; automatické sestavení a kontroly lokalizace prošly.
- Fullscreen, různé titulky oken a smíšené DPI monitorů.
- Animace, přesun větví a globální klávesová zkratka.
