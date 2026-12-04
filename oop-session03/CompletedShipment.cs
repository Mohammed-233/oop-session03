using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal sealed class CompletedShipment:Shipment
    {
        #region Attributes
        private DateTime deliveryDate;
        #endregion

        #region ctors
        public CompletedShipment(string trackingCode, DateTime deliveryDate) : base(trackingCode)
        {
            DeliveryDate = deliveryDate;
        }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, DateTime deliveryDate) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DeliveryDate = deliveryDate;
        }
        #endregion

        #region Properties
        public DateTime DeliveryDate
        {
            get { return deliveryDate; }
            set { deliveryDate = value; }
        }
        #endregion

        #region Methods
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Status: Completed | Delivered On: {DeliveryDate:yyyy-MM-dd}");
        }
        #endregion

    }
}
