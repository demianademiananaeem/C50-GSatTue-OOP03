using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop3
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
        }
        public StandardShipment(string trackingCode, string description, double weight,
            decimal deliveryFee, DeliveryAddress destination) :
            base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
        public override void PrintShipment()
        {
            Console.WriteLine($"------Standard Shipment---------");
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"DeliveryFee: {DeliveryFee}");
            Console.WriteLine($"Address: {Destination.GetFullAddress()}");
            Console.WriteLine($"cost: {EstimatedCost}");
        }
    }
}
