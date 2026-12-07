// Module 3 - Learning the C# Syntax
using CSharpFundamentals.Shared;
using Module03.CSharpSyntax;

DemoRunner.Run("Module 3 - Learning the C# Syntax", new (string, Action)[]
{
    ("Essential building blocks: statements, identifiers, comments, variables", Demos.BuildingBlocks),
    ("Working with primitive types", Demos.PrimitiveTypes),
    ("Using constant values", Demos.Constants),
    ("Creating strings", Demos.CreatingStrings),
    ("Using operators and default values", Demos.Operators),
    ("Working with members of int and char", Demos.MembersOfIntAndChar),
    ("Working with DateTime, DateOnly and TimeSpan", Demos.DateAndTime),
    ("Converting between types", Demos.Conversions),
    ("Using var (implicit typing)", Demos.ImplicitTyping),
}, args);
