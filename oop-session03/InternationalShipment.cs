using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class InternationalShipment : Shipment
    {
        #region Attributes
        private string destinationCountry;
        private decimal customsFee;
        #endregion

        #region ctors
        public InternationalShipment(string trackingCode, decimal customsFee, string destinationCountry)
            : base(trackingCode)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
        }
        #endregion

        #region Properties
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
                else
                    throw new ArgumentException("Destination country cannot be null, empty, or whitespace.");
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    throw new ArgumentException("Customs fee must be a non-negative value.");
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;
        #endregion

        #region Methods
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: ${CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"[Customs Report] Tracking: {TrackingCode} | Destination: {DestinationCountry} | Customs Fee: ${CustomsFee}");
        }
        #endregion
    }
}