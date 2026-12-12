using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop3
{
    internal class DeliveryCenter
    {
        private string centerName;
        public string CenterName { get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) centerName = value;
                else centerName = "NoExisting";
            } }
        public Driver Driver { get; set; }
        private Shipment[] shipments;
        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length) return shipments[index];
                return default;
            }
            set { shipments[index] = value; }
        }

        public Shipment this[string trackingcode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode.Equals(trackingcode, StringComparison.OrdinalIgnoreCase))
                        return shipments[i];
                }
                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingcode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode.Equals(trackingcode, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[shipments.Length - 1] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine("--- All Shipments ---");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                    shipments[i].PrintShipment();
            }
        }
    }
}
