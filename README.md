# C# and .NET Learning Repository

A week-by-week collection of lecture notes, guided workshops, and small console projects for learning C# and .NET. The material progresses from environment setup and basic syntax to object-oriented programming.

## Who this is for

This repository is intended for students learning C# and .NET, including readers who already know Java or another object-oriented language. Each week pairs explanations with exercises and runnable examples where available.

## Prerequisites

- .NET 10 SDK
- Visual Studio Code with the C# Dev Kit, Visual Studio, or another editor
- A terminal

Check that the SDK is installed:

```powershell
dotnet --version
```

For installation instructions, see [C# and .NET Setup](week1/CSharp-DotNet-Setup.md).

## Learning roadmap

| Week | Topics                                                                     | Learning material                                                                                                                                                                                                                                                            |
| ---- | -------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1    | C# and .NET introduction, setup, first programs                            | [Lecture notes](week1/Week%201%20Lecture%20Notes.md), [setup guide](week1/CSharp-DotNet-Setup.md), [syntax cheatsheet for Java programmers](week1/CSharp-Java-Syntax-Cheatsheet.md), [workshop](week1/Workshop%201%20-%20Personal%20Details%20and%20Motivational%20Quote.md) |
| 2    | C# syntax, variables, data types, strings, arrays, and generic collections | [Lecture notes](week2/Week%202%20Lecture%20Notes.md), [workshop](week2/Week%202%20Workshop%20-%20Variables%20and%20Datatypes.md)                                                                                                                                             |
| 3    | Operators, control flow, loops, and exception handling                     | [Lecture notes](week3/Week%203%20Lecture%20Notes.md), [workshop](week3/Week%203%20Workshop%20-%20Operators%2C%20Control%20Flow%20and%20Exception%20Handling.md), [project README](week3/README.md)                                                                           |
| 4    | Classes, objects, fields, methods, constructors, and debugging             | [Lecture notes](week4/Week%204%20Lecture%20Notes.md), [workshop](week4/Week%204%20Workshop%20-%20Class%20Object%20Method%20Constructor.md)                                                                                                                                   |
| 5    | Encapsulation, inheritance, polymorphism, and abstraction                  | [Lecture notes](week5/Week%205%20Lecture%20Notes.md), [workshop](week5/Week%205%20Workshop%20-%20OOP%20Principles.md)                                                                                                                                                        |

## Suggested study workflow

1. Read the lecture notes for a week.
2. Follow the matching workshop in order and attempt each task before reading its hint or solution.
3. Run the relevant console project and compare its output with the workshop's expected output.
4. Change values or extend the example, then build and run it again.
5. Use the Week 1 [C# and Java syntax cheatsheet](week1/CSharp-Java-Syntax-Cheatsheet.md) when translating familiar Java concepts.

## Repository structure

```text
week1/   Setup, C# introduction, syntax reference, and first exercises
week2/   Variables, data types, strings, arrays, and collections
week3/   Operators, control flow, and exception handling
week4/   Classes, methods, constructors, and debugging
week5/   Object-oriented programming principles
```

The lecture and workshop documents contain the detailed explanations, step-by-step activities, and expected results. Each runnable project targets .NET 10.
