using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop3
{
    internal class Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) description = value;
                else description = "Unknown";
            }
        }
        public double Weight
        {
            get { return weight; }
            set { if (value > 0) weight = value; }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set { if (value >= 0) deliveryFee = value; }
        }
        public DeliveryAddress Destination { get; set; }
        public virtual decimal EstimatedCost { get { return DeliveryFee + ((decimal)Weight * 5); } }

        public Shipment(string trackingCode)
        {
            this.trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "1A";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Cairo", "Unknown", 0);
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "1A";
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public bool UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight > 0&& extraPackingWeight>0)
            {
                Weight = newWeight + extraPackingWeight;
                return true;
            }
            return false;
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"------Base Shipment---------");
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"DeliveryFee: {DeliveryFee}");
            Console.WriteLine($"Address: {Destination.GetFullAddress()}");
            Console.WriteLine($"cost: {EstimatedCost}");
        }

    }
}
