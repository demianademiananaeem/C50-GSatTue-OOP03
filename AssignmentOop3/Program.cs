namespace AssignmentOop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region Part01 Q1
            /* a)
             * -Overloading:
             * It means having multiple methods with the same name 
             * but differet parameters (number or type) in the same class
             * -Overriding:
             * It mean redefining a method in a derived class that exists 
             * in the base class using the override keyword
             */
            /*b)
             *-Static Binding:
             *the method call is resolved at compile time like method overloading
             *-Dynamic Binding:
             *the method call is resolved at runtime like method overriding
             */
            #endregion

            #region Part01 Q2
            /* a)
             * It stops the inheritance chain completely.
             * b)
             * A sealed class cannot be inherited 
             * A sealed method cannot be overridden in derived  classes
             * c)
             * no, a sealed method cannot be overridden because the sealed 
             * keyword prevents further overriding in derived classes
             */
            #endregion

            #region part02 Q5
            /*Aggregation :weak relationship and Drived can live without DeliveryCenter 
             * Composition :Strong relationship and DeliveryAddress outlive its shipment.
             */
            #endregion

            #region In Main
            bool isempty = true;
            bool isLatter = true;
            bool isNumber;
            //a.Create a Driver.
            Console.WriteLine("-------Enter Details of Driver-------");
            ///-----Driver Id-------
            int Driverid;
            do
            {
                Console.Write("Enter Delvery Driver Id: ");
                isNumber = int.TryParse(Console.ReadLine(), out Driverid);
            } while (!isNumber);

            //--------Driver name---------
            string Drivername;
            do
            {
                Console.WriteLine("Enter Delvery Driver Name:");
                Drivername = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(Drivername);
                isLatter = Drivername.Any(Char.IsDigit) ? true : false;
            } while (isempty || isLatter);
            //--------Driver phone---------
            string Driverphone;
            do
            {
                Console.WriteLine("Enter Delvery Driver Phone:");
                Driverphone = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(Driverphone);
            } while (isempty);
            Driver driver=new Driver(Driverid,Drivername,Driverphone);

            ///Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();
       
            Console.WriteLine("-------Enter Details of Driver Center-------");

            string name;
            do
            {
                Console.WriteLine("Enter Delvery Center Name:");
                name = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(name);
                isLatter = name.Any(Char.IsDigit) ? true : false;
            } while (isempty || isLatter);
            center.CenterName = name;
            //Assign the Driver to the DeliveryCenter.
            center.Driver=driver;
            ///d. Create one StandardShipment.
            Console.WriteLine("Enter delaits about Standard Shipment");
            string trackingCode = EnterTrackingCode();
            string description=EnterDescription();
            double weight=Enterweight();
            decimal deliveryFee=EnterDeliveryFee();
            string city = EnterCity();
            string street=EnterStreet();
            int buildingNumber = EnterBuildingNumber();
            DeliveryAddress deliveryAddress1=new DeliveryAddress(city,street,buildingNumber);
            Shipment standard=new StandardShipment(trackingCode,description,weight,deliveryFee, deliveryAddress1);
            ///Create one ExpressShipment.
            Console.WriteLine("Enter delaits about Express Shipment");
            trackingCode= EnterTrackingCode();
            description= EnterDescription();
            weight = Enterweight();
            deliveryFee = EnterDeliveryFee();
            city = EnterCity();
            street = EnterStreet();
            buildingNumber = EnterBuildingNumber();
            DeliveryAddress deliveryAddress2 = new DeliveryAddress(city, street, buildingNumber);
            decimal extra;
            do
            {
                Console.Write("ExtraFee: ");
                isNumber = decimal.TryParse(Console.ReadLine(), out extra);
            } while (!isNumber);
            Shipment extraShipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, deliveryAddress2,extra);
            /// Create one InternationalShipment
             Console.WriteLine("Enter delaits about International Shipmentt");
            trackingCode = EnterTrackingCode();
            description = EnterDescription();
            weight = Enterweight();
            deliveryFee = EnterDeliveryFee();
            city = EnterCity();
            street = EnterStreet();
            buildingNumber = EnterBuildingNumber();
            DeliveryAddress deliveryAddress3 = new DeliveryAddress(city, street, buildingNumber);
            string destCountry;
            do
            {
                Console.Write("Destination Country: ");
                destCountry = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(destCountry);
            } while (isempty);
            decimal custFee;
            do
            {
                Console.Write("CustomsFee: ");
                isNumber = decimal.TryParse(Console.ReadLine(), out custFee);
            } while (!isNumber);
            Shipment international=new InternationalShipment(trackingCode, description, weight, deliveryFee, deliveryAddress3, destCountry, custFee);
            /// Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(extraShipment);
            center.AddShipment(international);
            ///Print all shipments using PrintAllShipments().
            center.PrintAllShipments();
            ///Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(extraShipment);
            DeliveryHelper.PrintShipmentDetails(international);
            ////Demonstrate both versions of UpdateWeight().
            Console.WriteLine("---------update Weight overload---");
            standard.UpdateWeight(20);
            standard.UpdateWeight(20, 2);
            ///Build a Shipment[] holding mixed types and print all of them in a loop.
            Console.WriteLine("------print all shipment in array mix type---- ");
            Shipment[] shipments = {standard,extraShipment,international };
            foreach (Shipment shipment in shipments) 
            {
                shipment.PrintShipment();
            }
            ////Demonstrate the sealed class and sealed method (comments or code)
            //sealed class prevents inheritance .
            //sealed method prevents further overriding .
            // I'm test that.
            #endregion

        }
        static string EnterTrackingCode()
        {
            /// -------------trackingCode---------
            bool isempty = true;
            string code;
            do
            {
                Console.Write("Tracking Code: ");
                code = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(code);
            } while (isempty);
            return code;
        }
        static string EnterDescription()
        {
            /// -------------description---------
            bool isempty = true;
            string description;
            do
            {
                Console.Write("Description: ");
                description = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(description);
            } while (isempty);
            return description;
        }
        static double Enterweight()
        {
            bool isNumber;
            /// -------------weight---------
            double weight;
            do
            {
                Console.Write("Weight: ");
                isNumber = double.TryParse(Console.ReadLine(), out weight);
            } while (!isNumber);
            return weight;
        }
        static decimal EnterDeliveryFee()
        {
            bool isNumber;
            /// -------------fee---------
            decimal fee;
            do
            {
                Console.Write("Delivery Fee: ");
                isNumber = decimal.TryParse(Console.ReadLine(), out fee);
            } while (!isNumber);
            return fee;

        }
        static string EnterCity()
        {
            bool isempty = true;
            bool isLatter = true;
            /// -------------city---------
            string city;
            do
            {
                Console.Write("City: ");
                city = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(city);
                isLatter = city.Any(Char.IsDigit) ? true : false;
            } while (isempty || isLatter);
            return city;

        }
        static string EnterStreet()
        {
            bool isempty = true;
            /// -------------street---------
            string street;
            do
            {
                Console.Write("Street: ");
                street = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(street);
            } while (isempty);
            return street;

        }
        static int EnterBuildingNumber()
        {
            bool isNumber;
            /// -------------building-----------
            int building;
            do
            {
                Console.Write("Building Number: ");
                isNumber = int.TryParse(Console.ReadLine(), out building);
            } while (!isNumber);
            return building;


        }
      
    }
}
