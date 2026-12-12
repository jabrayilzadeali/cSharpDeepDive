namespace BankingApp;

public class BankAcount
{
    public string Owner {get;}
    public decimal Balance { get; private set; }
    public string Currency { get;set; } = "AZN";
    
    public BankAcount(string owner)
    {
        this.Owner = owner;
    }
    
    public void Deposit(decimal amount)
    {
        if (amount > 0) this.Balance += amount;
    }
    
    public void WithDraw(decimal amount)
    {
        if (amount > 0 && amount < this.Balance) this.Balance -= amount;
    }
}
