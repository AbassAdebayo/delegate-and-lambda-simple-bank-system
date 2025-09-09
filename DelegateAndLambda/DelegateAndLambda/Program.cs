// // See https://aka.ms/new-console-template for more information
//
// using DelegateAndLambda;
//
// int x = 5;
// int y = 6;
//
// Operate add = (x, y) => x * y;
//
// Operate sub = delegate(int x, int y)
// {
//     return x - y;
// };
//     
// //Console.WriteLine(sub(x, y));
//
// Func<string, string, string> add2 = (x, y) => x + y;
//
// string firstName = "Ade";
// string lastName = "bayo";
//
// Console.WriteLine(add2(firstName, lastName));
//
//
//

using DelegateAndLambda;

BankAccount acct = new BankAccount();

// Console.Write("Enter amount you want to deposit: ");
// decimal amount = Convert.ToDecimal(Console.ReadLine());

acct.OnDeposit += message => Console.WriteLine($"Deposit event: {message}");
acct.ChargesOnDeposit += message => Console.WriteLine($"Deposit charges event: {message}");

acct.OnWithdraw += message => Console.WriteLine($"Withdrawal event: {message}");
acct.ChargesOnDebit += message => Console.WriteLine($"Charges on debit event: {message}");

acct.OnBalanceCheck += message => Console.WriteLine($"Balance check event: {message}");

acct.Deposit(100000);
acct.PrintDepositCharges();

acct.Withdraw(10000);
acct.PrintWithdrawCharges();

acct.PrintBalance();