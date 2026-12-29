using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serialization.Challenge_3__Classes {

    [Serializable]
    public class BankAccount {

        public string AccountNumber { get; set; }
        public string AccountHolderName { get; set; }
        public decimal Balance { get; set; }


        public bool Deposit(decimal Money) {

            this.Balance += Money;

            return true;
        }

        public bool Withdraw(decimal Money) {

            if(Money > this.Balance) {

                return false;
            }

            this.Balance -= Money;

            return true;
        }

    }
}
