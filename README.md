# Oktatói Bérkalkulátor

Konzolos program, amely egy havi órakimutatás (Excel) alapján minden oktatóhoz elkészíti az adott hónapban megtartott órák és a fizetendő bruttó összeg kimutatását PDF formátumban.

## Működés

1. A program az `Excel/Forras` mappában keresi a forrásfájlokat (`.xlsx`).
2. A menüben ki kell választani a fájlt, majd meg kell adni a tanóradíjat (Ft/óra).
3. A program beolvassa az órákat, és csak a `Megtartott óra` állapotú sorokat veszi figyelembe.
4. Az órákat oktatók szerint, azon belül osztály és tantárgy szerint csoportosítja.
5. Kiszámolja az oktatók fizetését: összes óra × tanóradíj.
6. Az eredmény az `Excel/Tanarok/<év>/<hónap>` mappába kerül (`<Oktató neve>.pdf`), az évet és a hónapot az adatok dátumából veszi.

Ha az órát helyettesítő pedagógus tartotta, a fizetés őt illeti.

## A forrásfájl felépítése

A forrásfájl pontos felépítéséhez és strukturálásához az `Excel/Forras/Megtartott_órák_export_MINTA.xlsx` példafájl nyújt segítséget.

Az első munkalap első sora fejléc, az oszlopok sorrendje:

| # | Oszlop |
|---|--------|
| 1 | Óra kezdete |
| 2 | Hét napja |
| 3 | Óra |
| 4 | Óra sorszám |
| 5 | Eredeti pedagógus |
| 6 | Helyettesítő pedagógus |
| 7 | Helyettesítés típusa |
| 8 | Osztály / Csoport |
| 9 | Tantárgy |
| 10 | Terem |
| 11 | Elmaradt / Megtartott tanóra |

## Mappaszerkezet


```
Excel/
	Forras/
		Megtartott_órák_export_MINTA.xlsx   példafájl a strukturáláshoz
	Tanarok/
		2026/
			11/                               elkészült PDF kimutatások

```

A hiányzó mappákat a program indításkor létrehozza.

## Rendszerkövetelmények

* **Operációs rendszer:** Windows
* **Futtatókörnyezet:** .NET SDK / Runtime
* **NuGet csomagok:**
  * `ClosedXML` (Excel fájlok kezeléséhez)
  * `QuestPDF` (PDF kimutatások generálásához)

## Készítők

* Nagy Izabella
* Nagy Sándor Márk