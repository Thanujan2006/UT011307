using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class BankAccount
    {

        public string AccountHolderName;
        public int AccountNumber;
        public decimal AccountBalance;
        public decimal Bal;
        public decimal dep;


        public BankAccount(string accountHolderName, int accountNumber, decimal accountBalance, decimal balance, decimal deposit)
        {
            AccountHolderName = accountHolderName;
            AccountNumber = accountNumber;
            AccountBalance = accountBalance;
            Bal= balance;          
            dep = deposit;
        }


        public void Deposit(decimal Dep) => 
            
            
            
            AccountBalance += Dep;
        public void Withdraw(decimal Bal) => AccountBalance -= Bal;

        public class Account
        {
            private decimal _Balance;
            public string AccountHolderName { get; private set; }
            public decimal AccountBalance => _Balance;

            public void Withdraw(decimal accountBalance)
            {
                if (accountBalance <= 0) return;
                _Balance -= accountBalance;

            }



        }
        public void Transation()
        {
            Console.WriteLine($"Name = {AccountHolderName}");
            Console.WriteLine("WithDrawal = "+ dep);
            Console.WriteLine("Deposit = "+ Bal);
            Console.WriteLine();
        }




    }
}
