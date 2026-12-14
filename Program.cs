using System.Diagnostics.Contracts;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1

            #region Q1
            //  a) What is Abstraction in Object - Oriented Programming ?
            // Abstraction is the process of hiding implementation details and showing only the essential features of an object.

            //  b) Why is abstraction considered one of the four pillars of OOP ?
            // Because it reduces complexity, hides unnecessary details, and makes code easier to maintain and reuse.
            #endregion

            #region Q2
            //  a) What is the difference between an Abstract Class and an Interface ?
            //-Abstract Class: A class that cannot be instantiated and can contain implemented and abstract methods, properties, and fields.
            //- Interface: Defines a contract that classes must implement.A class can implement multiple interfaces.

            // b) When would you choose an Interface instead of an Abstract Class?
            //When different classes need to share the same behavior contract without sharing a common parent class.

            #endregion


            #endregion

            #region part 2


                Smart_Delivery.Driver driver =
                    new Smart_Delivery.Driver(1, "Ahmed Mohamed", "01000000000");

                Smart_Delivery.DeliveryCenter center =
                    new Smart_Delivery.DeliveryCenter();

                center.CenterName = "Main Delivery Center";
                center.Driver = driver;

                Smart_Delivery.DeliveryAddress address1 =
                    new Smart_Delivery.DeliveryAddress("Cairo", "Nasr Street", 10);

                Smart_Delivery.DeliveryAddress address2 =
                    new Smart_Delivery.DeliveryAddress("Giza", "Pyramids Street", 20);

                Smart_Delivery.DeliveryAddress address3 =
                    new Smart_Delivery.DeliveryAddress("Berlin", "Main Street", 30);


                // a. Create one StandardShipment.

                Smart_Delivery.StandardShipment standard =
                    new Smart_Delivery.StandardShipment( "SH001", "Laptop", 5m, 70m, address1);

                    


                // b. Create one ExpressShipment.

                Smart_Delivery.ExpressShipment express =
                    new Smart_Delivery.ExpressShipment("SH002", "Mobile Phone", 4m, 50m, address2, 30m);
                        
                    


                // c. Create one InternationalShipment.

                Smart_Delivery.InternationalShipment international =
                    new Smart_Delivery.InternationalShipment( "SH003", "Documents", 10m, 50m,address3, "Germany", 160m);
                       
                   
                // d. Add all shipments to the DeliveryCenter.

                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);


                // e. Print all shipment details.

                Console.WriteLine("========== Shipment Details ==========");

                center.PrintAllShipments();


                // f. Print tracking status of every shipment.

                Console.WriteLine("\n========== Tracking Statuses ==========");

                center.PrintTrackingStatuses();


                // g. Print insurance cost of every shipment.

                Console.WriteLine("\n========== Insurance Costs ==========");

                Smart_Delivery.DeliveryReport.PrintInsurance(standard);
                Smart_Delivery.DeliveryReport.PrintInsurance(express);
                Smart_Delivery.DeliveryReport.PrintInsurance(international);


                // h. Store shipment objects in ITrackable[] and print statuses.

                Smart_Delivery.ITrackable[] trackableShipments =
                {
                standard,
                express,
                international
            };

                Console.WriteLine("\n========== ITrackable Array ==========");

                foreach (Smart_Delivery.ITrackable shipment in trackableShipments)
                {
                    Smart_Delivery.DeliveryReport.PrintShipment(shipment);
                }


                // i. Store shipment objects in IInsurable[] and print insurance values.

                Smart_Delivery.IInsurable[] insurableShipments =
                {
                standard,
                express,
                international
            };

                Console.WriteLine("\n========== IInsurable Array ==========");

                foreach (Smart_Delivery.IInsurable shipment in insurableShipments)
                {
                    Smart_Delivery.DeliveryReport.PrintInsurance(shipment);
                }

                Console.ReadKey();
            }
        }
    }
            #endregion

