using FactoryDesignPatternLab14;

Console.WriteLine("===== Factory Design Pattern =====");

// The factory creates the correct payment object for each method.
IPayment cash = PaymentFactory.CreatePayment("cash");
cash.Pay(1500);

IPayment card = PaymentFactory.CreatePayment("card");
card.Pay(4200);

IPayment jazzCash = PaymentFactory.CreatePayment("jazzcash");
jazzCash.Pay(999);
