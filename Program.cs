using KaracsonyApp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

List<Ajandek> ajandekek = new List<Ajandek>();
string[] sorok = File.ReadAllLines("ajandekok.txt");

foreach (string sor in sorok.Skip(1))
{
    string[] adatok = sor.Split('|');

    Ajandek ajandek = new Ajandek(
        adatok[0],
        adatok[1],
        adatok[2],
        adatok[3],
        int.Parse(adatok[4]),
        int.Parse(adatok[5]),
        bool.Parse(adatok[6])
    );

    ajandekek.Add(ajandek);
}

Console.WriteLine("Beolvasott ajándékok száma: " + ajandekek.Count + " db");


Console.WriteLine("\n1. Szűrés és egyedi értékek:");

int becsomagolt = ajandekek
    .Where(a => a.Becsomagolva == true && a.SulyGramm <= 1000)
    .Count();

Console.WriteLine("Becsomagolt, legfeljebb 1000 grammos ajándékok: " + becsomagolt + " db");

var kategoriak = ajandekek.Select(a => a.Kategoria).Distinct();

Console.WriteLine("Előforduló kategóriák: " + string.Join(", ", kategoriak));

Console.WriteLine("\n2. Top 3 legértékesebb karácsonyi ajándék:");

foreach (var item in ajandekek
    .OrderByDescending(a => a.GyartasiKoltsegEur)
    .Take(3))
{
    Console.WriteLine(item);
}

Console.WriteLine("\n3. Aggregációs statisztikák:");

int osszsuly = ajandekek.Sum(a => a.SulyGramm);

Console.WriteLine("Ajándékok összsúlya: " + osszsuly + " g");

double atlag = ajandekek.Average(a => a.GyartasiKoltsegEur);

Console.WriteLine("Átlagos gyártási költség: " + atlag.ToString("F1") + " EUR");

int legnehezebb = ajandekek.Max(a => a.SulyGramm);
int legkonnyebb = ajandekek.Min(a => a.SulyGramm);

Console.WriteLine("Legnagyobb súly: " + legnehezebb + " g");
Console.WriteLine("Legkisebb súly: " + legkonnyebb + " g");


Console.WriteLine("\n4. Elemkeresés és szélsőértékek:");

var legdragabb = ajandekek
    .OrderByDescending(a => a.GyartasiKoltsegEur)
    .First();

Console.WriteLine("Legdrágább ajándék: " + legdragabb.Kod + " - " +
    legdragabb.AjandekNev + " (" + legdragabb.GyartasiKoltsegEur + " EUR)");

var legkonnyebbAjandek = ajandekek
    .OrderBy(a => a.SulyGramm)
    .First();

Console.WriteLine("Legkönnyebb ajándék: " + legkonnyebbAjandek.Kod +
    " - " + legkonnyebbAjandek.AjandekNev +
    " (" + legkonnyebbAjandek.SulyGramm + " g)");

var ajandek105 = ajandekek.FirstOrDefault(a => a.Kod == "AJ-105");

if (ajandek105 != null)
{
    Console.WriteLine("AJ-105 kódú ajándék: " + ajandek105.AjandekNev +
        " (" + ajandek105.Kategoria + " - " + ajandek105.Muhely + ")");
}

var elsoElektronika = ajandekek.FirstOrDefault(
    a => a.Kategoria == "Elektronika" && a.Becsomagolva == false);

if (elsoElektronika != null)
{
    Console.WriteLine("Első becsomagolatlan elektronikai ajándék: " +
        elsoElektronika.Kod + " - " + elsoElektronika.AjandekNev);
}

Console.WriteLine("\n5. Logikai vizsgálatok:");

bool van2000 = ajandekek.Any(a => a.SulyGramm > 2000);

Console.WriteLine("Van 2000 gramm feletti ajándék: " +
    (van2000 ? "Igen" : "Nem"));

bool minden10 = ajandekek.All(a => a.GyartasiKoltsegEur >= 10);

Console.WriteLine("Minden ajándék költsége legalább 10 EUR: " +
    (minden10 ? "Igen" : "Nem"));

List<string> muhelyek = ajandekek
    .Select(a => a.Muhely)
    .Distinct()
    .ToList();

bool szerepel = muhelyek.Contains("Jegpalota-muhely");

Console.WriteLine("Szerepel a Jegpalota-muhely: " +
    (szerepel ? "Igen" : "Nem szerepel"));


Console.WriteLine("\n6. Műhelyenkénti összesítés:");

var csoportok = ajandekek.GroupBy(a => a.Muhely);

foreach (var csoport in csoportok)
{
    int darab = csoport.Count();

    int koltseg = csoport.Sum(a => a.GyartasiKoltsegEur);

    Console.WriteLine("- " + csoport.Key + ": " +
        darab + " db ajándék | Összköltség: " +
        koltseg + " EUR");
}


var becsomagoltAjandekok = ajandekek
    .Where(a => a.Becsomagolva == true)
    .OrderBy(a => a.AjandekNev)
    .ToList();
using (StreamWriter iro = new StreamWriter("szanra_kesz_ajandekok.txt"))
{
    iro.WriteLine("Kod;AjandekNev;Kategoria;SulyGramm;GyartasiKolts egEur");

    foreach (var item in becsomagoltAjandekok)
    {
        iro.WriteLine(
            item.Kod + ";" +
            item.AjandekNev + ";" +
            item.Kategoria + ";" +
            item.SulyGramm + ";" +
            item.GyartasiKoltsegEur
        );
    }
}

Console.WriteLine("\nA szanra_kesz_ajandekok.txt fájl sikeresen elkészült.");