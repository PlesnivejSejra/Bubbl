# Pokyny pro vývoj Bubbl

- Komunikuj česky. Projekt je samostatná desktopová aplikace pro Windows (C#, WPF, Win32 API, JSON).
- Zachovej rychlý klik a zápis, bublinovou hierarchii, bezrámečkový zaoblený vzhled a minimum trvale viditelných ovládacích prvků.
- Nezaváděj externí závislosti, účty, cloud, AI, obrázky, odkazy, odkládání, undo nebo režim soustředění bez výslovného schválení. Další kontexty zatím nejsou rozhodnuté.
- Chraň kompatibilitu profilů, pozic a velikostí; při migraci vytvoř zálohu. Nevkládej osobní profily ani lokální logy do Gitu.
- Zachovej funkčnost Sestavit.cmd a Spustit.cmd. Před označením verze za funkční proveď sestavení na Windows a zaznamenej výsledky. Statická kontrola nenahrazuje test WPF.
- Změny overlaye testuj s fullscreenem, více monitory, DPI, fokusem, průchodem kliknutí a změnou rozlišení.
- Každá změna má mít stručný commit a záznam v CHANGELOG.md; známá omezení uváděj pravdivě.
