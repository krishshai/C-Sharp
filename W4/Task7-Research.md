# Task 7 — How Constructors Help Software Development

**Name:** (tapaiko naam)
**Module:** CS6004NI Application Development — Week 4

## What a constructor does

A constructor is a special method that runs automatically when an object is
created with `new`. It has the same name as the class and no return type.
Its job is to put the object into a valid starting state before any other
code uses it.

## How constructors help

**1. Object initialization**
A constructor sets every field to a sensible value at the moment the object
is created. In my workshop, `new Player("Amina", 3, 100)` sets the name,
level and health in one line, so the object is ready to use immediately.

**2. Code reliability**
If a class only has a parameterized constructor, it becomes impossible to
create an object without the required data. The constructor can also reject
bad values (for example, throwing an exception for a negative balance). This
prevents "half-built" objects and bugs caused by forgotten default values
such as `0` or `null`.

**3. Maintainability**
All setup logic lives in one place. If the rules for creating an object
change, I update the constructor once instead of fixing every place in the
program where the object is created.

## Real-world use cases

1. **BankAccount** — needs an owner name and an opening balance. The
   constructor rejects a negative balance, so an invalid account can never exist.
2. **GameCharacter / Player** — needs a name, level and health so a character
   never appears in the game with zero health (like `Player` in Task 4).
3. **Database Connection** — needs a validated connection string before any
   query can run, so the program fails early with a clear error instead of later.
4. **HttpRequest** — needs a URL and method (GET/POST); optional headers get
   sensible defaults inside the constructor.

## Example

```csharp
public class BankAccount
{
    public string Owner;
    public decimal Balance;

    public BankAccount(string owner, decimal openingBalance)
    {
        if (openingBalance < 0)
        {
            throw new ArgumentException("Opening balance cannot be negative.");
        }
        Owner = owner;
        Balance = openingBalance;
    }
}
```

## Resources

- [Constructors (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors)
- [Classes and objects (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/objects)
- [Object-oriented programming (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/)
- Week 4 Lecture Notes — Section 7 (Constructors)