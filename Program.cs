namespace OOPCrashCourse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<BankAccount> BankAccounts = new List<BankAccount>();

            BankAccount account1 = new BankAccount("Parwar");
            
            account1.Deposit(10000);

            Console.WriteLine(account1.Balance + " " + account1.AccountNumber);

            SavingsAccount savingAccount = new SavingsAccount("Saving Parwar", 3);

            savingAccount.Deposit(100);

            BankAccounts.Add(savingAccount);
            BankAccounts.Add(account1);

            BankAccounts.ForEach(a =>
    Console.WriteLine($"{a.GetType().Name} | {a.AccountNumber} | {a.Owner} | {a.Balance:C}"));
             
        }
    }
}
