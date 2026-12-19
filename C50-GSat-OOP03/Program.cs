using System.Globalization;

namespace C50_GSat_OOP03
{
    internal class Program
    {
        private const string DoubleLine = "==========================================";

        // ==================== Part 02 - Question 10 ====================
        // 10 Main() Checklist
        // a. Create a Driver.
        // b. Create a DeliveryCenter.
        // c. Assign the Driver to the DeliveryCenter.
        // d. Create one StandardShipment.
        // e. Create one ExpressShipment.
        // f. Create one InternationalShipment.
        // g. Add all shipments to the DeliveryCenter.
        // h. Print all shipments using PrintAllShipments().
        // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
        // j. Demonstrate both versions of UpdateWeight().
        // k. Build a Shipment[] holding mixed types and print all of them in a loop.
        // l. Demonstrate the sealed class and sealed method (comments or code).

        // Solution:
        static void Main(string[] args)
        {
            // Use '.' as the decimal separator on every machine.
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // a) Create a Driver. It is created on its own (aggregation).
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            // b) Create a DeliveryCenter.
            DeliveryCenter center = new DeliveryCenter();

            // c) Assign the Driver to the DeliveryCenter.
            center.Driver = driver;

            // d) Create one StandardShipment.
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));

            // e) Create one ExpressShipment.
            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Alexandria", "Corniche Road", 7), 30);

            // f) Create one InternationalShipment.
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Hauptstrasse", 10), "Germany", 100);

            // g) Add all shipments to the DeliveryCenter.
            // Each child object is also a Shipment, so it can be passed as a Shipment.
            AddToCenter(center, standard);
            AddToCenter(center, express);
            AddToCenter(center, international);

            // h) Print all shipments using PrintAllShipments().
            PrintHeader("Delivery Center");
            Console.WriteLine();
            Console.WriteLine($"Driver : {center.Driver?.FullName ?? "Not assigned"}");
            Console.WriteLine();
            center.PrintAllShipments();
            Console.WriteLine(DoubleLine);
            Console.WriteLine();

            // i) Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine();
            Console.WriteLine("Standard Shipment Printed Successfully.");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();
            Console.WriteLine("Express Shipment Printed Successfully.");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine();
            Console.WriteLine("International Shipment Printed Successfully.");
            Console.WriteLine();
            Console.WriteLine(DoubleLine);
            Console.WriteLine();

            // j) Demonstrate both versions of UpdateWeight().
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            Console.WriteLine();

            // Version 1: only the new weight.
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            Console.WriteLine();

            // Version 2: the new weight plus the extra packing weight (5 + 0.5).
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine();
            Console.WriteLine(DoubleLine);
            Console.WriteLine();

            // k) Build a Shipment[] holding mixed types and print all of them in a loop.
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine();

            Shipment[] shipments = { standard, express, international };

            foreach (Shipment shipment in shipments)
            {
                // The declared type is Shipment, but the override of the real object runs.
                shipment.PrintShipment();
                Console.WriteLine();
            }

            Console.WriteLine(DoubleLine);
            Console.WriteLine();

            // l) Demonstrate the sealed class and sealed method.
            Console.WriteLine("Sealed Class and Sealed Method...");
            Console.WriteLine();

            // Sealed class: CompletedShipment works like any other Shipment,
            // but no class can inherit from it.
            CompletedShipment completed = new CompletedShipment(
                "SH004", "Book", 1.5m, 40, new DeliveryAddress("Giza", "Pyramids Road", 3));
            DeliveryHelper.PrintShipmentDetails(completed);
            Console.WriteLine();

            // This code would NOT compile because CompletedShipment is sealed:
            // public class ArchivedShipment : CompletedShipment { }
            // Error CS0509: cannot derive from sealed type 'CompletedShipment'

            // Sealed method: the variables have the type InternationalShipment,
            // and the real object decides which GenerateCustomsReport() runs.
            InternationalShipment normalCustoms = international;
            InternationalShipment priorityCustoms = new PriorityInternationalShipment(
                "SH005", "Camera", 1, 90, new DeliveryAddress("Paris", "Rue de Rivoli", 12), "France", 60);

            normalCustoms.GenerateCustomsReport();
            Console.WriteLine();
            priorityCustoms.GenerateCustomsReport();
            Console.WriteLine();

            // This code would NOT compile because the method is sealed in PriorityInternationalShipment:
            // public class SuperPriorityShipment : PriorityInternationalShipment
            // {
            //     public override void GenerateCustomsReport() { }
            // }
            // Error CS0239: cannot override inherited member because it is sealed

            Console.WriteLine(DoubleLine);
        }

        // Prints a message only when the center is full, so the normal output stays clean.
        static void AddToCenter(DeliveryCenter center, Shipment shipment)
        {
            if (!center.AddShipment(shipment))
                Console.WriteLine("Delivery center is full.");
        }

        static void PrintHeader(string title)
        {
            Console.WriteLine(DoubleLine);
            Console.WriteLine(title);
            Console.WriteLine(DoubleLine);
        }
    }
}
