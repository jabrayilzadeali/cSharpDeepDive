namespace BankingApp;

public class BankAccount
{
    private static string[] Currencies = ["AZN", "USD", "EURO"];
    private static int LastAccountNumber = 1;
    public int AccountNumber { get; }
    public required string Owner { get; init; }
    private decimal _balance;
    public decimal Balance
    {
        get => _balance;
        private set
        {
            if (value < 0) throw new ArgumentException();
            _balance = value;
        }
    }
    private string _currency = string.Empty;
    public string Currency 
    { 
        get => _currency; 
        private set
        {
            if (!Currencies.Contains(value)) throw new ArgumentException();
            _currency = value;
        }
    }

    public BankAccount(decimal balance) : this(balance, "AZN") { }

    public BankAccount(decimal balance, string currency)
    {
        this.AccountNumber += LastAccountNumber;
        this.Balance = balance;
        this.Currency = currency;
        LastAccountNumber++;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0) this.Balance += amount;
    }

    public void WithDraw(decimal amount)
    {
        if (amount > 0 && amount <= this.Balance) this.Balance -= amount;
    }

    public decimal ConvertCurrency(decimal amount, string currentCurrency, string convertToCurrency)
    {
        if (!Currencies.Contains(currentCurrency) || !Currencies.Contains(convertToCurrency)) throw new Exception();
        if (currentCurrency == "USD" && convertToCurrency == "AZN") return amount * 1.7m;
        if (currentCurrency == "AZN" && convertToCurrency == "USD") return amount / 1.7m;
        if (currentCurrency == "EURO" && convertToCurrency == "AZN") return amount * 1.8m;
        if (currentCurrency == "AZN" && convertToCurrency == "EURO") return amount / 1.8m;
        if (currentCurrency == "USD" && convertToCurrency == "EURO") return amount * 0.9m;
        if (currentCurrency == "EURO" && convertToCurrency == "USD") return amount / 0.9m;
        throw new Exception();
    }

    public void Transfer(decimal amount, BankAccount user)
    {
        if (amount < 0 || amount > this.Balance) throw new Exception();


        if (amount <= this.Balance)
        {
            var withDrawAmount = amount; 
            if (this.Currency != user.Currency)
            {
                withDrawAmount = ConvertCurrency(amount, this.Currency, user.Currency);
            }
            this.WithDraw(amount);
            user.Deposit(withDrawAmount);
            Console.WriteLine($"{amount} {this.Currency} transfered to {user.Owner} successfully");
        }
        else
        {
            throw new Exception("Not Enough Amount in Balance");
        }
    }
}
