using SmartDeliverySystem;

namespace C50_GSat_OOP03
{
    internal class Program
    {
        // Read Valid String
        static string ReadString(string message)
        {
            string value;

            while (true)
            {
                Console.Write(message);

                value = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }

                Console.WriteLine(
                    "Input cannot be empty. Try again.");
            }
        }

        // Read Positive Decimal
        static decimal ReadPositiveDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(
                    Console.ReadLine(), out value)
                    && value > 0)
                {
                    return value;
                }

                Console.WriteLine(
                    "Enter a valid number greater than zero.");
            }
        }

        // Read Non-Negative Decimal
        static decimal ReadNonNegativeDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(
                    Console.ReadLine(), out value)
                    && value >= 0)
                {
                    return value;
                }

                Console.WriteLine(
                    "Enter a valid number greater than or equal to zero.");
            }
        }

        // Read Positive Integer
        static int ReadPositiveInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(
                    Console.ReadLine(), out value)
                    && value > 0)
                {
                    return value;
                }

                Console.WriteLine(
                    "Enter a valid positive integer.");
            }
        }

        // Read Address
        static DeliveryAddress ReadAddress()
        {
            Console.WriteLine("Enter Destination Address:");

            string city = ReadString("City: ");

            string street = ReadString("Street: ");

            int buildingNumber =
                ReadPositiveInt("Building Number: ");

            return new DeliveryAddress(
                city,
                street,
                buildingNumber);
        }
        static void Main(string[] args)
        {
            #region P01 Q1
            //    Q1  Overloading, Overriding, and Binding 
            //a)  What is the difference between Method Overloading and Method Overriding?
            //- Method Overloading: Having multiple methods with the same name but different parameters in the same class.
            // -Method Overriding: A child class provides its own implementation of a method inherited from the parent class using override
            //b)  What is the difference between Static Binding and Dynamic Binding?
            //- Static Binding: The method to be executed is determined at compile time.
            //-Dynamic Binding: The method to be executed is determined at runtime depending on the actual object type.
            #endregion

            #region P01 Q2
            //Q2 Sealed Classes and Methods
            //a)  What is the purpose of the sealed keyword when applied to a class? 
            //- The sealed keyword prevents other classes from inheriting from that class.
            //b)  What is the difference between a sealed class and a sealed method?
            //- Sealed Class: Prevents inheritance from the entire class.
            // -Sealed Method: Prevents further overriding of a specific overridden method.
            //c)  Can a sealed method be overridden? Why?
            //- No, a sealed method cannot be overridden again because it prevents further overriding in derived classes.
            #endregion

            //  Create Driver
            Console.WriteLine("--- Driver Data ---");

            int driverId =
                ReadPositiveInt("Driver ID: ");

            string driverName =
                ReadString("Driver Name: ");

            string phoneNumber =
                ReadString("Phone Number: ");

            Driver driver = new Driver(
                driverId,
                driverName,
                phoneNumber);

            //  Create DeliveryCenter
            Console.WriteLine("\n--- Delivery Center ---");

            string centerName =
                ReadString("Center Name: ");

            DeliveryCenter center =
                new DeliveryCenter(centerName);

            // Assign Driver to DeliveryCenter
            center.Driver = driver;

            //  Create StandardShipment
            Console.WriteLine(
                "\n--- Standard Shipment Data ---");

            string stdCode =
                ReadString("Tracking Code: ");

            string stdDescription =
                ReadString("Description: ");

            decimal stdWeight =
                ReadPositiveDecimal("Weight: ");

            decimal stdFee =
                ReadPositiveDecimal("Delivery Fee: ");

            DeliveryAddress stdAddress = ReadAddress();

            StandardShipment standard =
                new StandardShipment(
                    stdCode,
                    stdDescription,
                    stdWeight,
                    stdFee,
                    stdAddress);

            //  Create ExpressShipment
            Console.WriteLine(
                "\n--- Express Shipment Data ---");

            string expCode =
                ReadString("Tracking Code: ");

            string expDescription =
                ReadString("Description: ");

            decimal expWeight =
                ReadPositiveDecimal("Weight: ");

            decimal expFee =
                ReadPositiveDecimal("Delivery Fee: ");

            decimal extraFee =
                ReadNonNegativeDecimal("Extra Fee: ");

            DeliveryAddress expAddress = ReadAddress();

            ExpressShipment express =
                new ExpressShipment(
                    expCode,
                    expDescription,
                    expWeight,
                    expFee,
                    expAddress,
                    extraFee);

            //  Create InternationalShipment
            Console.WriteLine(
                "\n--- International Shipment Data ---");

            string intCode =
                ReadString("Tracking Code: ");

            string intDescription =
                ReadString("Description: ");

            decimal intWeight =
                ReadPositiveDecimal("Weight: ");

            decimal intFee =
                ReadPositiveDecimal("Delivery Fee: ");

            string country =
                ReadString("Destination Country: ");

            decimal customsFee =
                ReadNonNegativeDecimal("Customs Fee: ");

            DeliveryAddress intAddress = ReadAddress();

            InternationalShipment international =
                new InternationalShipment(
                    intCode,
                    intDescription,
                    intWeight,
                    intFee,
                    intAddress,
                    country,
                    customsFee);

            // Add Shipments to DeliveryCenter
            Console.WriteLine("\n--- Adding Shipments ---");

            if (center.AddShipment(standard))
            {
                Console.WriteLine(
                    "Standard Shipment Added Successfully.");
            }

            if (center.AddShipment(express))
            {
                Console.WriteLine(
                    "Express Shipment Added Successfully.");
            }

            if (center.AddShipment(international))
            {
                Console.WriteLine(
                    "International Shipment Added Successfully.");
            }

            //  Print All Shipments
            Console.WriteLine("\n--- All Shipments ---");

            center.PrintAllShipments();

            //  DeliveryHelper
            Console.WriteLine(
                "\nPrinting Using DeliveryHelper...\n");

            DeliveryHelper.PrintShipmentDetails(standard);

            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(express);

            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(international);

            //  Demonstrate UpdateWeight Overloading
            Console.WriteLine("\n==========================================");

            Console.WriteLine("Updating Weight...");

            Console.WriteLine(
                $"Original Weight : {standard.Weight} KG");

            // First Version
            decimal newWeight =
                ReadPositiveDecimal("Enter New Weight: ");

            standard.UpdateWeight(newWeight);

            Console.WriteLine(
                $"Updated Weight : {standard.Weight} KG");

            // Second Version
            decimal packingWeight =
                ReadNonNegativeDecimal("Enter Packing Weight: ");

            standard.UpdateWeight(
                standard.Weight,
                packingWeight);

            Console.WriteLine(
                $"Updated Weight After Packing : {standard.Weight} KG");

            //  Shipment Array with Mixed Types
            Console.WriteLine("\n==========================================");

            Console.WriteLine(
                "Printing Using Shipment[]...\n");

            Shipment[] shipments =
            {
    standard,
    express,
    international
};

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();

                Console.WriteLine();
            }

            Console.WriteLine("==========================================");

            // Search Shipment using String Indexer
            Console.WriteLine(
                "\nEnter Tracking Code to Search:");

            string searchCode =
                ReadString("Tracking Code: ");

            Shipment found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine(
                    $"Found: {found.TrackingCode} - {found.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            //  Remove Shipment
            Console.WriteLine(
                "\nEnter Tracking Code to Remove:");

            string removeCode =
                ReadString("Tracking Code: ");

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine(
                    "Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            //  Print Remaining Shipments
            Console.WriteLine(
                "\n--- Remaining Shipments ---");

            center.PrintAllShipments();

            //  Demonstrate Sealed Class
            CompletedShipment completed =
                new CompletedShipment(
                    "SH004",
                    "Computer",
                    4,
                    100,
                    new DeliveryAddress(
                        "Cairo",
                        "Nasr City",
                        20));

            Console.WriteLine(
                "\n--- Sealed Class Demonstration ---");

            completed.PrintShipment();

            // CompletedShipment is sealed.
            // No class can inherit from CompletedShipment.

            //  Demonstrate Sealed Method
            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "SH005",
                    "Camera",
                    2,
                    80,
                    new DeliveryAddress(
                        "Cairo",
                        "Heliopolis",
                        10),
                    "Germany",
                    50);

            Console.WriteLine(
                "\n--- Sealed Method Demonstration ---");

            priority.GenerateCustomsReport();

            // GenerateCustomsReport() is sealed in
            // PriorityInternationalShipment.
            // Derived classes cannot override it again.


        }
    }
}
