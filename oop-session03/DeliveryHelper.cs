using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment is not null)
            {
                shipment.PrintShipment();
            }
        }
    }
}
