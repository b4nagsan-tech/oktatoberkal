using System;

namespace Oktatoberkalk;

public class Tanora
{
    public string OraKezdete { get; }
    public string HetNapja { get; }
    public int Ora { get; }
    public int OraSorszama { get; }
    public string EredetiPedagogus { get; }
    public string HelyettesitoPedagogus { get; }
    public string HelyettesitesTipusa { get; }
    public string Osztaly { get; }
    public string Tantargy { get; }
    public string Terem { get; }
    public string Megtartas { get; }

    public Tanora(string oraKezdete, string hetNapja, int ora, int oraSorszama, string eredetiPedagogus, string helyettesitoPedagogus, string helyettesitesTipusa, string osztaly, string tantargy, string terem, string megtartas)
    {
        OraKezdete = oraKezdete;
        HetNapja = hetNapja;
        Ora = ora;
        OraSorszama = oraSorszama;
        EredetiPedagogus = eredetiPedagogus;
        HelyettesitoPedagogus = helyettesitoPedagogus;
        HelyettesitesTipusa = helyettesitesTipusa;
        Osztaly = osztaly;
        Tantargy = tantargy;
        Terem = terem;
        Megtartas = megtartas;
    }
}
