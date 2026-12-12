
using BankingApp;

Console.WriteLine("Hello, World!");

BankAcount a = new BankAcount("Ali");
a.Deposit(150);
var c = a;
c.Deposit(50);

var b = c;

b = new BankAcount("Ceyhun");
b.Deposit(250);

// Alinin balanci 200dir
Console.WriteLine($"a: {a.Balance}"); // 200
// var c var a-ya beraberdir onlar ramda eyni yere reference gonderirler
// birinci a 150 elave etdi sonra c eyni yere 50 = 200
Console.WriteLine($"c: {c.Balance}"); // 200
// var b evvelcel cye beraber olunmusdu ve onun deyeri 200 idi sonra ise yeni Bankaccount-a beraber oldu (Ceyhun)
// ve sonradan deposit edende 250 oldu deyer
Console.WriteLine($"b: {b.Balance}"); // 250

a.WithDraw(100);
c.WithDraw(50);
b.WithDraw(200);

Console.WriteLine($"a: {a.Balance}"); // 50
Console.WriteLine($"c: {c.Balance}"); // 50
Console.WriteLine($"b: {b.Balance}"); // 50

