using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        #region ctors
        public PriorityInternationalShipment(string trackingCode, decimal customsFee, string destinationCountry)
            : base(trackingCode, customsFee, destinationCountry)
        {
        }

        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry)
            : base(trackingCode, description, weight, deliveryFee, destination, customsFee, destinationCountry)
        {
        }
        #endregion

        #region Methods
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY CUSTOMS REPORT] Tracking: {TrackingCode} | Destination: {DestinationCountry} | Priority Customs Fee: ${CustomsFee}");
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("Priority Handling: Enabled (Fast-Track Customs)");
        }
        #endregion
    }
}