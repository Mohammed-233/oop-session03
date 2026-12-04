using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class DeliveryCenter
    {
        #region fields
        private Shipment[] shipments = new Shipment[20];
        private int shipmentCount = 0;
        public string CenterName { get; set; }
        #endregion
        public DeliveryCenter() { }
        public DeliveryCenter(string centerName,Driver AssignedDriver)
        {
            CenterName = centerName;
            AssignedDriver = AssignedDriver;
        }
        public Driver? AssignedDriver { get; set; }
        #region indexers
        public Shipment this[int index]
        {
            get
            {
                if (shipments is not null && index >= 0 && index < shipmentCount)
                {
                    return shipments[index];
                }
                return default;
            }
            set
            {
                if (shipments is not null && index >= 0 && index < shipmentCount)
                {
                    shipments[index] = value;
                }
            }
        }
        public Shipment this[string trackingNumber]
        {
            get
            {
                if (shipments != null && trackingNumber != null)
                {
                    foreach (Shipment s in shipments)
                    {
                        if (s.TrackingCode == trackingNumber)
                        {
                            return s;
                        }
                    }
                }

                return default;
            }
        }
        #endregion
        #region methods
        public bool AddShipment(Shipment shipment)
        {
            if (shipments is not null && shipment is not null && shipmentCount < shipments.Length)
            {
                shipments[shipmentCount] = shipment;
                shipmentCount++;
                Console.WriteLine("Shipment Added Successfully.");
                return true;
            }
            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            if (shipments is not null && trackingCode != null)
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i] is not null && shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < shipmentCount - 1; j++)
                        {
                            shipments[j] = shipments[j + 1];
                        }
                        shipments[shipmentCount - 1] = null;
                        shipmentCount--;
                        return true;
                    }
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine("==================================================");

            if (shipmentCount == 0)
            {
                Console.WriteLine("No shipments found.");
                return;
            }

            for (int i = 0; i < shipmentCount; i++)
            {
                shipments[i].PrintShipment();

                if (i < shipmentCount - 1)
                {
                    Console.WriteLine("\n--------------------------------------------------\n");
                }
            }
        

    }
        #endregion
    }
}
