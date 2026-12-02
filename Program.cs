//Q1
//a)class is refrence type and struct is value type
//b)They support inheritance, so code can be reused instead of duplicated.
//Q2
//a) Shipment is the parent (base) class.
//b) ExpressShipment is the child (derived) class, because it is declared as ExpressShipment : Shipment.
//c) ExpressShipment inherits the TrackingCode property from Shipment. It also has its own ExtraFee property, which is not inherited.
//d) Inheritance is better than duplicating code because the shared code is written once and reused by every child class. A change or bug fix is made in one place only,
//the code is shorter and easier to maintain, and new shipment types can be added easily.
using System;
#region Shipment (struct -> class)
public class Shipment
{
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    public string TrackingCode => _trackingCode;

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }
    public virtual decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5);

    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50m,
            new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Invalid tracking code");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid description");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero");

        if (deliveryFee <= 0)
            throw new ArgumentException("Fee must be greater than zero");

        _trackingCode = trackingCode;
        _description = description;
        _weight = weight;
        _deliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

    // virtual so child classes can add their own lines
    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}
#endregion

#region Shipment types
public class StandardShipment : Shipment
{
    public StandardShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}

public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get { return _extraFee; }
        set
        {
            if (value >= 0)
                _extraFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5) + ExtraFee;

    public ExpressShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (extraFee < 0)
            throw new ArgumentException("Extra fee must be >= 0");

        _extraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Type: Express");
        base.PrintShipment();
        Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
    }
}

public class InternationalShipment : Shipment
{
    private string _destinationCountry;
    private decimal _customsFee;

    public string DestinationCountry
    {
        get { return _destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5) + CustomsFee;

    public InternationalShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (string.IsNullOrWhiteSpace(destinationCountry))
            throw new ArgumentException("Invalid destination country");

        if (customsFee < 0)
            throw new ArgumentException("Customs fee must be >= 0");

        _destinationCountry = destinationCountry;
        _customsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Type: International");
        base.PrintShipment();
        Console.WriteLine($"Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
    }
}
#endregion

#region DeliveryCenter (struct -> class)
public class DeliveryCenter
{
    private const int Capacity = 20;
    private Shipment[] _shipments = new Shipment[Capacity];

    public string CenterName { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= Capacity)
                return null;

            return _shipments[index];
        }
        set
        {
            if (index >= 0 && index < Capacity)
                _shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                    return _shipments[i];
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < Capacity; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < Capacity; i++)
        {
            if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        for (int i = 0; i < Capacity; i++)
        {
            if (_shipments[i] != null)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine();
            }
        }
    }
}
#endregion

#region Main
class Program
{
    static string Ask(string text)
    {
        Console.Write(text);
        return Console.ReadLine();
    }

    static DeliveryAddress ReadAddress()
    {
        string city = Ask("City: ");
        string street = Ask("Street: ");
        int building = int.Parse(Ask("Building number: "));
        return new DeliveryAddress(city, street, building);
    }

    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter(Ask("Center name: "));

        Console.WriteLine("\nEnter Standard shipment");
        StandardShipment standard = new StandardShipment(
            Ask("Tracking code: "),
            Ask("Description: "),
            double.Parse(Ask("Weight: ")),
            decimal.Parse(Ask("Delivery fee: ")),
            ReadAddress());

        Console.WriteLine("\nEnter Express shipment");
        ExpressShipment express = new ExpressShipment(
            Ask("Tracking code: "),
            Ask("Description: "),
            double.Parse(Ask("Weight: ")),
            decimal.Parse(Ask("Delivery fee: ")),
            ReadAddress(),
            decimal.Parse(Ask("Extra fee: ")));

        Console.WriteLine("\nEnter International shipment");
        InternationalShipment international = new InternationalShipment(
            Ask("Tracking code: "),
            Ask("Description: "),
            double.Parse(Ask("Weight: ")),
            decimal.Parse(Ask("Delivery fee: ")),
            ReadAddress(),
            Ask("Destination country: "),
            decimal.Parse(Ask("Customs fee: ")));

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        Console.WriteLine($"\nAll shipments in {center.CenterName}:");
        center.PrintAllShipments();

        string searchCode = Ask("Search by tracking code: ");
        Shipment result = center[searchCode];
        if (result == null)
            Console.WriteLine("Shipment not found.");
        else
            result.PrintShipment();

        string removeCode = Ask("\nRemove tracking code: ");
        if (center.RemoveShipment(removeCode))
            Console.WriteLine("Shipment removed.");
        else
            Console.WriteLine("Shipment not found.");

        Console.WriteLine("\nRemaining shipments:");
        center.PrintAllShipments();
        DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress copy = original;
        copy.City = "Giza";
        Console.WriteLine($"\nOriginal: {original.GetFullAddress()}");
        Console.WriteLine($"Copy: {copy.GetFullAddress()}");
    }
}
#endregion

