namespace FactoryDesignPatternLab14;

// Common interface for every payment method.
public interface IPayment
{
    void Pay(decimal amount);
}
