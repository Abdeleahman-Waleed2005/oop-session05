//Q1-Objerct Copying 

//A- Both variables refer to the same pbject in memory.
//B- No, assigning an object variable to another doesn't create a new object.
//C- Copying an object creates a new object, while copying a refrence makes both variables point to the same object.

//Q2-Shallow copy vs deep copy 

//A- shallow copy creates a new object bur shares references to nested objects.
//B- Deep copy creates a new object and copies all referenced objects independently.
//C- Reference-type members share the same objects.
//D- Referene-type members become seperate independent objects.
//E- Deep copy os safer when modifying copied data without affecting the original.

//Q3- Static members 

//A- A static fieldis shared by all objects, while an instance fields belong to each object.
//B- A static method belongs to the class connot directly access instance members.
//C- A static constractor initializes static members and runs automatically once.
//D- A static class contains only static members, and objects cannot be created form it.

//Q-4 Extensions methods 

//A- An extansion method adds functinality to an exiting type without modifying its original code.
//B- this 
//C- inside a static class.
//D- No, it cannot directly access private members.

//Q-5 Partial classes and partial metods

//A- A partial class allows one class to devided into multible files.
//B- To organize code and make it easier to maintain.
//C- A partial is a method declared in one part of a partial class and implemented in another.
//D- If it has no implementation, its declaration and calls are removed by the compiler.



using System;

// Q1 - Delivery Address Struct
public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return BuildingNumber + ", " + Street + ", " + City;
    }
}

// Q2 - ITrackable Interface
public interface ITrackable
{
    string GetTrackingStatus();
}

// Q3 - IInsurable Interface
public interface IInsurable
{
    decimal CalculateInsurance();
}

// Q4 - Abstract Shipment Class
public abstract class Shipment : ITrackable, IInsurable
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;

    public string TrackingCode
    {
        get { return trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                trackingCode = value;
        }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public abstract decimal EstimatedCost { get; }

    public abstract string GetTrackingStatus();

    public abstract decimal CalculateInsurance();

    public Shipment(string code, string desc, decimal weight,
        decimal fee, DeliveryAddress address)
    {
        trackingCode = code;
        description = desc;
        this.weight = weight;
        deliveryFee = fee;
        Destination = address;
    }

    // Q5 - UpdateWeight Overloading
    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraWeight)
    {
        if (newWeight > 0 && extraWeight >= 0)
            Weight = newWeight + extraWeight;
    }

    // Q6 - PrintShipment
    public virtual void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
        Console.WriteLine("Insurance: " + CalculateInsurance());
    }
}

// Q7 - StandardShipment
public class StandardShipment : Shipment
{
    public StandardShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5; }
    }

    public override string GetTrackingStatus()
    {
        return "Standard Shipment - In Transit";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nStandard Shipment");
        base.PrintShipment();
    }
}

// Q8 - ExpressShipment
public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; set; }

    public ExpressShipment(string code, string desc,
        decimal weight, decimal fee, decimal extraFee,
        DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + ExtraFee; }
    }

    public override string GetTrackingStatus()
    {
        return "Express Shipment - Out for Delivery";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nExpress Shipment");
        base.PrintShipment();
        Console.WriteLine("Extra Fee: " + ExtraFee);
    }
}

// Q9 - InternationalShipment
public class InternationalShipment : Shipment
{
    public string DestinationCountry { get; set; }
    public decimal CustomsFee { get; set; }

    public InternationalShipment(string code, string desc,
        decimal weight, decimal fee, string country,
        decimal customsFee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
        DestinationCountry = country;
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + CustomsFee; }
    }

    public override string GetTrackingStatus()
    {
        return "International Shipment - Customs Clearance";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nInternational Shipment");
        base.PrintShipment();
        Console.WriteLine("Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee: " + CustomsFee);
    }
}

// Q10 - PriorityInternationalShipment
public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string code, string desc,
        decimal weight, decimal fee, string country,
        decimal customsFee, DeliveryAddress address)
        : base(code, desc, weight, fee, country, customsFee, address)
    {
    }

    public override string GetTrackingStatus()
    {
        return "Priority International - Priority Processing";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}

// Q11 - CompletedShipment (Sealed Class)
public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5; }
    }

    public override string GetTrackingStatus()
    {
        return "Completed - Delivered";
    }

    public override decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}

// Q12 - Driver Class
public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(int id, string name, string phone)
    {
        DriverId = id;
        FullName = name;
        PhoneNumber = phone;
    }
}

