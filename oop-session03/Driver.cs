using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class Driver
    {
            #region Attributes
            private int driverId;
            private string fullName;
            private string phoneNumber;
            #endregion

            #region ctors
            public Driver(int driverId, string fullName, string phoneNumber)
            {
                DriverId = driverId;
                FullName = fullName;
                PhoneNumber = phoneNumber;
            }
            #endregion

            #region Properties
            public int DriverId
            {
                get { return driverId; }
                set
                {
                    if (value > 0)
                    {
                        driverId = value;
                    }
                }
            }

            public string FullName
            {
                get { return fullName; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        fullName = value;
                    }
                }
            }

            public string PhoneNumber
            {
                get { return phoneNumber; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        phoneNumber = value;
                    }
                }
            }
            #endregion

            #region Methods
            public void PrintDriver()
            {
                Console.WriteLine($"Driver ID: {DriverId} | Name: {FullName} | Phone: {PhoneNumber}");
            }
            #endregion
        }
    }
