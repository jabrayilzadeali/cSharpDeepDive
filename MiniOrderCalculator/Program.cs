// See https://aka.ms/new-console-template for more information
using MiniOrderCalculator;
using Shop.Services;

//// for Car object
// int lastId = 1;
// List<Car> cars = [];
// Car car1 = new Car();
// car1.SetId(1);
// car1.SetModel("BMW");
// car1.SetSpeed(100);

const decimal price = 12.5m;
decimal userBalance = 10000.0m;

// OrderService
OrderService[] products = [
    new OrderService("Iphone 17", 2, 2400.0m),
    new OrderService("Samsung s26", 100, 2600.0m),
    new OrderService("Google Pixel 11", 100, 2200.0m),
];


int phoneIndex;
bool isValidPositiveNumber;
int quantity;


do
{
    foreach (var (index, product) in products.Index())
    {
        Console.WriteLine($"index: {index} | product: {product.Name}");
    }
    Console.Write("Which phone you want(input index): ");
    string? userInput = Console.ReadLine();
    isValidPositiveNumber = int.TryParse(userInput, out phoneIndex) 
        && phoneIndex >= 0 
        && phoneIndex < products.Length;
    if (!isValidPositiveNumber)
    {
        Console.WriteLine("Please write which phone's index");
    }
} while(!isValidPositiveNumber);

OrderService userOrder = products[phoneIndex];

while (true)
{
    Console.Write("quantity: ");
    string? userInput = Console.ReadLine();
    if (int.TryParse(userInput, out quantity) && quantity <= 0)
    {
        Console.WriteLine("Please enter positive number");
        continue;
    }
    
    if (quantity > userOrder.Quantity)
    {
        Console.WriteLine($"Not enough in storage, {userOrder.Quantity} left");
        continue;
    }
    
    if (userBalance < quantity * userOrder.Price)
    {
        Console.WriteLine("Insufficient balance");
        continue;
    }
    break;
}

var total = quantity * userOrder.Price;
Console.WriteLine($"product: {userOrder.Name} | quantity: {quantity} | price: {userOrder.Price} | total: {total}");