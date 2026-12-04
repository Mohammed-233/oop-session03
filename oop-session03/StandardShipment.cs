using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.City}, {Destination.Street}, Building No. {Destination.BuildingNumber}");
            Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
        }
    }
}
