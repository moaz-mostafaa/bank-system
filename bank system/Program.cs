using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Principal;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;


class program
{
    static List<int> AccountID = new List<int>();
    static List<String> CustomerName = new List<String>();
    static List<int> PIN = new List<int>();
    static List<double> Balance = new List<double>();
    static List<int> FailedAttempts = new List<int>();
    static List<double> WithdrawalLimit = new List<double>();
    static List<DateTime> LastWithdrawalDate = new List<DateTime>();
    static List<string> TransactionType = new List<string>();
    static List<double> TransactionAmount = new List<double>();
    static List<DateTime> TransactionDate = new List<DateTime>();
    static List<int> FromAccount = new List<int>();
    static List<int> ToAccount = new List<int>();
    static DateTime banUntil = DateTime.MinValue;

    static bool SignIn()
    {
        bool inp1 = false;
        bool inp2 = false;

        int num = 0;
        Console.WriteLine("enter your name ");
        string username = Console.ReadLine();

        for (int i = 0; i < CustomerName.Count; i++)
        {
            if (username == CustomerName[i])
            {
                inp1 = true;
                num = i;
                break;
            }
        }
        if (inp1 == false)
        {
            Console.WriteLine("Username not found.");
            return false;
        }
        while (FailedAttempts[num] < 3)
        {
            Console.WriteLine("enter PIN ");
            int.TryParse(Console.ReadLine(), out int pin);


            if (pin == PIN[num])
            {
                inp2 = true;
                FailedAttempts[num] = 0;
                break;
            }
            if (pin != PIN[num])
            {
                FailedAttempts[num]++;

                if (FailedAttempts[num] == 3)
                {
                    Console.WriteLine("Account Locked. Contact the Bank.");
                    Environment.Exit(0);
                }

                Console.WriteLine($" try again, Remaining attempts: {3 - FailedAttempts[num]}");
            }

        }
        if (inp1 && inp2)
        {
            Console.WriteLine($" welcome {CustomerName[num]} ");
            return true;
        }
        return false;
    }

    static int numattempts = 3;
    static void SignUp()
    {
        int numattempts = 3;
        bool found = true;
        string usename;

        while (found && numattempts > 0)
        {
            found = false;

            Console.WriteLine("Enter your name:");
            usename = Console.ReadLine();

            for (int i = 0; i < CustomerName.Count; i++)
            {
                if (usename == CustomerName[i])
                {
                    found = true;
                    numattempts--;

                    Console.WriteLine("This username is taken. Try another one.");
                    Console.WriteLine($"Remaining attempts: {numattempts}");
                    break;
                }
            }

            if (numattempts == 0)
            {
                Console.WriteLine("Too many attempts. Application will close.");
                Environment.Exit(0);
            }
            if (found == false)
            {
                AddAccount(usename);
            }
        }
    }

    static void AddAccount(string usename)
    {

        Console.WriteLine("enter ID ");
        int.TryParse(Console.ReadLine(), out int ID);
        bool found = false;

        for (int i = 0; i < AccountID.Count; i++)
        {
            if (AccountID[i] == ID)
            {
                found = true;
            }
        }

        if (found == true) Console.WriteLine(" The account already exists ");

        else
        {
            Console.WriteLine("enter PIN ");
            int.TryParse(Console.ReadLine(), out int pin);

            Console.WriteLine("enter Balance ");
            int.TryParse(Console.ReadLine(), out int balance);

            if (balance >= 100)
            {
                AccountID.Add(ID);
                Balance.Add(balance);
                PIN.Add(pin);
                CustomerName.Add(usename);
                WithdrawalLimit.Add(5000);
                FailedAttempts.Add(0);
                LastWithdrawalDate.Add(DateTime.Today);
            }

            else Console.WriteLine("The number must be greater than or equal to 100 ");

        }
    }

    static void SearchAccount(int num)
    {
        bool found = false;

        for (int i = 0; i < AccountID.Count; i++)
        {
            if (AccountID[i] == num)
            {
                Console.WriteLine("found");
                found = true;
                break;
            }
        }

        if (found == false)
        {
            Console.WriteLine("not found");
        }
    }

