Freezer freezer1 = new Freezer();
freezer1.Show();

Console.WriteLine();

Freezer freezer2 = new Freezer("Beko", "RFNE290L");
freezer2.Show();

Console.WriteLine();

Freezer freezer3 = new Freezer("Samsung", "RB34T", 350, -24, true);
freezer3.Show();

Console.WriteLine();

freezer3.Temperature = -20;
freezer3.IsOn = false;
freezer3.Volume = 360;

Console.WriteLine("Changed freezer data:");
freezer3.Show();

Console.WriteLine();
Console.WriteLine($"Company : {Freezer.CompanyName}");
Console.WriteLine($"Freezers created : {Freezer.FreezerCount}");


class Freezer
{
    private string brand = "No brand";
    private string model = "No model";
    private int volume;
    private double temperature;
    private bool isOn;
    private DateTime productionDate;

    private static int freezerCount;
    private static string companyName;

    static Freezer()
    {
        freezerCount = 0;
        companyName = "ColdTech";
    }

    public Freezer()
        : this("No brand", "No model", 200, -18, true)
    {
    }

    public Freezer(string brand, string model)
        : this(brand, model, 200, -18, true)
    {
    }

    public Freezer(string brand, string model, int volume,
        double temperature, bool isOn)
    {
        Brand = brand;
        Model = model;
        Volume = volume;
        Temperature = temperature;
        IsOn = isOn;
        productionDate = DateTime.Now;
        freezerCount++;
    }

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public string Model
    {
        get { return model; }
        set { model = value; }
    }

    public int Volume
    {
        get { return volume; }
        set
        {
            if (value > 0)
                volume = value;
        }
    }

    public double Temperature
    {
        get { return temperature; }
        set { temperature = value; }
    }

    public bool IsOn
    {
        get { return isOn; }
        set { isOn = value; }
    }

    public DateTime ProductionDate
    {
        get { return productionDate; }
    }

    public static int FreezerCount
    {
        get { return freezerCount; }
    }

    public static string CompanyName
    {
        get { return companyName; }
    }

    public void Show()
    {
        Console.WriteLine($"Brand : {Brand}");
        Console.WriteLine($"Model : {Model}");
        Console.WriteLine($"Volume : {Volume} liters");
        Console.WriteLine($"Temperature : {Temperature} C");
        Console.WriteLine($"Is on : {IsOn}");
        Console.WriteLine($"Production date : {ProductionDate}");
    }
}
