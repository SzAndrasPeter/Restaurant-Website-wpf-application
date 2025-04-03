# 3. Mici kifőzdéje®

***

## ISMERTETŐ
Az alkalmazás egy interaktív éttermi rendszer, amely lehetővé teszi a felhasználók számára,
hogy asztalt foglaljanak, rendeléseket adjanak le, számlákat kezeljenek, és kilépjenek a programból.
Az alkalmazás egy főmenüvel indul, amelyből az egyes funkciók elérhetők.

***

## FŐMENÜ
A főmenü az alkalmazás kezdőképernyője, amely a következő elemeket tartalmazza:

- **Étterem logója**: Egy kör alakú logó, amely az *étterem séfét* mutatja.
- **Cím**: Az étterem neve.
- **Fő gombok**:
    - **Foglalás**: Asztalfoglalás menü megnyitása.
    - **Rendelés**: Ételek rendelése.
    - **Számlázás**: A számla kiállítása és fizetés.
    - **Kilépés**: Az alkalmazás bezárása.

A felhasználók az egérrel navigálhatnak az egyes menüpontok között.

***

## ASZTALFOGLALÁS
A foglalási rendszer lehetővé teszi, hogy a felhasználók előre lefoglalják az étterem asztalait. A folyamat a következőképpen zajlik:

1. **Kapcsolati adatok megadása**: A foglalás megerősítéséhez a felhasználó megadja az e-mail címét és telefonszámát.
2. **Dátum és idő kiválasztása**: A felhasználó egy naptár és időpont választó segítségével meghatározza a foglalás időpontját (pl. "2025.04.10. 18:00").
> ! Az étterem csak 30 nappal előre fogad asztalfoglalásokat !
3. **Vendégek száma**: A foglalás hány főre szól.
4. **Mentés**: A rendszer ellenőrzi, hogy az adott időpontra van-e már foglalás ugyanazzal az e-mail címmel vagy telefonszámmal.
5. **Visszaigazolás**: Ha a foglalás sikeres, egy üzenet jelenik meg, és a rendszer elmenti az adatokat egy JSON fájlba.

Foglalások törlése a képernyő jobb oldalán található.
Itt a felhasználók törölhetik a foglalásukat az e-mail címük megadásával.

***

## RENDELÉS
Az éttermi alkalmazás rendelési rendszert is tartalmaz, amely lehetővé teszi a magyaros ételek kiválasztását, majd a rendelés leadását.
A rendelési folyamat:
1. **Megjelenítés**: Az étterem aktuális kínálata jelenik meg, étlap dizájn formájában.
2. **Ételek kiválasztása**: A felhasználó kiválaszthatja a kívánt termékeket, melyek rendelési mennyiségét egy csúszkával állíthatja.
> ! Jobb felső sarokban a *Help*  fülön található segítség az étlaphoz !
3. **Mennyiség beállítása**: A csúszka állításával megadhatjuk a rendelni kívánt mennyiséget (0 - 8).
4. **Rendelés leadása**: Az összesítés után a rendelést menti a rendszer és visszaigazolást küld.

***

## SZÁMLÁZÁS
A felhasználók itt tekinthetik meg és fizethetik ki a számláikat:
1. **Azonosítása**: A felhasználó beírja a foglaláshoz és rendeléshez használt email címét, így megkapja a hozzá tartozó számlát.
2. **Számla megtekintése**: Az emailhez tartozó összes számla egyben tekinthető meg, árakkal és végösszeggel.
3. **Kifizetés**: Az *OK* gombra kattintva kfiizetjük a számlát.
4. **Fizetés visszaigazolása**: A sikeres tranzakció után a számla lezárásra kerül.

***

## KILÉPÉS
A felhasználók a *Kilépés* gomb segítségével bezárhatják az alkalmazást.

***

### ÖSSZEGZÉS
Ez az alkalmazás egy teljes körű éttermi menedzsment rendszert kínál, amely megkönnyíti az ügyfelek számára az asztalfoglalást, rendelést és számlázást.
Az egyszerű kezelőfelület és az interaktív funkciók biztosítják a felhasználóbarát élményt.

Ha kérdése van, forduljon munkatársainkhoz *weboldalunkon*!

Kellemes étkezést és jó szórakozást kíván:
MENŐ BOHÓCOK - 2025.04.03.