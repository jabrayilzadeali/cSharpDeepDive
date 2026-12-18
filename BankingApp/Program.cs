
using BankingApp;

List<BankAccount> accounts = [
    new BankAccount(25m) { Owner = "Ali" },
    new BankAccount(100m, "USD") { Owner = "Ceyhun" },
];

var account1 = accounts.FirstOrDefault(a => a.AccountNumber == 1);
var account2 = accounts.FirstOrDefault(a => a.AccountNumber == 2);

account1!.Deposit(75m);
Console.WriteLine(account1.Balance); // 100

account1!.Transfer(1000m, account2!);

Console.WriteLine($"{account1.Balance} | { account2.Balance }");