    static void Withdraw(int winum)
    {
        Console.WriteLine(" Enter ID person you want to withdraw from ");
        if (!int.TryParse(Console.ReadLine(), out int idnum))
        {
            Console.WriteLine(" Invalid ID Please enter a number ");
            return;
        }

        Console.WriteLine(" enter PIN ");
        if (!int.TryParse(Console.ReadLine(), out int pinnum))
        {
            Console.WriteLine(" Invalid PIN Please enter a PIN number ");
        }


        bool found = false;

        for (int i = 0; i < AccountID.Count; i++)
        {
            if (AccountID[i] == idnum && PIN[i] == pinnum)
            {   
                found = true;

                if (LastWithdrawalDate[i] != DateTime.Today)
                {
                    LastWithdrawalDate[i] = DateTime.Today;
                    WithdrawalLimit[i] = 5000;
                }
              
                if (winum <= WithdrawalLimit[i] && (Balance[i] - 100) >= winum)
                {
                   Balance[i] -= winum;
                   WithdrawalLimit[i] -= winum;
                   operation("Withdraw", winum, AccountID[i], 0);
                   Console.WriteLine(" DONE ");
                }

                else Console.WriteLine("eroor. We cannot withdraw money "); 

                break;
            }
        }

        if (found == false)
        {
            Console.WriteLine(" Account not found ");
        }
    }

    static void Deposit(int denum)
    {
        Console.WriteLine(" Enter ID person you want to Deposit to ");
        if (!int.TryParse(Console.ReadLine(), out int idnum))
        {
            Console.WriteLine("Invalid ID Please enter a number");
        }

        bool found = false;


        for (int i = 0; i < AccountID.Count; i++)
        {

            if (AccountID[i] == idnum)
            {
                found = true;

                if (denum > 0)
                {
                    Balance[i] += denum;
                    operation("Deposit", denum, 0, AccountID[i]);
                    Console.WriteLine(" DONE \n");
                }

                else
                {
                    Console.WriteLine("Enter a valid amount");
                }
            }
        }
        if (found == false)
        {
            Console.WriteLine("Account not found");
        }

    }

    static void CheckBalance(int idnumber)
    {
        bool found = false;

        Console.WriteLine(" enter PIN ");
        if (!int.TryParse(Console.ReadLine(), out int pinnum))
        {
            Console.WriteLine(" Invalid PIN Please enter a correct PIN number ");
            return;
        }

        for (int i = 0; i < AccountID.Count; i++)
        {
            if (AccountID[i] == idnumber && PIN[i] == pinnum)
            {
                Console.WriteLine(Balance[i]);
                found = true;
            }
        }
        if (found == false) Console.WriteLine(" account not found or PIN nor correct ");

    }

    static void TransferMoney(int trnsnum)
    {
        bool f1 = false;
        bool f2 = false;

        Console.WriteLine(" enter your AccountID ");

        if (!int.TryParse(Console.ReadLine(), out int idacc))
        {
            Console.WriteLine("Invalid ID Please enter a number ");
            return;
        }

        Console.WriteLine(" Enter the account number of the person you want the money to go to ");
        if (!int.TryParse(Console.ReadLine(), out int tansid))
        {
            Console.WriteLine("Invalid account number Please enter a number ");
            return;
        }



        int senderIndex = -1;
        int receiverIndex = -1;
        double calc;
        for (int i = 0; i < AccountID.Count; i++)
        {
            if (AccountID[i] == idacc)
            {
                senderIndex = i;
                f1 = true;
            }
            if (AccountID[i] == tansid)
            {
                receiverIndex = i;
                f2 = true;
            }
        }
        if (senderIndex == receiverIndex && senderIndex != -1)
        {
            Console.WriteLine("You cannot transfer money to the same account.");
        }

        if (senderIndex != -1 && receiverIndex != -1)
        {
            calc = trnsnum * 0.01;
            if (calc < 5)
            {
                calc = 5;
            }
            double total = trnsnum + calc;

            if (Balance[senderIndex] - total < 100)
            {
                Console.WriteLine("Insufficient balance.");
                return;
            }

            Console.WriteLine($"Amount: {trnsnum}");
            Console.WriteLine($"Fee: {calc}");
            Console.WriteLine($"Total: {total}");
            Console.WriteLine("Confirm ? (y / n)");
            string confirm = Console.ReadLine();

            if (confirm == "y")
            {
                Balance[senderIndex] -= total;
                Balance[receiverIndex] += trnsnum;

                operation("transfer", trnsnum, AccountID[senderIndex], AccountID[receiverIndex]);
                operation("fee", calc, AccountID[senderIndex], 0);
            }
            else
            {
                Console.WriteLine("Transfer cancelled.");
            }
        }
        else
        {
            if (f1 == false) Console.WriteLine("acc not found or The amount you want to withdraw is greater than the amount in your account.");
            if (f2 == false) Console.WriteLine("acc not found ");
        }
    }

