using System.Diagnostics.CodeAnalysis;

// Приховуємо всі nullable warnings для Presentation проєкту
[assembly: SuppressMessage("Compiler", "CS8618:Non-nullable field must contain a non-null value when exiting constructor", Justification = "Controller DTOs")]
[assembly: SuppressMessage("Compiler", "CS8625:Cannot convert null literal to non-nullable reference type", Justification = "Controller DTOs")]
[assembly: SuppressMessage("Compiler", "CS8629:Nullable value type may be null", Justification = "Validated in controllers")]
[assembly: SuppressMessage("Compiler", "CS8604:Possible null reference argument", Justification = "Validated in controllers")]
[assembly: SuppressMessage("Compiler", "CS8602:Dereference of a possibly null reference", Justification = "Validated in controllers")]
[assembly: SuppressMessage("Performance", "CS1998:This async method lacks 'await' operators", Justification = "Future async operations")]
[assembly: SuppressMessage("Usage", "ASP0014:Suggest using top level route registrations", Justification = "Legacy routing")]
[assembly: SuppressMessage("Usage", "ASP0019:Use IHeaderDictionary.Append or the indexer", Justification = "Middleware operations")]
[assembly: SuppressMessage("Reliability", "CA2022:Avoid inexact read with Stream.ReadAsync", Justification = "Middleware operations")]
