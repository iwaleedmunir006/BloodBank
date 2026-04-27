using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank
{
    public class User
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string City { get; set; }
    }
}

/*
 BloodBankDatabase
    - Blood Bank 1 (Lahore)
    - Blood Bank 2 (Renala)


Login
    - Receiver (Address) -> Database to find bank of user city
    - Donor 
 */
