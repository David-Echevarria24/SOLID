# SOLID Principles

This repository demonstrates the **SOLID** principles of object-oriented programming through C# examples. Each principle is illustrated with both bad and good examples to show the difference between violating and following these fundamental design principles.

## What are SOLID Principles?

SOLID is an acronym for five design principles that help make software designs more understandable, flexible, and maintainable:

- **S** - Single Responsibility Principle (SRP)
- **O** - Open/Closed Principle (OCP)
- **L** - Liskov Substitution Principle (LSP)
- **I** - Interface Segregation Principle (ISP)
- **D** - Dependency Inversion Principle (DIP)

## Project Structure

```
SOLIDPREP/
├── Program.cs              # Main entry point
├── SRP.BadExample.cs       # SRP violation example
├── SRP.GoodExample.cs      # SRP proper implementation
├── OCP.BadExample.cs       # OCP violation example
├── OCP.GoodExample.cs      # OCP proper implementation
├── LSP.BadExample.cs       # LSP violation example
├── LSP.GoodExample.cs      # LSP proper implementation
├── ISP.BadExample.cs       # ISP violation example
├── ISP.GoodExample.cs      # ISP proper implementation
└── SOLIDPREP.csproj        # Project file
```

## Principles Explained

### 1. Single Responsibility Principle (SRP)
> "A class should have only one reason to change."

**Bad Example (`SRP.BadExample.cs`)**:
- The `UserManager` class handles both user creation AND logging
- This violates SRP because the class has two responsibilities
- Changes to logging logic would require modifying the UserManager class

**Good Example (`SRP.GoodExample.cs`)**:
- Separates concerns: `UserManager` handles user operations, `Logger` handles logging
- Each class has a single, well-defined responsibility
- Changes to logging don't affect user management logic

### 2. Open/Closed Principle (OCP)
> "Software entities should be open for extension but closed for modification."

**Bad Example (`OCP.BadExample.cs`)**:
- Adding new payment methods requires modifying the existing `ProcessPayment` method
- The class is not closed for modification when extending functionality
- Violates OCP by requiring changes to existing code for new features

**Good Example (`OCP.GoodExample.cs`)**:
- Uses abstract base class and inheritance for extensibility
- New payment processors can be added without modifying existing code
- Follows OCP by being open for extension, closed for modification

### 3. Liskov Substitution Principle (LSP)
> "Objects of a superclass should be replaceable with objects of a subclass without breaking the application."

**Bad Example (`LSP.BadExample.cs`)**:
- `Penguin` class throws an exception when `Fly()` is called
- Violates LSP because you can't safely substitute a `Penguin` for a `Bird`
- The substitution breaks the expected behavior

**Good Example (`LSP.GoodExample.cs`)**:
- Uses interface segregation to separate flying and non-flying birds
- `Penguin` only implements `IBird`, while `Sparrow` implements `IFlyingBird`
- Substitution works correctly within the appropriate interface contracts

### 4. Interface Segregation Principle (ISP)
> "Clients should not be forced to depend on interfaces they don't use."

**Bad Example (`ISP.BadExample.cs`)**:
- `IWorker` interface forces all implementations to have both `Work()` and `Eat()` methods
- `Robot` class is forced to implement `Eat()` method it doesn't need
- Violates ISP by creating unnecessary dependencies

**Good Example (`ISP.GoodExample.cs`)**:
- Splits the interface into `IWork` and `IEat`
- Classes implement only the interfaces they actually need
- `Human` implements both, `Robot` implements only `IWork`

### 5. Dependency Inversion Principle (DIP)
> "High-level modules should not depend on low-level modules. Both should depend on abstractions."

*Note: This repository currently focuses on the first four SOLID principles. The Dependency Inversion Principle implementation will be added in future updates.*

## How to Run

1. Make sure you have .NET 8.0 installed
2. Navigate to the SOLIDPREP folder
3. Run the project:
   ```bash
   dotnet run
   ```

## Learning Objectives

After studying these examples, you should understand:

- Why following SOLID principles leads to more maintainable code
- How to identify violations of each principle
- Practical techniques for refactoring code to follow SOLID principles
- The relationship between SOLID principles and good software design

## Key Takeaways

- **SRP**: Keep classes focused on a single responsibility
- **OCP**: Design for extension without modification
- **LSP**: Ensure proper inheritance relationships
- **ISP**: Create focused, cohesive interfaces
- **DIP**: Depend on abstractions, not concretions

## Contributing

Feel free to contribute additional examples or improvements to existing ones. When adding new examples, please:

1. Include both bad and good examples
2. Add clear comments explaining the principle violation/adherence
3. Update this README with descriptions of your examples

## License

This project is for educational purposes. Feel free to use and modify for learning about SOLID principles.