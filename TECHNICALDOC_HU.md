# FEJLESZTŐI DOKUMENTÁCIÓ


## RENDSZERARCHITEKTÚRA

Az alkalmazás egy *WPF (Windows Presentation Foundation)* alapú asztali alkalmazás, amely az *MVVM (Model-View-ViewModel)* architektúrát követi.

- **View (Nézet)**: A grafikus felhasználói felület (XAML fájlok).
- **Model (Adatmodell)**: Az alkalmazás által kezelt adatok, például a foglalások és rendelések.
- **ViewModel (Nézetmodell)**: Az üzleti logika, amely a View és a Model között közvetít.


## TECHNOLÓGIÁK

- **Nyelv**: C#
- **Felhasznált könyvtárak**: Newtonsoft.Json (JSON fájlkezeléshez)
- **Adatkezelés**: JSON fájlban tárolt adatok


## FŐ FUNKCIÓK

1. **Foglalások kezelése**
- Foglalás létrehozása, mentése JSON fájlba
- Foglalás törlése e-mail cím alapján
- Duplikált foglalások ellenőrzése

2. **Rendelések kezelése**
- Ételek listázása
- Mennyiségkezelés
- Rendelések mentése

3. **Számlázás**
- Számlák generálása és megjelenítése
- Több számla összevonása


## ADATKEZELÉS

Az adatok JSON fájlokban tárolódnak. Példa egy foglalásra:

```
{
    "Email": "pelda@domain.com",
    "Telefon": "123456789",
    "Datum": "2024-04-10",
    "Idopont": "18:30",
    "Letszam": 4
}
```


## HIBAKEZELÉS

- Hibás vagy hiányos adatok esetén a felhasználó figyelmeztető üzenetet kap.
- JSON fájl hibás formátuma esetén az alkalmazás automatikusan új fájlt hoz létre.

***

Ezzel a fejlesztői dokumentáció átfogó képet ad az alkalmazás belső működéséről és további fejlesztési lehetőségekről.

Képek forrása:
- https://www.magyaros-etterem.hu/heti-menue
- https://diningcity.hu/magyaros-etterem-budapest

MENŐ BOHÓCOK - 2025.04.03.