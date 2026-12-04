namespace oop_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            #region 1  Overloading, Overriding, and Binding
            //a)  What is the difference between Method Overloading and Method Overriding? 
            ///Method Overloading defines multiple methods with the same name but different parameters within the same class, whereas Method Overriding redefines a parent class method with the exact same signature inside a child class.
            /// The overloading Must be different (different number, data type, or order of parameters) and Compile-time (Static) polymorphism.
            /// The overriding Must be identical (same name, parameter types, and order) and it is Runtime (Dynamic) polymorphism.
            //b)  What is the difference between Static Binding and Dynamic Binding? 
            ///Static Binding (early binding) links a method call to its method body at compile time based on the reference type, whereas Dynamic Binding (late binding) resolves the method call at runtime based on the actual object's type.

            #endregion
            #region  Sealed Classes and Methods 
            //a)  What is the purpose of the sealed keyword when applied to a class? 
            ///A sealed class is a class that cannot be inherited. It stops the inheritance chain completely.
            ///Prevents unsafe overrides. No one can change how your class behaves through inheritance.
            //b)  What is the difference between a sealed class and a sealed method?
            ///A sealed class prevents any class from inheriting from it entirely
            /// whereas a sealed method prevents further derived classes from overriding a specific inherited method while still allowing the class itself to be subclassed.
            //c)  Can a sealed method be overridden? Why? 
            ///No, a sealed method cannot be overridden by any further derived classes.
            ///Because the primary purpose of the sealed keyword is to stop the inheritance and overriding chain at that exact point.

            #endregion
            #endregion
            #region part2
            Driver driver = new Driver(101, "Ahmed Hassan", "01012345678");

            DeliveryCenter center = new DeliveryCenter("Alexandria Main Hub", driver);

            StandardShipment standardShipment = new StandardShipment(
                "STD-1001",
                "Books and Stationery",
                2.5m,
                50m,
                new DeliveryAddress("El Horreya Rd", "Alexandria", 15)
            );

            ExpressShipment expressShipment = new ExpressShipment(
                "EXP-2002",
                "Laptop Electronics",
                3.2m,
                100m,
                new DeliveryAddress("Tahrir St", "Cairo", 42),
                75m
            );

            InternationalShipment internationalShipment = new InternationalShipment(
                "INT-3003",
                "Medical Equipment",
                5.0m,
                200m,
                new DeliveryAddress("King Fahd Rd", "Riyadh", 88),
                150m,
                "Saudi Arabia"
            );

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            Console.WriteLine();

            center.PrintAllShipments();

            Console.WriteLine("\n================ DeliveryHelper ================\n");

            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("--------------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("--------------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(internationalShipment);

            Console.WriteLine("\n================ UpdateWeight Overloading ================\n");

            Console.WriteLine($"Weight before update: {standardShipment.Weight}");
            standardShipment.UpdateWeight(4.0m);
            Console.WriteLine($"Weight after UpdateWeight(4.0): {standardShipment.Weight}");

            standardShipment.UpdateWeight(4.0m, 0.5m);
            Console.WriteLine($"Weight after UpdateWeight(4.0, 0.5): {standardShipment.Weight}");

            Console.WriteLine("\n================ Mixed Shipment[] Array ================\n");

            Shipment[] mixedShipments = new Shipment[]
            {
                standardShipment,
                expressShipment,
                internationalShipment,
                new CompletedShipment("CMP-4004", "Delivered Documents", 1.0m, 40m, new DeliveryAddress("Smouha", "Alexandria", 10), DateTime.Now),
                new PriorityInternationalShipment("PINT-5005", "Urgent Legal Docs", 1.5m, 250m, new DeliveryAddress("Sheikh Zayed Rd", "Dubai", 99), 180m, "UAE")
            };

            foreach (Shipment s in mixedShipments)
            {
                s.PrintShipment();
                Console.WriteLine("--------------------------------------------------");
            }

            Console.WriteLine("\n================ Sealed Class & Sealed Method ================\n");

            CompletedShipment completed = new CompletedShipment("CMP-6006", DateTime.Today);
            completed.PrintShipment();

            Console.WriteLine("--------------------------------------------------");

            PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment("PINT-7007", 200m, "Germany");
            priorityIntl.GenerateCustomsReport();
            #endregion
        }
    }
}
