# sams-csharp-fundamentals

C# Fundamentals course code and exercises.

Runnable C# code for every module of the **C# Fundamentals** course (Gill Cleeren), plus a set of
exercises with unit tests and reference solutions. The course was built with C# 12 / .NET 8 and applies to C# 10–13 / .NET 6–9.

The running example is the course's **Bethany's Pie Shop HRM** application, which grows module by module.

## Requirements

- .NET 8 SDK (`dotnet --list-sdks`)
- Visual Studio 2022, or VS Code with the C# Dev Kit, or just the CLI

## Getting started

```bash
git clone https://github.com/sam4adams/sams-csharp-fundamentals.git
cd sams-csharp-fundamentals
dotnet build
```

## Layout

```
sams-csharp-fundamentals/
├── CSharpFundamentals.sln
├── src/
│   ├── Module02.GettingStarted           Hello world, Console.ReadLine, the CLI and the debugger
│   ├── Module03.CSharpSyntax             statements, comments, built-in types, const, operators,
│   │                                     int/char members, DateTime/DateOnly/TimeSpan, casts, var
│   ├── Module04.DecisionsAndIterations   bool operators, if/else if, switch patterns,
│   │                                     while, do-while, for, break/continue
│   ├── Module05.Methods                  methods, helper file, overloading, scope, optional
│   │                                     parameters, named arguments, expression bodies, Main
│   ├── Module06.Strings                  string methods, concatenation, string.Format,
│   │                                     interpolation, escaping, verbatim, equality, Parse/TryParse
│   ├── Module07.ClassesAndObjects        Employee class, fields, methods, constructors,
│   │                                     constructor chaining, target-typed new, primary constructors
│   ├── Module08.ValueAndReferenceTypes   stack vs heap, ref, out, string immutability,
│   │                                     StringBuilder, global usings, enum, struct
│   ├── Module09.MoreWithClasses          namespaces, static data, null, nullable value types,
│   │                                     garbage collection, class library, records
│   ├── Module10.ArraysAndLists           arrays, Array.Sort/Reverse/CopyTo, List<T>
│   ├── Module11.ObjectOrientation        properties/encapsulation, inheritance, protected,
│   │                                     composition, virtual/override, interfaces
│   ├── BethanysPieShopHRM                final app (modules 11–14): menu, file save/load, exceptions
│   ├── BethanysPieShopHRM.Logic          class library used in module 9 (WageCalculations)
│   └── Shared/                           tiny demo menu + input helper linked into each module app
├── tests/
│   └── BethanysPieShopHRM.Tests          module 12: xUnit tests (Arrange / Act / Assert)
└── exercises/
    ├── Exercises                         YOUR code: stubs with TODOs (modules 3–11, 13, 14)
    ├── Exercises.Solutions               reference solutions
    └── Exercises.Tests                   xUnit tests for the exercises
```

## Running the demos

Each module is a console app with a menu of the demos from the slides:

```bash
dotnet run --project src/Module04.DecisionsAndIterations          # interactive menu
dotnet run --project src/Module04.DecisionsAndIterations -- 4     # run demo 4 only
dotnet run --project src/Module04.DecisionsAndIterations -- all   # run every demo
```

Demos that ask for input show a default value; just press Enter to use it.

The final application:

```bash
dotnet run --project src/BethanysPieShopHRM
```

It saves employees to `%LOCALAPPDATA%\BethanysPieShopHRM\employees.txt` (the course uses `D:\data\BethanysPieShopHRM\`).

## Module 12 — testing

```bash
dotnet test tests/BethanysPieShopHRM.Tests
```

Debugging practice: in `src/BethanysPieShopHRM/Program.cs`, set a breakpoint (F9) in `RegisterHoursDemo`,
start with F5, pick menu option 6, and step with F10 / F11 / Shift+F11.

## Exercises

The exercises are extra practice for each module. They are not from the course itself, but each one only uses what that module teaches.

1. Open `exercises/Exercises/ModuleXX_*.cs`, read the `TODO` and replace `throw new NotImplementedException()`.
2. Run the tests (all of them fail until you solve the exercises):

   ```bash
   dotnet test exercises/Exercises.Tests
   dotnet test exercises/Exercises.Tests --filter "FullyQualifiedName~Module04"   # one module only
   ```

3. Stuck? Compare with `exercises/Exercises.Solutions`, or prove the solutions pass:

   ```bash
   dotnet test exercises/Exercises.Tests -p:UseSolutions=true
   ```

| Module | Exercises |
|---|---|
| 3 Syntax | Celsius → Fahrenheit, explicit cast, days between dates, char checks |
| 4 Decisions & loops | switch with relational patterns, sum with `for`, FizzBuzz, count digits with `while` |
| 5 Methods | overloads, optional parameters, expression-bodied method |
| 6 Strings | employee id, interpolation, case-insensitive compare, `TryParse`, initials with `Substring` |
| 7 Classes | `PieOrder` class: fields, constructors, chaining, methods |
| 8 Value/reference types | `ref` swap, `out` remainder, `StringBuilder`, enum, struct |
| 9 More with classes | static counter, `??`, null checks, class → record |
| 10 Arrays & lists | max, reversed copy, remove duplicates, average |
| 11 Object orientation | encapsulated property, `virtual`/`override` shapes, `IPayable` interface |
| 13 Files | save/load a list of names, count matching lines |
| 14 Exceptions | `try`/`catch` with specific exceptions, `finally` |

Running `dotnet test` at the repo root runs both test projects, so it shows exercise failures until you solve them.

## Differences from the original course code

- The prebuilt `BethanysPieShopHRM.Logic.dll` is replaced by the `BethanysPieShopHRM.Logic` project, with the same class and method names.
- JSON serialization uses the built-in `System.Text.Json` instead of the Newtonsoft.Json NuGet package.
- Two bugs in the course code are fixed: the `HourlyRate` setter checked the old value instead of `value`, and `PerformWork` added one extra hour.
- Dates and numbers in the employee file are written with the invariant culture, so the file loads correctly whatever the machine's region settings.
- Loading an employee by an ID that doesn't exist now also catches `ArgumentOutOfRangeException`.
