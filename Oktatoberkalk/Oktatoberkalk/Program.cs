using ClosedXML.Excel;
using Oktatoberkalk;
using System.Globalization;

// --------------------------------------------------
// Fájlrendszer

void fajlrendszer()
{
    if (!Directory.Exists("../../../../../Excel")) Directory.CreateDirectory("../../../../../Excel");
    if (!Directory.Exists("../../../../../Excel/Forras")) Directory.CreateDirectory("../../../../../Excel/Forras");
    if (!Directory.Exists("../../../../../Excel/Tanarok")) Directory.CreateDirectory("../../../../../Excel/Tanarok");
}

string kimenetiMappa(DateTime datum)
{
    string ev = $"../../../../../Excel/Tanarok/{datum.Year}";
    string honap = $"{ev}/{datum.Month:D2}";

    if (!Directory.Exists(ev)) Directory.CreateDirectory(ev);
    if (!Directory.Exists(honap)) Directory.CreateDirectory(honap);

    return honap;
}

// --------------------------------------------------
// Fájlműveletek

List<Tanora> beolvas(string forras)
{
    var forrasFajl = new XLWorkbook($"../../../../../Excel/{forras}");
    IXLWorksheet munkalap = forrasFajl.Worksheet(1);
    List<Tanora> tanorak = [];

    foreach (IXLRangeRow sor in munkalap.RangeUsed().RowsUsed().Skip(1))
    {
        Tanora jelenlegi = new(sor.Cell(1).GetString(), sor.Cell(2).GetString(), int.Parse(sor.Cell(3).GetString()), int.Parse(sor.Cell(4).GetString()), sor.Cell(5).GetString(), sor.Cell(6).GetString(), sor.Cell(7).GetString(), sor.Cell(8).GetString(), sor.Cell(9).GetString(), sor.Cell(10).GetString(), sor.Cell(11).GetString());
        tanorak.Add(jelenlegi);
    }

    return tanorak;
}

// --------------------------------------------------
// Csoportosítás és számolás

// Ha van helyettes pedagógus akkor ő kapja a fizetést
string tanarNeve(Tanora t)
{
    return !string.IsNullOrWhiteSpace(t.HelyettesitoPedagogus) ? t.HelyettesitoPedagogus : t.EredetiPedagogus;
}

// Egy szótár = egy tanár (egy PDF)
// Kulcs: "osztály|tantárgy" (egy sor a táblázatban), érték: a sor órái
List<Dictionary<string, List<Tanora>>> csoportositas(List<Tanora> tanorak)
{
    List<Dictionary<string, List<Tanora>>> tanarok = [];

    foreach (Tanora tanora in tanorak)
    {
        if (tanora.Megtartas != "Megtartott óra") continue;

        string nev = tanarNeve(tanora);
        string kulcs = $"{tanora.Osztaly}|{tanora.Tantargy}";

        Dictionary<string, List<Tanora>>? tanar = null;
        foreach (Dictionary<string, List<Tanora>> d in tanarok)
        {
            if (tanarNeve(d.Values.First()[0]) == nev)
            {
                tanar = d;
                break;
            }
        }

        if (tanar == null)
        {
            tanar = [];
            tanarok.Add(tanar);
        }

        if (!tanar.ContainsKey(kulcs)) tanar[kulcs] = [];
        tanar[kulcs].Add(tanora);
    }

    return tanarok;
}

int osszesOra(Dictionary<string, List<Tanora>> tanar)
{
    int osszes = 0;
    foreach (List<Tanora> sor in tanar.Values) osszes += sor.Count;
    return osszes;
}

int berezes(int ber, Dictionary<string, List<Tanora>> tanar)
{
    return osszesOra(tanar) * ber;
}

// Az "Időpontja" oszlop sorai egy táblázatsorhoz, pl. "2026.11.05 2 óra"
List<string> idopontok(List<Tanora> sorOrai)
{
    return [.. sorOrai
        .GroupBy(t => DateTime.Parse(t.OraKezdete, new CultureInfo("hu-HU")).Date)
        .OrderBy(g => g.Key)
        .Select(g => $"{g.Key:yyyy.MM.dd} {g.Count()} óra")];
}

// --------------------------------------------------
// Kiírás (PDF) - Sanyika annyival lógsz nekem hogy még ebben is segítek you better finish ts shit
//
// Kapott adatok:
//   nev     - a tanár neve
//   tanar   - kulcs: "osztály|tantárgy", érték: a sor órái
//   fizetes - a fizetendő bruttó összeg
//   mappa   - ide kell menteni a PDF-et
//
// Segítség:
//   sor.Key.Split('|')[0] -> osztály, [1] -> tantárgy
//   sor.Value.Count       -> a sor óraszáma
//   idopontok(sor.Value)  -> az "Időpontja" oszlop sorai
//   osszesOra(tanar)      -> "Összesen"

void kiiras(string nev, Dictionary<string, List<Tanora>> tanar, int fizetes, string mappa)
{
    // Ideiglenes: konzolra ír, amíg nincs meg a PDF
    Console.WriteLine($"\n{nev}");
    foreach (KeyValuePair<string, List<Tanora>> sor in tanar)
    {
        string[] resz = sor.Key.Split('|');
        Console.WriteLine($"  {resz[0]} - {resz[1]}: {sor.Value.Count} óra");
        foreach (string nap in idopontok(sor.Value)) Console.WriteLine($"      {nap}");
    }
    Console.WriteLine($"  Összesen: {osszesOra(tanar)} óra, fizetendő: {fizetes} Ft");
}

// --------------------------------------------------
// Menü

void menu()
{
    Console.WriteLine("==================================================\n               Oktatói Bérkalkulátor               \n==================================================\n\nElérhető fájlok: ");

    string[] fajlnevek = Directory.GetFiles("../../../../../Excel/Forras");

    for (int i = 0; i < fajlnevek.Length; i++)
    {
        Console.WriteLine($"({i + 1}) {Path.GetFileName(fajlnevek[i])}");
    }

    Console.WriteLine("\nA válaszott fájl sorszáma: ");

    if (int.TryParse(Console.ReadLine(), out int sorszam) && sorszam > 0 && sorszam <= fajlnevek.Length)
    {
        List<Tanora> tanorak = beolvas($"Forras/{Path.GetFileName(fajlnevek[sorszam - 1])}");
        if (tanorak.Count == 0) {
            Console.WriteLine("A fájl nem tartalmaz órákat!");
            menu();
            return;
        }

        DateTime elso = DateTime.Parse(tanorak[0].OraKezdete, new CultureInfo("hu-HU"));
        string mappa = kimenetiMappa(elso);

        Console.WriteLine("Tanóradíj: ");
        if (int.TryParse(Console.ReadLine(), out int tanoradij))
        {
            foreach (Dictionary<string, List<Tanora>> tanar in csoportositas(tanorak))
            {
                string nev = tanarNeve(tanar.Values.First()[0]);
                kiiras(nev, tanar, berezes(tanoradij, tanar), mappa);
            }
        }
        else
        {
            Console.WriteLine("Hiba! Kérem, adjon meg egy helyes tanóradíjat!");
            menu();
        }
    }
    else
    {
        Console.WriteLine("Hiba! Kérem, adjon meg egy helyes sorszámot!");
        menu();
    }
}

// --------------------------------------------------
// Indító

fajlrendszer();
menu();