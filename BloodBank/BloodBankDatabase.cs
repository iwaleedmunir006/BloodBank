using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank
{
    internal class BloodBankDatabase
    {
        private List<Bank> bloodBanks = [];

        public Bank GetBloodBank(string city)
        {
            foreach (Bank bank in bloodBanks)
            {
                if (bank.City == city)
                {
                    return bank;
                }
            }

            return null;
        }
    }
}
