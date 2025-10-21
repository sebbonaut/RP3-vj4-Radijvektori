using Radijvektori;

Radijvektor a = new Radijvektor();
Radijvektor b;
//Radijvektor c = default;
b.X = 2; b.Y = 2; b.Z = 3;
Console.WriteLine((a - 4 * b).ToString());
//Console.WriteLine(c);
Radijvektor d;
Unos(out d); // postoji i in modifikator
Console.WriteLine(d);

static void Unos(out Radijvektor r)
{
    r.X = r.Y = r.Z = 0;
    while(true)
    {
        Console.WriteLine("Unesite koodinate odvojene razmakom:");
        var ulaz = Console.ReadLine();
        if (ulaz == null)
            continue;
        var koordinate = ulaz.Split(' ');
        if (koordinate.Length != 3)
            continue;
        if (!double.TryParse(koordinate[0], out r.X)
            || !double.TryParse(koordinate[1], out r.Y)
            || !double.TryParse(koordinate[2], out r.Z))
            continue;
        break;
    }
}

/* Radijvektor[] radijvektori = new Radijvektor[10];
foreach (var r in radijvektori)
{
    Console.WriteLine(r);
}

Temp d = new Temp();
Console.WriteLine(d.R); */

/* internal class Temp
{
    public Radijvektor R;
} */
