namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("=======================");
            //Console.WriteLine("----->UnicomBank<-----");
            //Console.WriteLine("=======================");
            //Console.WriteLine();
            Welcome("UnicomeBank");

            static void Welcome(string a)

            {
                string BankName = a;
                Console.WriteLine($"welcome {BankName}");
            }


            //Console.WriteLine($"{ account.AccountNumber}");


            string AccountHolderName = "Thanu";
            int AccountNumber = 0;
            decimal AccountBalance = 0;
            string BankName = "unicomBank";
            decimal deposit = 0;
            decimal Balance = 0;
            decimal NewBalance = 300;
            decimal newBalance = 0;
            decimal Bal = 0;

            ////List<Transaction> TransactionList = new List<Transaction>();
            BankAccount account = new BankAccount("thanu", 200000, 5000, 300, 200);
            //Console.WriteLine(account.AccountHolderName);
            //Console.WriteLine(account.AccountNumber);
            //Console.WriteLine(account.AccountBalance);
            BankAccount account1 = new BankAccount("yoga", 520000, 5000, 500, 200);
            BankAccount account2 = new BankAccount("thanujan", 55000, 6200, 582, 550);
            List<BankAccount> bankAccounts = new List<BankAccount>();


            //Console.WriteLine($" AccountHolderName is:{AccountHolderName}");
            //Console.WriteLine($" AccountNumber is:{AccountNumber}");
            //Console.WriteLine($" AccountBalance is:{AccountBalance}");
            //Console.WriteLine();
            //Console.WriteLine("Enter Your Name:");
            //AccountHolderName = Console.ReadLine();
            //Console.WriteLine();
            //Console.WriteLine($"Welcome Back {AccountHolderName}");
            //Console.WriteLine();
            //Console.WriteLine("Enter Your Opening Balance:");
            //AccountBalance = decimal.Parse(Console.ReadLine());


            //Console.Clear();

            //Console.WriteLine("=================================");
            //Console.WriteLine("----->Account Details < -----");
            //Console.WriteLine("=================================");
            //Console.WriteLine($" AccountHolderName is:{AccountHolderName}");
            //Console.WriteLine("----------------------------------");
            //Console.WriteLine($" AccountNumber is:{AccountNumber}");
            //Console.WriteLine("----------------------------------");
            //string newAccountBalance = AccountBalance.ToString("0.00");
            //Console.WriteLine($" AccountBalance is:{newAccountBalance}");


            //decimal CheckBalance = 0;
            Boolean running = true;
            //decimal CheckBalance = 500;


            //Console.WriteLine(" 1)ViewAccount 2)CheckBalance 3)Deposit 4)Withdraw 5) Exit");
            //Console.WriteLine();
            //Console.WriteLine("Enter Your choice NO:");
            //string choices = Console.ReadLine();
            //Console.WriteLine($"Your balance is:{CheckBalance}");
            //if (choices == "1")
            //{
            //    Console.WriteLine("=================================");
            //    Console.WriteLine("----->Account Details < -----");
            //    Console.WriteLine("=================================");
            //    Console.WriteLine($" AccountHolderName is:{AccountHolderName}");
            //    Console.WriteLine("----------------------------------");
            //    Console.WriteLine($" AccountNumber is:{AccountNumber}");
            //    Console.WriteLine("----------------------------------");

            //}
            //else if (choices == "2")
            //{
            //    Console.WriteLine($" AccountBalance is:{AccountBalance}");
            //    Console.WriteLine("----------------------------------");
            //}
            //else if (choices == "3")
            //{
            //    Console.WriteLine("Enter Your Deposit Amount:");
            //    int deposit = int.Parse(Console.ReadLine());
            //    int newBalance = (int)AccountBalance + deposit;
            //    Console.WriteLine();
            //    Console.WriteLine($"Your new Balance is:{newBalance}");


            //}
            //else if (choices == "4")
            //{
            //    Console.WriteLine("You Withdrawal is Done");
            //}
            //else { Console.WriteLine(" invalid choice message?"); }
            //switch (choices)
            //{
            //    case "1":
            //    Console.WriteLine("=================================");
            //    Console.WriteLine("----->Account Details < -----");
            //    Console.WriteLine("=================================");
            //    Console.WriteLine($" AccountHolderName is:{AccountHolderName}");
            //    Console.WriteLine("----------------------------------");
            //    Console.WriteLine($" AccountNumber is:{AccountNumber}");
            //    Console.WriteLine("----------------------------------");
            //    break;
            //case "2":
            //    Console.WriteLine($" AccountBalance is:{AccountBalance}");
            //    Console.WriteLine("----------------------------------");
            //    break;
            //case "3":
            //    Console.WriteLine("Enter Your Deposit Amount:");
            //    int deposit = int.Parse(Console.ReadLine());
            //    int newBalance = (int)AccountBalance + deposit;
            //    Console.WriteLine();
            //    Console.WriteLine($"Your new Balance is:{newBalance}");
            //    break;
            //case "4":
            //    Console.WriteLine("You Withdrawal is Done");
            //    break;
            //default:
            //    Console.WriteLine(" invalid choice message?");
            //    break;
            //}

            //if (choices == "3")
            //{
            //    Console.WriteLine("Enter your Deposit Amount:");
            //    int Balance = int.Parse(Console.ReadLine());
            //    if (0 < Balance)
            //    {
            //        int newBalance = (int)AccountBalance + Balance;
            //        Console.WriteLine($"Your new Balance is:{newBalance}");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("your input is invaild");
            //}
            //if (choices == "4")
            //{
            //    Console.WriteLine("Enter your Withdrawal Amount:");
            //    int Balance = int.Parse(Console.ReadLine());
            //    if (0 < Balance)
            //    {
            //        int newBalance = (int)AccountBalance - Balance;
            //        Console.WriteLine($"Your new Balance is:{newBalance}");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("your input is invaild");
            //}


            //while (running)

            //{


            //    Console.WriteLine(" 1)ViewAccount 2)CheckBalance 3)Deposit 4)Withdraw 5) Exit");
            //    Console.WriteLine();
            //    Console.WriteLine("Enter Your choice NO:");
            //    string choices = Console.ReadLine();



            //    if (choices == "1")
            //    {

            //        Console.WriteLine("=================================");
            //        Console.WriteLine("----->Account Details < -----");
            //        Console.WriteLine("=================================");
            //        Console.WriteLine($" AccountHolderName is:{AccountHolderName}");
            //        Console.WriteLine("----------------------------------");
            //        Console.WriteLine($" AccountNumber is:{AccountNumber}");
            //        Console.WriteLine("----------------------------------");


            //    }







            //    else if (choices == "2")


            //    {
            //        Console.WriteLine($" AccountBalance is:{AccountBalance}");
            //        Console.WriteLine("----------------------------------");
            //    }


            //    else if (choices == "3")
            //    {

            //        Console.WriteLine("Enter Your Deposit Amount:");
            //        int deposit = int.Parse(Console.ReadLine());
            //        int newBalance = (int)AccountBalance + deposit;
            //        Console.WriteLine();
            //        Console.WriteLine($"Your new Balance is:{newBalance}");


            //    }
            //    else if (choices == "4")


            //    {
            //        //Deposit(AccountBalance);
            //        Console.WriteLine("You Withdrawal is Done");
            //    }



            //    else if (choices == "5") {
            //        running = false;
            //        Console.WriteLine("Thank you for Banking Us");
            //    }
            //}













            while (running)

            {


                menu();

                Console.WriteLine();
                Console.Write("Enter Your choice NO:");
                string choices = Console.ReadLine();
                if (choices == "1")
                {


                    if (bankAccounts.Count == 0) { Console.Write("No users Found"); }
                    else
                    {
                        foreach (BankAccount bankAccount in bankAccounts)
                        {

                            Accountdetails(account.AccountHolderName, account.AccountNumber, account.AccountBalance);
                            Accountdetails1(account1.AccountHolderName, account1.AccountNumber, account1.AccountBalance);
                            Accountdetails2(account2.AccountHolderName, account2.AccountNumber, account2.AccountBalance);


                        }
                    }






                    Console.ReadKey();
                    Console.Clear();


                }
                else if (choices == "2")
                {





                    createAccount(account, account1, account2, bankAccounts);




                    Console.Clear();



                }


                else if (choices == "3")


                {


                    Acc(account, account1, account2, bankAccounts);


                    Console.Clear();

                }

                else if (choices == "4")


                {

                    dep(account, account1, account2, bankAccounts, deposit, newBalance, AccountBalance);
                    //Console.WriteLine("Enter Your Deposit Amount:");
                    //deposit = decimal.Parse(Console.ReadLine());


                    //    if (deposit > 0)
                    //    {



                    //        decimal newBalance = (decimal)AccountBalance + deposit;

                    //        Console.WriteLine();
                    //        Console.WriteLine($"Your new Balance is:{newBalance}");
                    //        Console.WriteLine("----------------------------------");
                    //    }

                    //    else
                    //    {
                    //        Console.WriteLine("No Transaction Yet This Time");
                    //    }


                    //    Console.ReadKey();
                    //    Console.Clear();

                }

                else if (choices == "5")


                {
                    with(account, account1, account2, bankAccounts, Balance, newBalance, AccountBalance);


                }

                else if (choices == "6")


                {
                    account.Transation();
                    account1.Transation();
                    account2.Transation();
                    Console.ReadKey();
                    Console.Clear();

                }
                else if (choices == "0")
                {
                    Console.WriteLine("Thank You For Banking us");
                    running = false;


                }
                else
                {
                    Console.WriteLine("___________________");
                    Console.WriteLine("Wrong input Typed?");
                    Console.WriteLine("-------------------");
                    Console.ReadKey();



                }




            }


            static void menu()
            {
                Console.WriteLine(" 1)ViewAccount\t 2)AccountCreation\t 3)CheckBalance\t 4)Deposit\t 5)Withdraw\t 6) Transaction\t 0)Exit");
            }
            static void Accountdetails(string accountHolderName, int accountNumber, decimal accountbalance)

            {

                Console.WriteLine("=================================");
                Console.WriteLine("----->Account Details < -----");
                Console.WriteLine("=================================");
                Console.WriteLine($" AccountHolderName is:{accountHolderName}");
                Console.WriteLine("----------------------------------");
                Console.WriteLine($" AccountNumber is:{accountNumber}");
                Console.WriteLine("----------------------------------");
                Console.WriteLine("----------------------------------");
                Console.WriteLine($" AccountBalance is:{accountbalance}");
                Console.WriteLine("----------------------------------");
            }
            static void Accountdetails1(string accountHolderName, int accountNumber, decimal accountbalance)

            {

                Console.WriteLine("=================================");
                Console.WriteLine("----->Account Details < -----");
                Console.WriteLine("=================================");
                Console.WriteLine($" AccountHolderName is:{accountHolderName}");
                Console.WriteLine("----------------------------------");
                Console.WriteLine($" AccountNumber is:{accountNumber}");
                Console.WriteLine("----------------------------------");
                Console.WriteLine("----------------------------------");
                Console.WriteLine($" AccountBalance is:{accountbalance}");
                Console.WriteLine("----------------------------------");
            }
            static void Accountdetails2(string accountHolderName, int accountNumber, decimal accountbalance)

            {

                Console.WriteLine("=================================");
                Console.WriteLine("----->Account Details < -----");
                Console.WriteLine("=================================");
                Console.WriteLine($" AccountHolderName is:{accountHolderName}");
                Console.WriteLine("----------------------------------");
                Console.WriteLine($" AccountNumber is:{accountNumber}");
                Console.WriteLine("----------------------------------");
                Console.WriteLine("----------------------------------");
                Console.WriteLine($" AccountBalance is:{accountbalance}");
                Console.WriteLine("----------------------------------");
            }
            static void createAccount(BankAccount Account, BankAccount Account1, BankAccount Account2, List<BankAccount> bankAccounts)
            {


                Console.WriteLine("Enter Your Name:");
                Account.AccountHolderName = Console.ReadLine();
                Console.WriteLine("Enter Your AccountNumber :");
                Account.AccountNumber = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Your Opening Balance:");
                Account.AccountBalance = decimal.Parse(Console.ReadLine());
                bankAccounts.Add(Account);
                Console.WriteLine();

                Console.WriteLine("Enter Your Name:");
                Account1.AccountHolderName = Console.ReadLine();
                Console.WriteLine("Enter Your AccountNumber :");
                Account1.AccountNumber = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Your Opening Balance:");
                Account1.AccountBalance = decimal.Parse(Console.ReadLine());
                bankAccounts.Add(Account1);
                Console.WriteLine();

                Console.WriteLine("Enter Your Name:");
                Account2.AccountHolderName = Console.ReadLine();
                Console.WriteLine("Enter Your AccountNumber :");
                Account2.AccountNumber = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Your Opening Balance:");
                Account2.AccountBalance = decimal.Parse(Console.ReadLine());
                bankAccounts.Add(Account2);
                Console.WriteLine();

            }
            static void dep(BankAccount account, BankAccount account1, BankAccount account2, List<BankAccount> bankAccounts, decimal deposit, decimal newBalance, decimal AccountBalance)
            {
                foreach (BankAccount Acd in bankAccounts)
                {

                    {

                        Console.WriteLine("Enter Your Deposit Amount:");
                        deposit = decimal.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Your Name:");
                        string user = Console.ReadLine();
                        if (account.AccountHolderName == user && deposit > 0)


                        {



                            newBalance = account.AccountBalance + deposit;

                            Console.WriteLine();
                            Console.WriteLine($"Your new Balance is:{newBalance}");
                            Console.WriteLine("----------------------------------");
                        }

                        else if (account1.AccountHolderName == user && deposit > 0)
                        {


                            newBalance = account1.AccountBalance + deposit;

                            Console.WriteLine();
                            Console.WriteLine($"Your new Balance is:{newBalance}");
                            Console.WriteLine("----------------------------------");
                        }
                        else if (account2.AccountHolderName == user && deposit > 0)
                        {


                            newBalance = account2.AccountBalance + deposit;

                            Console.WriteLine();
                            Console.WriteLine($"Your new Balance is:{newBalance}");
                            Console.WriteLine("----------------------------------");
                        }
                        else
                        {
                            Console.WriteLine("No User Found!");
                        }



                        Console.ReadKey();
                        Console.Clear();
                    }


                }
            }


        }




        static void with(BankAccount account, BankAccount account1, BankAccount account2, List<BankAccount> bankAccounts, decimal Balance, decimal newBalance, decimal AccountBalance)
        {
            foreach (BankAccount Acw in bankAccounts)
            {

                {

                    Console.WriteLine("Enter Your Withdraw Amount:");
                    Balance = decimal.Parse(Console.ReadLine());

                    Console.WriteLine("Enter Your Name:");
                    string user = Console.ReadLine();
                    if (account.AccountHolderName == user && Balance > AccountBalance)


                    {



                        newBalance = account.AccountBalance - Balance;

                        Console.WriteLine();
                        Console.WriteLine($"Your new Balance is:{newBalance}");
                        Console.WriteLine("----------------------------------");
                    }

                    else if (account1.AccountHolderName == user && Balance > AccountBalance)
                    {


                        newBalance = account1.AccountBalance - Balance;

                        Console.WriteLine();
                        Console.WriteLine($"Your new Balance is:{newBalance}");
                        Console.WriteLine("----------------------------------");
                    }
                    else if (account2.AccountHolderName == user && Balance > AccountBalance)
                    {


                        newBalance = account2.AccountBalance - Balance;

                        Console.WriteLine();
                        Console.WriteLine($"Your new Balance is:{newBalance}");
                        Console.WriteLine("----------------------------------");
                    }
                    else
                    {
                        Console.WriteLine("No User Found!");
                        Console.ReadKey();
                        Console.Clear();
                    }




                }


            }
        }










        static void Acc(BankAccount account, BankAccount account1, BankAccount account2, List<BankAccount> bankAccounts)
        {
            foreach (BankAccount Acn in bankAccounts)
            {
                Console.WriteLine("Enter Your Account Number:");
                int acn = int.Parse(Console.ReadLine());

                if (acn == account.AccountNumber)
                {
                    Console.WriteLine("Name is:" + account.AccountHolderName);
                    Console.WriteLine("Account Balance:" + account.AccountBalance);
                    //Console.WriteLine(account.AccountBalance);
                    //Console.WriteLine(account1.AccountBalance);
                    //Console.WriteLine(account2.AccountBalance);

                }
                else if (acn == account1.AccountNumber)
                {
                    Console.WriteLine("Name is:" + account1.AccountHolderName);
                    Console.WriteLine("Account Balance:" + account1.AccountBalance);

                }
                else if (acn == account2.AccountNumber)
                {
                    Console.WriteLine("Name is:" + account2.AccountHolderName);
                    Console.WriteLine("Account Balance:" + account2.AccountBalance);

                }
            }




        }



















    }
}






