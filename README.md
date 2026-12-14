# Lab 14 — Factory Design Pattern in C#

Software Modeling Technologies (LAB) — Ali Rizwan (25-ST-020)

A payment example of the Factory pattern:

- `IPayment` is the common interface for all payment methods.
- `CashPayment`, `CardPayment` and `JazzCashPayment` are the concrete products.
- `PaymentFactory.CreatePayment(method)` decides which object to create, so the
  client code never uses `new` for payment classes.

## How to run
```
dotnet run
```
