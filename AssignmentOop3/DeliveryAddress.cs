using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop3
{
    internal struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"Address:{this.City}-{this.Street}-{this.BuildingNumber}";
        }
    }
}
