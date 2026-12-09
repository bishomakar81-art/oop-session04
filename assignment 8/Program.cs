

//a) What is Abstraction in Object-Oriented Programming?

//Abstraction is the process of hiding implementation details and showing only the essential features of an object.

//b) Why is abstraction considered one of the four pillars of OOP?

//Because it reduces complexity, hides unnecessary details, improves code maintainability, and allows users to focus on essential functionality.
//Q2. Abstract Classes vs. Interfaces
//a) What is the difference between an Abstract Class and an Interface?
//Abstract Class	Interface
//Can contain implemented and abstract methods.Defines a contract for classes.
//Can contain fields and constructors.	Cannot contain instance fields or constructors.
//A class can inherit from one abstract class.	A class can implement multiple interfaces.
//Uses abstract class.	Uses interface.

//b) When would you choose an Interface instead of an Abstract Class?

//I would choose an Interface when different classes need to implement the same behavior, especially when they are not related through inheritance or when multiple contracts are required.

//c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

//No, C# does not support inheriting from multiple classes.

//Yes, a class can implement multiple interfaces.






using System;


class Program
    {
        static void Main()
        {
            // Step 1: Create Addresses

            DeliveryAddress address1 =
                new DeliveryAddress("Alexandria", "Smouha", 10);

            DeliveryAddress address2 =
                new DeliveryAddress("Alexandria", "Miami", 20);

            DeliveryAddress address3 =
                new DeliveryAddress("Berlin", "Main Street", 30);


            // Step 2: Create Shipments

            StandardShipment s1 = new StandardShipment(
                "SH001", "Laptop", 9, 50, address1);

            ExpressShipment s2 = new ExpressShipment(
                "SH002", "Mobile", 4, 50, 30, address2);

            InternationalShipment s3 = new InternationalShipment(
                "SH003", "Package", 10, 50,
                "Germany", 160, address3);


            // Step 3: Create Delivery Center

            DeliveryCenter center = new DeliveryCenter();

            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);


            // Step 4: Print All Shipments

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            center.PrintAllShipments();


            // Step 5: Print Tracking Status

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            center.PrintTrackingStatuses();


            // Step 6: Print Insurance

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");

            DeliveryReport.PrintInsurance(s1);
            DeliveryReport.PrintInsurance(s2);
            DeliveryReport.PrintInsurance(s3);


            // Step 7: ITrackable Array

            Console.WriteLine("\n==========================================");
            Console.WriteLine("ITrackable Polymorphism");
            Console.WriteLine("==========================================");

            ITrackable[] trackableShipments =
            {
            s1, s2, s3
        };

            foreach (ITrackable t in trackableShipments)
            {
                Console.WriteLine(t.GetTrackingStatus());
            }


            // Step 8: IInsurable Array

            Console.WriteLine("\n==========================================");
            Console.WriteLine("IInsurable Polymorphism");
            Console.WriteLine("==========================================");

            Iinsurable[] insurableShipments =
            {
            s1, s2, s3
        };

            foreach (Iinsurable item in insurableShipments)
            {
                Console.WriteLine(
                    item.CAlculateInsurance() + " EGP");
            }

            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");
        }
    }


public interface ITrackable
{
    string  GetTrackingStatus();
}

public interface Iinsurable
{
    decimal CAlculateInsurance();
}

public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return Street + ", Building " + BuildingNumber + ", " + City;
    }
}

public abstract class Shipment
{
    public string TrackingCode { get; private set; }
    public string Description { get; set; }
    public decimal Weight { get; set; }
    public decimal DeliveryFee { get; private set; }
    public DeliveryAddress Destination { get; set; }

    public abstract decimal EstimatedCost { get; }

    public Shipment(string trackingCode)
    {
        TrackingCode = string.IsNullOrWhiteSpace(trackingCode)
            ? "UNKNOWN" : trackingCode;

        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;

        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }

    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        TrackingCode = string.IsNullOrWhiteSpace(trackingCode)
            ? "UNKNOWN" : trackingCode;

        Description = string.IsNullOrWhiteSpace(description)
            ? "Unknown" : description;

        Weight = weight > 0 ? weight : 1;

        DeliveryFee = deliveryFee > 0 ? deliveryFee : 50;

        Destination = destination;
    }

    public void UpdateWeight(double weight)
    {
        if (weight > 0)
            Weight = (decimal)weight;
    }

    public void UpdateWeight(double weight, double extraWeight)
    {
        if (weight > 0 && extraWeight >= 0)
            Weight = (decimal)(weight + extraWeight);
    }

    public void UpdateDeliveryFee(decimal fee)
    {
        if (fee > 0)
            DeliveryFee = fee;
    }

    public abstract void PrintShipment();

    
}

public class StandardShipment : Shipment, ITrackable, Iinsurable
{
    public StandardShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress address)
        : base(code, description, weight, fee, address)
    {
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }

    public string GetTrackingStatus()
    {
        return "Shipment " + TrackingCode + " is Ready.";
    }

    public decimal CAlculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }

    
}
public class ExpressShipment : Shipment, ITrackable, Iinsurable
{
    public decimal ExtraFee { get; set; }

    public ExpressShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        decimal extraFee,
        DeliveryAddress address)
        : base(code, description, weight, fee, address)
    {
        ExtraFee = extraFee >= 0 ? extraFee : 0;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + ExtraFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }

    public string GetTrackingStatus()
    {
        return "Shipment " + TrackingCode + " is Out for Delivery.";
    }

    public decimal CAlculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }

   
}
public class InternationalShipment : Shipment, ITrackable, Iinsurable
{
    public string DestinationCountry { get; set; }
    public decimal CustomsFee { get; set; }

    public InternationalShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        string country,
        decimal customsFee,
        DeliveryAddress address)
        : base(code, description, weight, fee, address)
    {
        DestinationCountry = string.IsNullOrWhiteSpace(country)
            ? "Unknown" : country;

        CustomsFee = customsFee >= 0 ? customsFee : 0;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + CustomsFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine("Tracking Code       : " + TrackingCode);
        Console.WriteLine("Destination Country : " + DestinationCountry);
        Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
    }

    public string GetTrackingStatus()
    {
        return "Shipment " + TrackingCode + " has been Delivered.";
    }

    public decimal CAlculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }

  
}

public class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public static void PrintInsurance(Iinsurable shipment)
    {
        Console.WriteLine("Insurance Cost: "
            + shipment.CAlculateInsurance() + " EGP");
    }
}

public class DeliveryCenter
{
    private Shipment[] shipments = new Shipment[20];

    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
                return shipments[index];

            return null;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment s in shipments)
            {
                if (s != null && s.TrackingCode == trackingCode)
                    return s;
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null &&
                shipments[i].TrackingCode == trackingCode)
            {
                for (int j = i; j < shipments.Length - 1; j++)
                {
                    shipments[j] = shipments[j + 1];
                }

                shipments[shipments.Length - 1] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        foreach (Shipment s in shipments)
        {
            if (s != null)
            {
                s.PrintShipment();
                Console.WriteLine("------------------------------------------");
            }
        }
    }

    public void PrintTrackingStatuses()
    {
        foreach (Shipment s in shipments)
        {
            if (s != null)
            {
                DeliveryReport.PrintShipment((ITrackable)s);
            }
        }
    }
}


