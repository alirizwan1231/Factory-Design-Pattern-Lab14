namespace FactoryDesignPatternLab14;

// Concrete products: each class implements IPayment in its own way.

public class CashPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid Rs. {amount} in cash at the counter.");
    }
}

public class CardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid Rs. {amount} through debit/credit card.");
    }
}

public class JazzCashPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid Rs. {amount} through JazzCash mobile account.");
    }
}