    static void UpdateAccount()
    {
        Console.WriteLine("enter your account id you want to update ");
        if (!int.TryParse(Console.ReadLine(), out int upacc))
        {
            Console.WriteLine("Invalid account id Please enter a number");
            return;
        }

        bool found = false;

        for (int i = 0; i < AccountID.Count; i++)
        {
            if (AccountID[i] == upacc)
            {
                Console.WriteLine(" Enter new Name ");
                string nename = Console.ReadLine();
                CustomerName[i] = nename;

                Console.WriteLine(" Enter new PIN ");
                int nepin = int.Parse(Console.ReadLine());
                PIN[i] = nepin;
                found = true;
            }
        }

        if (found == false) Console.WriteLine("account not found");
    }

    static void DeleteAccount()
    {
        Console.WriteLine(" enter your account id you want to remove ");
        if (!int.TryParse(Console.ReadLine(), out int reacc))
        {
            Console.WriteLine(" Invalid account id Please enter a number ");
            return;
        }
        bool found = false;

        for (int i = 0; i < AccountID.Count; i++)
        {
            if (AccountID[i] == reacc)
            {
                found = true;
                AccountID.RemoveAt(i);
                CustomerName.RemoveAt(i);
                PIN.RemoveAt(i);
                Balance.RemoveAt(i);
                break;
            }
        }
        if (found == false) Console.WriteLine("account not found");
    }

    static void operation(string type, double amount, int from, int to)
    {
        TransactionType.Add(type);
        TransactionAmount.Add(amount);
        TransactionDate.Add(DateTime.Today);
        FromAccount.Add(from);
        ToAccount.Add(to);
    }
    static void History(int idnum)
    {
        for (int i = 0; i < TransactionType.Count; i++)
        {
            if (FromAccount[i] == idnum || ToAccount[i] == idnum)
            {
                Console.WriteLine(TransactionType[i]);
                Console.WriteLine(TransactionAmount[i]);
                Console.WriteLine(FromAccount[i]);
                Console.WriteLine(ToAccount[i]);
            }
        }

    }

    static void MiniStatement(int idnum)
    {
        int num = 0;

        for (int i = TransactionType.Count - 1; i >= 0 && num < 5; i--)
        {
            if (FromAccount[i] == idnum || ToAccount[i] == idnum)
            {
                if (TransactionType[i] == "Withdraw" || TransactionType[i] == "transfer")
                {
                    Console.WriteLine(TransactionType[i]);
                    Console.WriteLine($"TransactionAmount =  - {TransactionAmount[i]}");
                    Console.WriteLine( $" total balance {Balance[i]}\n");
                    num++;
                }
                else if (TransactionType[i] == "Deposit" || TransactionType[i] == "fee")
                {
                    Console.WriteLine(TransactionType[i]);
                    Console.WriteLine($"TransactionAmount = {TransactionAmount[i]}");
                    Console.WriteLine($" total balance {Balance[i]}\n");
                    num++;
                }
            }
        }
        if (num == 0)
        {
            Console.WriteLine("no operations yet");
        }
    }

    static void TransactionReport(DateTime stdate, DateTime endate, int idnum)
    {
        double totalin = 0;
        double totalout = 0;
        int count = 0;
        bool c = false;
        if (endate < stdate)
        {
            Console.WriteLine("Invalid date range");
            return;
        }

        for (int i = 0; i < AccountID.Count; i++)
        {
            if (AccountID[i] == idnum)
            {
                c = true;
                break;
            }
        }

        if (!c)
        {
            Console.WriteLine("Account not found");
            return;
        }

        for (int i = 0; i < TransactionDate.Count; i++)
        {
            if (TransactionDate[i] >= stdate && TransactionDate[i] <= endate && (FromAccount[i] == idnum || ToAccount[i] == idnum))
            {
                count++;
                if (TransactionType[i] == "Deposit") totalin += TransactionAmount[i];
                else if (TransactionType[i] == "Withdraw" || TransactionType[i] == "fee") totalout += TransactionAmount[i];
                else if (TransactionType[i] == "transfer")
                {
                    if (FromAccount[i] == idnum) totalout += TransactionAmount[i];

                    if (ToAccount[i] == idnum) totalin += TransactionAmount[i];
                }
            }
        }
        if (count == 0) Console.WriteLine("No operations yet");
        else
            Console.WriteLine($"num of operation {count}");
        Console.WriteLine($"total In: {totalin}");
        Console.WriteLine($"total Out: {totalout}");
    }


