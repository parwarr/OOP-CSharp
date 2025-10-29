using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPCrashCourse
{
    public class BankAccount
    {

        public string Owner {  get; set; }

        public Guid AccountNumber { get; set; }

        public decimal Balance { get; protected set; } // private erlaubt keine wert änderung nur innerhalb der eigene klasse protected erlaubt innerhalb der klasse und inheritated klassen
         

        public BankAccount(string owner) 
        {

            this.Owner = owner;
            this.Balance = 0;
            this.AccountNumber = Guid.NewGuid();

        }

        public virtual string Deposit(decimal amount) 
            {

            if (amount <= 0) {
                return "You can not deposit $" + amount;
            }

            if (amount > 20000) {
                return "AML Deposit Limit Reached";
            }

            this.Balance += amount;
            return "Deposit completed successfully";
             }


        public string Withdraw(decimal amount)
        {

            if (amount <= 0)
            {
                return "You can not withdraw $" + amount;
            }

            if (amount > this.Balance)
            {
                return "You dont have enough Balance";
            }

            this.Balance -= amount;
            return "Withdraw completed successfully";
        }
    }
}
