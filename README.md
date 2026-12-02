# Coffee Shop

A small C# console application that processes coffee shop orders, keeps the menu prices and handles payments.

## What it does

- A customer orders coffee, a sandwich, both or nothing.
- The total is calculated from the current menu prices.
- The payment is processed after the total is calculated.
- The menu prices can be updated.

## Versions in this repository

| Version | Description |
| --- | --- |
| v1 | Original code. One `CoffeeShop` class holds prices, order logic and payment. |
| v2 | Refactored code. `Menu` owns the prices, `IPaymentProcessor` defines payment, `CoffeeShop` coordinates the order. |

The refactoring work is done on the `refactor` branch and merged into `main`.

## Run

```
dotnet run
```

Sample output:

```
Order processed for Ali
Total amount to pay: 8.5
Processing payment of 8.5
```

## Course

Software Construction, Lab 10 (Version Control), Bahria University Karachi Campus.
