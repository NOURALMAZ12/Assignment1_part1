using System;

// =====================================================================
// OOP 01 - Smart Delivery Management System
// =====================================================================

// =====================================================================
// Part 01 : Theoretical Questions
// =====================================================================

// ---------------------- Question 1 ----------------------
// public struct DeliveryAddress { public string City; public string Street; }
// public class Customer { public string Name; }
//
// a) What happens when a DeliveryAddress variable is copied into another variable
//    and the copy is modified?
// Answer: DeliveryAddress is a struct, so it is a VALUE type. Assigning it to another
// variable copies all of its data, so the two variables are completely independent.
// Modifying the copy changes only the copy, the original stays the same.
//
// b) What happens when a Customer variable is copied into another variable
//    and one variable modifies the object?
// Answer: Customer is a class, so it is a REFERENCE type. Assigning it to another
// variable copies only the REFERENCE (the address), not the object. Both variables
// point to the same single object in memory, so a modification made through one
// variable is visible through the other one.

// ---------------------- Question 2 ----------------------
// public struct Shipment { public string Description; public double Weight; public decimal DeliveryFee; }
//
// a) Identify at least three problems with this design from an encapsulation perspective.
// Answer:
//   1. All fields are public, so any code can change the data directly, with no control.
//   2. No validation: Weight or DeliveryFee can be set to 0 or a negative number,
//      and Description can be null, empty or whitespace.
//   3. No way to make a value read-only (for example a tracking code) or to restrict who
//      can change it (for example DeliveryFee should be changed only by the shipment itself).
//   4. The internal representation is exposed, so changing it later (renaming a field,
//      changing its type) breaks every piece of code that uses it.
//   5. Calculated values (like the estimated cost) can't be exposed safely, and
//      the object can end up in an inconsistent or invalid state.
//
// b) How can private fields and public properties improve this design?
// Answer: Private fields hide the data, so it can only be reached through the properties.
// Properties let us:
//   - validate the value in the setter and reject invalid data;
//   - make a property read-only, or give it a private setter;
//   - compute values on demand (like EstimatedCost) instead of storing them;
//   - change the internal implementation later without breaking the code that uses the class.

// =====================================================================
// Part 02 : Practical
// =====================================================================

// ---------- 1. DeliveryAddress struct ----------
public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    // A constructor that initializes all fields
    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    // Returns the complete address as one string
    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}

// ---------- 2 + 3 + 4. Shipment struct ----------
public struct Shipment
{
    // Private fields
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;

    // TrackingCode: read-only from outside the struct
    public string TrackingCode
    {
        get { return trackingCode; }
    }

    // Description: read/write with validation (invalid value => keep previous valid value)
    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                description = value;
            }
        }
    }

    // Weight: read/write with validation (must be > 0)
    public double Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
            {
                weight = value;
            }
        }
    }

    // DeliveryFee: public getter, private setter (must be > 0)
    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;
            }
        }
    }

    // Destination: public read/write
    public DeliveryAddress Destination { get; set; }

    // EstimatedCost: calculated when requested, NOT stored in a field
    public decimal EstimatedCost
    {
        get { return DeliveryFee + (decimal)Weight * 5; }
    }

    // ----- Constructor overloading -----

    // First constructor: only trackingCode, the rest are default values
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    // Second constructor: all values
    public Shipment(string trackingCode, string description, double weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        // 1) Start from valid default values, so the object is ALWAYS valid
        this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
        this.description = "Unknown";
        this.weight = 1;
        this.deliveryFee = 50;
        Destination = destination;

        // 2) Apply the provided values through the properties (validation runs here,
        //    an invalid value keeps the default one)
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
    }

    // ----- Methods -----

    // Updates the fee only when newFee is greater than 0
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    // Prints all shipment information, including the estimated cost
    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}

// ---------- 5. DeliveryCenter struct ----------
public struct DeliveryCenter
{
    // Stores up to 10 shipments
    private Shipment[] shipments;

    // Parameterless constructor for structs (C# 10 / .NET 6 or later)
    public DeliveryCenter()
    {
        shipments = new Shipment[10];
    }

    // Integer indexer
    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= shipments.Length)
            {
                return default;      // invalid index => default
            }
            return shipments[index];
        }
        set
        {
            if (index < 0 || index >= shipments.Length)
            {
                return;              // invalid index => do nothing
            }
            shipments[index] = value;
        }
    }

    // String indexer: search by tracking code (read-only)
    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment s in shipments)
            {
                if (s.TrackingCode == trackingCode)
                {
                    return s;        // first shipment with the matching tracking code
                }
            }
            return default;          // not found => default
        }
    }

    // Adds the shipment to the first available position
    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            // An empty slot is a default Shipment, its TrackingCode is null
            if (shipments[i].TrackingCode == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;                // the delivery center is full
    }
}

class Program
{
    // ----- Small helpers to read valid input from the user -----
    static string ReadText(string prompt)
    {
        string? input;
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(input));
        return input.Trim();
    }

    static double ReadDouble(string prompt)
    {
        double value;
        Console.Write(prompt);
        while (!double.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Invalid number, try again: ");
        }
        return value;
    }

    static decimal ReadDecimal(string prompt)
    {
        decimal value;
        Console.Write(prompt);
        while (!decimal.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Invalid number, try again: ");
        }
        return value;
    }

    static int ReadInt(string prompt)
    {
        int value;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Invalid number, try again: ");
        }
        return value;
    }

    // ---------- 6. Main ----------
    static void Main()
    {
        // a. Create a DeliveryCenter
        DeliveryCenter center = new DeliveryCenter();

        // b + c. Read data for three shipments, create each one and add it to the center
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Enter Shipment {i} Data");
            string code = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            double weight = ReadDouble("Weight: ");
            decimal fee = ReadDecimal("Delivery Fee: ");
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int building = ReadInt("Building Number: ");

            Shipment shipment = new Shipment(code, description, weight, fee,
                                             new DeliveryAddress(city, street, building));

            if (center.AddShipment(shipment))
            {
                Console.WriteLine();
                Console.WriteLine("Shipment added successfully.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Delivery center is full.");
            }
            Console.WriteLine();
        }

        // d. Print the three shipments using the integer indexer
        Console.WriteLine("--- All Shipments ---");
        for (int i = 0; i < 3; i++)
        {
            center[i].PrintShipment();
            Console.WriteLine();
        }

        // e. Ask the user to enter a tracking code
        Console.Write("Enter a tracking code to search: ");
        string searchCode = Console.ReadLine() ?? "";

        // f. Search using the string indexer
        Shipment found = center[searchCode];

        // g. Print the shipment if found, otherwise "Shipment not found."
        if (found.TrackingCode != null)
        {
            Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }
        Console.WriteLine();

        // h. Demonstrate the DeliveryAddress struct copy behavior
        Console.WriteLine("--- Struct Copy Test ---");
        DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress copy = original;          // a COPY of the values is made
        copy.Street = "Makram Ebeid Street";      // modify the copy only
        copy.BuildingNumber = 20;

        Console.WriteLine($"Original Address: {original.GetFullAddress()}");   // 15 Tahrir Street, Cairo
        Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");         // 20 Makram Ebeid Street, Cairo
    }
}

