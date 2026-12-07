// Module 6 - Working with Strings
using CSharpFundamentals.Shared;
using Module06.Strings;

DemoRunner.Run("Module 6 - Working with Strings", new (string, Action)[]
{
    ("A small recap on strings", Utilities.UsingSimpleStrings),
    ("Manipulating and concatenating strings, interpolation", Utilities.ManipulatingStrings),
    ("Escape characters and verbatim strings", Utilities.UsingEscapeCharacters),
    ("Comparing strings", Utilities.UsingStringEquality),
    ("Parsing strings into other types with Parse and TryParse", Utilities.ParsingStrings),
}, args);
