namespace FactoryDesignPatternLab14;

// Factory pattern: this class decides WHICH object to create.
// The client only gives a name like "cash" or "jazzcash" and
// receives a ready IPayment object. The client never uses "new"
// for payment classes, so adding a new method is easy.
public static class PaymentFactory
{
    public static IPayment CreatePayment(string method)
    {
        return method.ToLower() switch
        {
            "cash" => new CashPayment(),
            "card" => new CardPayment(),
            "jazzcash" => new JazzCashPayment(),
            _ => throw new ArgumentException($"Unknown payment method: {method}")
        };
    }
}
