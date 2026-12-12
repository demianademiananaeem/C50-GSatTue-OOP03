using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop3
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set { extraFee = value <= 0 ? 0 : value; }
        }

        public ExpressShipment(string trackingCode, string description, double weight,
            decimal deliveryFee, DeliveryAddress destination, decimal extraFee) :
            base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public override decimal EstimatedCost { get { return DeliveryFee + ((decimal)Weight * 5) + ExtraFee; } }

        public override void PrintShipment()
        {
            Console.WriteLine($"------Express Shipment---------");
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"DeliveryFee: {DeliveryFee}");
            Console.WriteLine($"Address: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"ExtraFee: {ExtraFee}");
        }
    }
}
