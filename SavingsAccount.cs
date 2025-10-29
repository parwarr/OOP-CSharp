using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPCrashCourse
{
    public class SavingsAccount: BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount(string owner, decimal interestRate):base(owner + "(" + interestRate+"%)")
        { 
            this.InterestRate = interestRate;
        }


        public override string Deposit(decimal amount)
        {

            if (amount <= 0)
            {
                return "You can not deposit $" + amount;
            }

            if (amount > 20000)
            {
                return "AML Deposit Limit Reached";
            }

            decimal interestAmount = (this.InterestRate / 100) * amount;

            this.Balance += amount + interestAmount;
            return "Deposit completed successfully";
        }
    }
}
