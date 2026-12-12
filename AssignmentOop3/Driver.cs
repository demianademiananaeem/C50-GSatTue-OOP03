using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop3
{
    internal class Driver
    {
        private int driverId;
        private string driverName;
        private string driverPhone;
        public int DriverId { get{ return driverId; } }
        public string DriverName { get { return driverName; }
            set {
                if (!string.IsNullOrWhiteSpace(value)) driverName = value;
                else driverName = "NoExisting";
            } }
        public string DriverPhone { get { return driverPhone; }
            set {
                if (!string.IsNullOrWhiteSpace(value)) driverPhone = value;
                else driverPhone = "NoExisting";
            } }
        public Driver(int Id,string name,string phone)
        {
            driverId = Id;
            driverName = name;
            driverPhone = phone;
        }
    }
}
