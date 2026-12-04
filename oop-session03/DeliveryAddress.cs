using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal struct DeliveryAddress
    {
        #region Attributes
        private string? city;
        private string? street;
        private int buildingNumber;
        #endregion

        #region Probreties
        public string City
        {
            get
            {
                if (city is not null && city != string.Empty)
                {
                    return city;
                }
                else
                {
                    throw new NullReferenceException("City cannot be null or empty.");
                }
            }
            set
            {
                if (value is not null)
                {
                    city = value;
                }
            }
        }

        public string Street
        {
            get
            {
                if (street is not null && street != string.Empty)
                {
                    return street;
                }
                else
                {
                    throw new NullReferenceException("Street cannot be null or empty.");
                }
            }
            set
            {
                if (value is not null)
                {
                    street = value;
                }
            }
        }

        public int BuildingNumber
        {
            get
            {

                if (buildingNumber > 0)
                {
                    return buildingNumber;
                }
                else
                {
                    return -1;
                }

            }
            set
            {
                if (value > 0)
                {
                    buildingNumber = value;
                }

            }
        }

        #endregion


        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }


        public string FullAddress()
        {
            return $"{buildingNumber}, {street}, {city}";
        }

    }
}
