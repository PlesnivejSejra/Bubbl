# Ruční testování Bubbl na Windows

Toto je kontrolní seznam, nikoli zpráva o již provedených testech.

- [ ] Čisté sestavení pomocí `Sestavit.cmd`, bez chyb v `sestaveni.log`.
- [ ] Spuštění a ukončení přes systémovou lištu, opakované spuštění, autostart.
- [ ] 0.8.1: výchozí nezaškrtnutá volba zobrazí přehled; zaškrtnutí se uloží okamžitě, přehled zůstane otevřený.
- [ ] Ukončit přes ikonu u hodin a spustit znovu: pouze tray ikona, bez probliknutí přehledu či tlačítka v hlavním panelu; před otevřením přehledu ověřit bubliny a Ctrl+Alt+B v jiné aplikaci.
- [ ] Ze skrytého startu otevřít přehled dvojklikem i přes menu ikony, skrýt a opět otevřít. Odškrtnout volbu, ukončit, znovu spustit: přehled se zobrazí.
- [ ] Vyzkoušet obě volby nezávisle (automatické spuštění s Windows zapnuté/vypnuté), v češtině i angličtině; při přihlášení do Windows se přehled nezobrazí jen se zaškrtnutou volbou.
- [ ] Přidání běžící aplikace, ruční EXE, ikona EXE, minimalizovaná okna, více oken stejného procesu.
- [ ] Rozbalení/sbalení stromu, izolace větví, návrat, rychlá editace nové bubliny a Enter/Escape.
- [ ] Tažení středu i okraje, Shift+tažení pod jiného rodiče; odmítnutí cyklu; Ctrl+kolečko; dokončení prostředním tlačítkem.
- [ ] Uložení pozic, velikostí a stavů; restart; migrace zálohované kopie dat z 0.6.
- [ ] Hledání, filtrování, přidání a dokončení ze seznamu, počty a ukazatele dokončení.
- [ ] Titulková ikona: přesun, počet, náhled, dvojklik, změna aktivního okna.
- [ ] Ctrl+Alt+B v aplikaci s profilem i bez něj; kolize zkratky; fullscreen.
- [ ] Jeden monitor, více monitorů, různé DPI, změna rozlišení, odpojení monitoru a pozice mimo pracovní plochu.
- [ ] Kliky mezi bublinami, fokus při psaní, maximalizace, borderless a exclusive fullscreen.
- [ ] Zkouška s větším stromem, plynulost animací a odezva.

Při hlášení chyby uveď verzi Bubbl, verzi Windows, aplikaci, konfiguraci monitorů a DPI, přesný postup a skutečné chování. Logy nejprve zkontroluj kvůli osobním cestám a údajům.
