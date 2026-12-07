// Module 5 - Using Methods in C#
//
// This file uses top-level statements (C# 10+): the compiler generates the Main method for us.
// Before C# 10, the same program had to be written like this:
//
//     using System;
//     namespace BethanysPieShopHRM
//     {
//         internal class Program
//         {
//             static void Main(string[] args)
//             {
//                 Console.WriteLine("Hello World!");
//             }
//         }
//     }
//
// Both work; the course (and this repo) keeps using top-level statements for Program.cs.
using CSharpFundamentals.Shared;
using Module05.Methods;

DemoRunner.Run("Module 5 - Using Methods", new (string, Action)[]
{
    ("Creating, invoking and returning values from methods", Utilities.CreatingMethods),
    ("Method overloading", Utilities.UsingOverloading),
    ("Variable scope", Utilities.UsingScope),
    ("Optional parameters", Utilities.UsingOptionalParameters),
    ("Named arguments", Utilities.UsingNamedArguments),
    ("Expression-bodied methods", Utilities.UsingExpressionBodiedSyntax),
}, args);
