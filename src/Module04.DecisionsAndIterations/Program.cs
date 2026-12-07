// Module 4 - Adding Decision and Iteration Statements in C#
using CSharpFundamentals.Shared;
using Module04.DecisionsAndIterations;

DemoRunner.Run("Module 4 - Decisions and Iterations", new (string, Action)[]
{
    ("Relational and Boolean logical operators", Demos.BooleanOperators),
    ("if / else: can the candidate apply?", Demos.IfStatements),
    ("Adding multiple conditions with else if", Demos.ElseIf),
    ("switch with relational patterns", Demos.SwitchOnAge),
    ("switch on a string: a simple menu", Demos.SwitchMenu),
    ("while loops and nested loops", Demos.WhileLoops),
    ("Menu with a while loop until 99 is entered", Demos.WhileMenu),
    ("do-while: always runs at least once", Demos.DoWhile),
    ("for loops", Demos.ForLoops),
    ("break and continue", Demos.BreakAndContinue),
}, args);
