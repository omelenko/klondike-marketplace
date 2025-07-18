using System.Diagnostics.CodeAnalysis;

// Приховуємо всі nullable warnings для Domain проєкту
[assembly: SuppressMessage("Compiler", "CS8618:Non-nullable field must contain a non-null value when exiting constructor", Justification = "Entity Framework")]
[assembly: SuppressMessage("Compiler", "CS8625:Cannot convert null literal to non-nullable reference type", Justification = "Entity Framework")]
[assembly: SuppressMessage("Compiler", "CS8765:Nullability of type of parameter doesn't match overridden member", Justification = "Value Objects")]
[assembly: SuppressMessage("Usage", "SYSLIB0051:This API supports obsolete formatter-based serialization", Justification = "Legacy support")]
