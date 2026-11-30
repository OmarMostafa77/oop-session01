/*
 Theoretical Questions

Q1 a) DeliveryAddress is a struct (value type), so copying it makes a new
   separate copy. Changing the copy does not change the original.

Q1 b) Customer is a class (reference type), so copying it only copies the
   reference. Both variables point to the same object, so changing it from
   one variable changes it for the other too.

Q2 a) Problems with this design:
   1. All fields are public, so anyone can put wrong values (like negative weight).
   2. No validation at all.
   3. The data is not protected (for example the tracking code can be changed anytime).

Q2 b) Private fields hide the data, and public properties control how to read
   and change it. So we can add validation, make a property read-only, and
   calculate values like EstimatedCost.
*/


using SmartDeliverySystem;

DeliveryCenter center = new DeliveryCenter();

for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"Enter Shipment {i} Data");

    Console.Write("Tracking Code: ");
    string code = Console.ReadLine() ?? "";

    Console.Write("Description: ");
    string description = Console.ReadLine() ?? "";

    double weight = ReadDouble("Weight: ");
    decimal fee = ReadDecimal("Delivery Fee: ");

    Console.Write("City: ");
    string city = Console.ReadLine() ?? "";

    Console.Write("Street: ");
    string street = Console.ReadLine() ?? "";

    int building = ReadInt("Building Number: ");

    DeliveryAddress address = new DeliveryAddress(city, street, building);
    Shipment shipment = new Shipment(code, description, weight, fee, address);

    if (center.AddShipment(shipment))
        Console.WriteLine("\nShipment added successfully.\n");
    else
        Console.WriteLine("\nDelivery center is full.\n");
}

Console.WriteLine("--- All Shipments ---");
for (int i = 0; i < 3; i++)
{
    center[i].PrintShipment();
    Console.WriteLine();
}

Console.Write("Enter a tracking code to search: ");
string searchCode = Console.ReadLine() ?? "";

Shipment found = center[searchCode];
if (found.TrackingCode != null)
    Console.WriteLine($"Shipment Found: {found.TrackingCode} - {found.Description}");
else
    Console.WriteLine("Shipment not found");

Console.WriteLine("\n--- Struct Copy Test ---");
DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
DeliveryAddress copy = original;
copy.Street = "Makram Ebeid Street";
copy.BuildingNumber = 20;

Console.WriteLine($"Original Address: {original.GetFullAddress()}");
Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");

static double ReadDouble(string message)
{
    double value;
    Console.Write(message);
    while (!double.TryParse(Console.ReadLine(), out value))
        Console.Write("Invalid number, try again: ");
    return value;
}

static decimal ReadDecimal(string message)
{
    decimal value;
    Console.Write(message);
    while (!decimal.TryParse(Console.ReadLine(), out value))
        Console.Write("Invalid number, try again: ");
    return value;
}

static int ReadInt(string message)
{
    int value;
    Console.Write(message);
    while (!int.TryParse(Console.ReadLine(), out value))
        Console.Write("Invalid number, try again: ");
    return value;
}