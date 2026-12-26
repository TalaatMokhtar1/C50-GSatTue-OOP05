using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment09
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber, string destinationCountry, decimal customsFee, string trackingStatus = "Delivered")
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber, destinationCountry, customsFee, trackingStatus)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report -> Tracking: {TrackingCode}, Country: {DestinationCountry}, Customs Fee: {CustomsFee} EGP (Express Clearance)");
        }
    }
}
