namespace Shop.Services;

public class OrderService
{
    public readonly Guid Id;
    public string Name;
    public int Quantity;
    public decimal Price;
    
    public OrderService(string name, int quantity, decimal price)
    {
        Id = Guid.NewGuid();
        Name = name;
        Quantity = quantity;
        Price = price;
    }
}

//// Bele de yazmaq olar vscode refactoring tool gorsedirdi
// public class OrderService(string name, int quantity, decimal price)
// {
//     public readonly Guid Id = Guid.NewGuid();
//     public string Name = name;
//     public int Quantity = quantity;
//     public decimal Price = price;
// }