    static void ExitProgram()
    {
        Console.WriteLine(" Goodbye! ");
        Environment.Exit(0);
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("===== Welcome to ATM =====\n");
            Console.WriteLine("1. Sign In");
            Console.WriteLine("2. Sign Up");
            Console.WriteLine("Enter number:");

            if (!int.TryParse(Console.ReadLine(), out int opnum))
            {
                Console.WriteLine("Invalid input.");
                continue;
            }

            if (opnum == 1)
            {
                if (SignIn() == false)
                {
                    continue;
                }
            }
            else if (opnum == 2)
            {
                SignUp();
                continue;
            }
            else
            {
                Console.WriteLine("Invalid choice.");
                continue;
            }

            Console.WriteLine();

            Console.WriteLine("Enter number of operation \n ");
            Console.WriteLine("===== Bank System =====");


            Console.WriteLine("1. Search Account");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Check Balance");
            Console.WriteLine("5. Transfer Money");
            Console.WriteLine("6. Update Account");
            Console.WriteLine("7. Delete Account");
            Console.WriteLine("8. Show Hisory");
            Console.WriteLine("9. MiniStatement");
            Console.WriteLine("10. TransactionReport");
            Console.WriteLine("0. Exit");

            Console.WriteLine("Choose: ");

            if (int.TryParse(Console.ReadLine(), out int numop))
            {
                switch (numop)
                {

                    case 1:
                        Console.WriteLine("Enter the ID you want to search for.\r\n");
                        if (int.TryParse(Console.ReadLine(), out int num))
                        {
                            SearchAccount(num);
                        }
                        else Console.WriteLine("Please enter a number.");
                        break;

                    case 2:
                        Console.WriteLine("Enter the amount you want to withdraw.\r\n");
                        if (int.TryParse(Console.ReadLine(), out int winum) && winum > 0)
                        {
                            Withdraw(winum);
                        }
                        else
                        {
                            Console.WriteLine(" Invalid amount Please enter a number or check number is postive ");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Enter the amount you want to Deposit it.\r\n");
                        if (int.TryParse(Console.ReadLine(), out int denum))
                        {
                            Deposit(denum);
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount  Please enter a number ");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Enter the account id whose balance you want to check.\r\n");
                        if (int.TryParse(Console.ReadLine(), out int idnumber))
                        {
                            CheckBalance(idnumber);
                        }
                        else
                        {
                            Console.WriteLine("Invalid id Please enter a number ");
                        }
                        break;

                    case 5:
                        Console.WriteLine("Enter the amount you want to transfer.\r\n");
                        if (int.TryParse(Console.ReadLine(), out int trnsnum) && trnsnum > 0)
                        {
                            TransferMoney(trnsnum);
                        }
                        else
                        {
                            Console.WriteLine(" Invalid amount Please enter a number or check numper is postive ");
                        }
                        break;

                    case 6:
                        UpdateAccount();
                        break;

                    case 7:
                        DeleteAccount();
                        break;

                    case 8:
                        bool f = false;
                        Console.WriteLine("Enter your account ID");

                        if (!int.TryParse(Console.ReadLine(), out int accid))
                        {
                            Console.WriteLine("Invalid ID. Please enter a number.");
                            break;
                        }
                        for (int i = 0; i < AccountID.Count; i++)
                        {
                            if (accid == AccountID[i])
                            {
                                f = true;
                                History(accid);
                                break;
                            }
                        }
                        if (!f) Console.WriteLine("acc not found. ");
                        break;

                    case 9:
                        bool re = false;
                        Console.WriteLine("Enter your account ID");

                        if (!int.TryParse(Console.ReadLine(), out int idnum))
                        {
                            Console.WriteLine("Invalid ID. Please enter a number.");
                            break;
                        }
                        for (int i = 0; i < AccountID.Count; i++)
                        {
                            if (idnum == AccountID[i])
                            {
                                re = true;
                                MiniStatement(idnum);
                                break;
                            }
                        }
                        if (!re) Console.WriteLine("acc not found. ");
                        break;

                    case 10:
                        Console.WriteLine(" enter your id ");
                        idnum = int.Parse(Console.ReadLine());

                        Console.WriteLine("Enter start date ");
                        string start = Console.ReadLine();
                        bool result1 = DateTime.TryParseExact(
                             start,
                             "dd/MM/yyyy",
                             CultureInfo.InvariantCulture,
                             DateTimeStyles.None,
                             out DateTime startDate
                        );
                        Console.WriteLine("Enter end date ");
                        string end = Console.ReadLine();
                        bool result2 = DateTime.TryParseExact(
                             end,
                             "dd/MM/yyyy",
                             CultureInfo.InvariantCulture,
                             DateTimeStyles.None,
                             out DateTime endDate
                        );
                        if (result1 == false || result2 == false)
                        {
                            Console.WriteLine("invalid date, use dd/MM/yyyy");
                            break;
                        }

                        TransactionReport(startDate, endDate, idnum);

                        break;

                    case 0:
                        ExitProgram();
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }

        }
    }
}


