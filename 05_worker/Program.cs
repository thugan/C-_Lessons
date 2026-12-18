Worker[] Pracivnyky = new Worker[5];

for (int i = 0; i < Pracivnyky.Length; i++)
{
    bool Stvoreno = false;

    while (!Stvoreno)
    {
        try
        {
            Worker Pracivnyk = new Worker();

            Console.WriteLine($"Pracivnyk {i + 1}");

            Console.Write("Vvedit prizvyshche ta inicialy : ");
            Pracivnyk.PrizvyshcheInitsialy = Console.ReadLine()!;

            Console.Write("Vvedit vik : ");
            Pracivnyk.Vik = int.Parse(Console.ReadLine()!);

            Console.Write("Vvedit zarplatu : ");
            Pracivnyk.Zarplata = double.Parse(Console.ReadLine()!);

            Console.Write("Vvedit datu pryiomu na robotu : ");
            Pracivnyk.DataPryjomu = DateTime.Parse(Console.ReadLine()!);

            Pracivnyky[i] = Pracivnyk;
            Stvoreno = true;
        }
        catch (FormatException Vynyatok)
        {
            Console.WriteLine($"Pomylka formatu : {Vynyatok.Message}");
            Console.WriteLine("Vvedit dani pracivnyka shche raz.");
        }
        catch (ArgumentOutOfRangeException Vynyatok)
        {
            Console.WriteLine($"Pomylka znachennia : {Vynyatok.Message}");
            Console.WriteLine("Vvedit dani pracivnyka shche raz.");
        }
        catch (ArgumentException Vynyatok)
        {
            Console.WriteLine($"Pomylka danykh : {Vynyatok.Message}");
            Console.WriteLine("Vvedit dani pracivnyka shche raz.");
        }
    }

    Console.WriteLine();
}

// Sort workers by surname and initials
for (int i = 0; i < Pracivnyky.Length - 1; i++)
{
    for (int j = i + 1; j < Pracivnyky.Length; j++)
    {
        if (string.Compare(Pracivnyky[i].PrizvyshcheInitsialy,
            Pracivnyky[j].PrizvyshcheInitsialy) > 0)
        {
            Worker Timchasovyj = Pracivnyky[i];
            Pracivnyky[i] = Pracivnyky[j];
            Pracivnyky[j] = Timchasovyj;
        }
    }
}

Console.WriteLine("Pracivnyky, vidsortovani za prizvyshchem :");
for (int i = 0; i < Pracivnyky.Length; i++)
    Console.WriteLine(Pracivnyky[i].PrizvyshcheInitsialy);

Console.WriteLine();
Console.Write("Vvedit stazh roboty v rokakh : ");
int PotribnyjStazh = int.Parse(Console.ReadLine()!);

Console.WriteLine("Pracivnyky zi stazhem bilshe za zadanyj :");
for (int i = 0; i < Pracivnyky.Length; i++)
{
    if (Pracivnyky[i].OtrymatyStazh() > PotribnyjStazh)
        Console.WriteLine(Pracivnyky[i].PrizvyshcheInitsialy);
}


class Worker
{
    private string prizvyshcheInitsialy = "";
    private int vik;
    private double zarplata;
    private DateTime dataPryjomu;

    public string PrizvyshcheInitsialy
    {
        get { return prizvyshcheInitsialy; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new FormatException("Prizvyshche ta inicialy ne mozhut buty porozhnimy.");

            string[] Slova = value.Split(new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            if (Slova.Length < 2)
                throw new FormatException("Vvedit prizvyshche ta inicialy.");

            prizvyshcheInitsialy = value;
        }
    }

    public int Vik
    {
        get { return vik; }
        set
        {
            if (value < 18 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(Vik), value,
                    "Vik mae buty vid 18 do 100 rokiv.");

            vik = value;
        }
    }

    public double Zarplata
    {
        get { return zarplata; }
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Zarplata), value,
                    "Zarplata mae buty bilshe za 0.");

            zarplata = value;
        }
    }

    public DateTime DataPryjomu
    {
        get { return dataPryjomu; }
        set
        {
            if (value > DateTime.Now)
                throw new ArgumentException("Data pryiomu na robotu ne mozhe buty u maibutnomu.",
                    nameof(DataPryjomu));

            dataPryjomu = value;
        }
    }

    public int OtrymatyStazh()
    {
        DateTime Sogodni = DateTime.Now;
        int Stazh = Sogodni.Year - DataPryjomu.Year;

        if (Sogodni < DataPryjomu.AddYears(Stazh))
            Stazh--;

        return Stazh;
    }
}
