using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank
{
    public class Bank
    {
        // Properties
        private List<Blood> Bloods = [];
        public string City { get; set; }
        private string PhoneNumber;

        // Functionalities
        public void AddBlood(Blood blood)
        {
            Bloods.Add(blood);
        }

        public bool BloodExists(string type, int quantity)
        {
            bool typeExists = false;

            foreach (Blood blood in Bloods)
            {
                if (blood.bloodType == type)
                {
                    typeExists = true;
                }
            }

            if (typeExists == false)
            {
                return false;
            }

            int availableQuantity = 0;

            foreach (Blood blood in Bloods)
            {
                if (blood.bloodType == type)
                {
                    availableQuantity = availableQuantity + blood.quantity;
                }
            }

            if (availableQuantity >= quantity)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public Blood GetBlood(string type, int quantity)
        {
            bool bloodExists = BloodExists(type, quantity);

            if (bloodExists == false)
            {
                return null;
            }

            int collected = 0;
            
            foreach (Blood blood in Bloods)
            {
                int remaining = quantity - collected;

                if (blood.bloodType == type)
                {
                    if (blood.quantity == remaining)
                    {
                        Bloods.Remove(blood);
                        return blood;
                    }

                    if (blood.quantity > remaining)
                    {
                        int remainder = blood.quantity - remaining;

                        Blood newBlood = new Blood();
                        newBlood.quantity = quantity;
                        newBlood.bloodType = type;

                        blood.quantity = remainder;

                        return newBlood;
                    }

                    if (blood.quantity < remaining)
                    {
                        collected = collected + blood.quantity;
                        Bloods.Remove(blood);

                        Blood newBlood = new Blood();
                        newBlood.quantity = quantity;
                        newBlood.bloodType = type;

                        return newBlood;
                    }
                }
            }

            return null;
        }

        public string GetStatistics()
        {
            string str = $"City: {City}, Phone: {PhoneNumber}";
            return str;
        }

        public bool IsValidBloodType(string type)
        {
            if (type != "AB+" && type != "AB-" && type != "O+" && type != "O-")
            {
                return false; 
            }

            return true;
        }
    }
}