// Q13 - DeliveryReport
public static class DeliveryReport
{
    public static void PrintReport(Shipment shipment)
    {
        if (shipment != null)
            shipment.PrintShipment();
    }
}

// Q14 - DeliveryCenter
public class DeliveryCenter
{
    public string CenterName { get; set; }

    public Driver Driver { get; set; }

    private Shipment[] shipments = new Shipment[20];
    private int count = 0;

    // Integer Indexer
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < count)
                return shipments[index];

            return null;
        }
        set
        {
            if (index >= 0 && index < count && value != null)
                shipments[index] = value;
        }
    }

    // String Indexer
    public Shipment this[string code]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == code)
                    return shipments[i];
            }

            return null;
        }
    }

    public DeliveryCenter(string name)
    {
        CenterName = name;
    }

    // AddShipment
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null || count >= shipments.Length)
            return false;

        shipments[count] = shipment;
        count++;

        return true;
    }

    // RemoveShipment
    public bool RemoveShipment(string code)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == code)
            {
                for (int j = i; j < count - 1; j++)
                    shipments[j] = shipments[j + 1];

                shipments[count - 1] = null;
                count--;

                return true;
            }
        }

        return false;
    }

    // Q15 - Print All Shipments
    public void PrintAllShipments()
    {
        Console.WriteLine("\n===== Delivery Center =====");
        Console.WriteLine(CenterName);

        for (int i = 0; i < count; i++)
        {
            shipments[i].PrintShipment();
        }
    }

    // Q16 - Print Tracking Statuses
    public void PrintTrackingStatuses()
    {
        Console.WriteLine("\n===== Tracking Statuses =====");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(
                shipments[i].TrackingCode + " : " +
                shipments[i].GetTrackingStatus());
        }
    }
}

// Q17 - DeliveryHelper
public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}

// Q18 - Main Method
public class Program
{
    public static void Main(string[] args)
    {
        // Create Driver
        Driver driver = new Driver(
            1, "Ahmed Mohamed", "01012345678");

        // Create Delivery Center
        DeliveryCenter center =
            new DeliveryCenter("Main Center");

        center.Driver = driver;

        // Create Addresses
        DeliveryAddress address1 =
            new DeliveryAddress("Cairo", "Nasr City", 10);

        DeliveryAddress address2 =
            new DeliveryAddress("Giza", "Dokki", 20);

        // Create Shipments
        StandardShipment standard =
            new StandardShipment(
                "SH001", "Laptop", 3, 80, address1);

        ExpressShipment express =
            new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, 30, address1);

        InternationalShipment international =
            new InternationalShipment(
                "SH003", "Television", 8, 120,
                "Germany", 100, address2);

        PriorityInternationalShipment priority =
            new PriorityInternationalShipment(
                "SH004", "Computer", 4, 100,
                "France", 50, address2);

        CompletedShipment completed =
            new CompletedShipment(
                "SH005", "Book", 1, 20, address1);

        // Add Shipments
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);
        center.AddShipment(priority);
        center.AddShipment(completed);

        // Print All Shipments
        center.PrintAllShipments();

        // Print Tracking Statuses
        center.PrintTrackingStatuses();

        // Demonstrate Dynamic Binding
        Shipment[] allShipments =
        {
            standard,
            express,
            international,
            priority,
            completed
        };

        Console.WriteLine("\n===== Dynamic Binding =====");

        foreach (Shipment shipment in allShipments)
        {
            shipment.PrintShipment();
        }

        // Demonstrate Interfaces
        Console.WriteLine("\n===== Interfaces =====");

        foreach (Shipment shipment in allShipments)
        {
            ITrackable trackable = shipment;
            IInsurable insurable = shipment;

            Console.WriteLine(trackable.GetTrackingStatus());
            Console.WriteLine("Insurance: " +
                insurable.CalculateInsurance());
        }

        // Demonstrate DeliveryReport
        Console.WriteLine("\n===== Delivery Report =====");

        DeliveryReport.PrintReport(standard);

        // Demonstrate UpdateWeight Overloading
        standard.UpdateWeight(5);
        standard.UpdateWeight(5, 0.5m);

        Console.WriteLine("\nUpdated Weight: " + standard.Weight);

        // Demonstrate Indexers
        Console.WriteLine("\n===== Indexers =====");

        center[0].PrintShipment();
        center["SH002"].PrintShipment();

        // Demonstrate RemoveShipment
        Console.WriteLine("\n===== Remove Shipment =====");

        Console.WriteLine(center.RemoveShipment("SH003"));

        center.PrintAllShipments();
    }
}