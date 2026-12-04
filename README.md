# Lab3Uml – Book Class (C# Console Application)

**Author:** Thibault Michaud
**Course:** Oriented Analysis and Design with UML – Lab 3 (individual)

## Description
A C# console application (.NET 8) that defines a `Book` class representing a book in a small library.
A book has properties (title, author, pages, price, availability) and methods to display its
information, borrow it, return it, apply a discount and estimate its reading time.

## Project setup (steps followed)
1. Created a new C# Console App named `Lab3Uml` (PascalCase, no spaces or special characters).
2. Replaced the top-level statements with the full classical C# template (`namespace` / `class Program` / `static void Main`).
3. Renamed the namespace from `MyApp` to `Lab3Uml` (same as the project folder name).
4. Added a new class `Book` in its own file `Book.cs`.

## How to run
- **Visual Studio:** open `Lab3Uml.sln`, then press **F5** (or Ctrl+F5).
- **Command line:** from the `Lab3Uml` folder run `dotnet run --project Lab3Uml`.

## UML Class Diagram

```mermaid
classDiagram
    class Book {
        -int bookCount$
        -double price
        +string Title
        +string Author
        +int Pages
        +bool IsAvailable
        +double Price
        +Book()
        +Book(title: string, author: string, pages: int, price: double)
        +DisplayInfo() void
        +Borrow(borrowerName: string) bool
        +Return() void
        +ApplyDiscount(percentage: double) double
        +ReadingTimeInMinutes(pagesPerHour: int = 30) int
        +GetBookCount()$ int
        +ToString() string
    }
    class Program {
        -Main(args: string[])$ void
    }
    Program ..> Book : uses
```

## Concepts demonstrated
| Concept | Where |
|---|---|
| Auto-implemented properties | `Title`, `Author`, `Pages` |
| Property with backing field + validation | `Price` (negative values are rejected) |
| Encapsulation (`private set`) | `IsAvailable` can only change through `Borrow()` / `Return()` |
| Default and parameterized constructors | `Book()` and `Book(title, author, pages, price)` |
| `void` methods | `DisplayInfo()`, `Return()` |
| Methods with parameters and return values | `Borrow()` returns `bool`, `ApplyDiscount()` returns `double` |
| Optional parameter | `ReadingTimeInMinutes(int pagesPerHour = 30)` |
| Static field and static method | `bookCount`, `GetBookCount()` |
| Method override | `ToString()` inherited from `Object` |
| Array of objects + `foreach` | `Book[] library` in `Main` |
