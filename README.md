# C# SOLID: Print Shop (ISP and DIP)

Solution to the Print Shop task from my SOLID Part 2 lecture (Principles of Software Design, Lotus University). Single file: `5-Program.cs`.

## The problem

One big `IMachine` interface forced `BasicPrinter` to have an empty `Scan()`, and `PrintShop` created its printer with `new`.

## The fix

- **ISP (Interface Segregation):** `IMachine` is split into `IPrinter` and `IScanner`. `BasicPrinter` only prints. `PhotoCopier` implements both.
- **DIP (Dependency Inversion):** `PrintShop` and `ScanDesk` get their device through the constructor. There is no `new` inside them.
- `PhotoCopier` was added without changing `PrintShop`, `ScanDesk` or `BasicPrinter`.
- `new ScanDesk(basic)` does not compile, because `BasicPrinter` is not an `IScanner`.

## Output

```
Printing Homework.pdf
Copier printing Report.pdf
Copier scanning ID card
```

## How to run

Needs the .NET SDK.

```
dotnet new console
# replace Program.cs with 5-Program.cs from this folder
dotnet run
```
