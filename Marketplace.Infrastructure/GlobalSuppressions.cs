using System.Diagnostics.CodeAnalysis;

// Приховуємо всі nullable warnings для Infrastructure проєкту
[assembly: SuppressMessage("Compiler", "CS8618:Non-nullable field must contain a non-null value when exiting constructor", Justification = "Entity Framework")]
[assembly: SuppressMessage("Compiler", "CS8625:Cannot convert null literal to non-nullable reference type", Justification = "Entity Framework")]
[assembly: SuppressMessage("Compiler", "CS8629:Nullable value type may be null", Justification = "Database operations")]
[assembly: SuppressMessage("Compiler", "CS8604:Possible null reference argument", Justification = "Database operations")]
[assembly: SuppressMessage("Compiler", "CS8602:Dereference of a possibly null reference", Justification = "Database operations")]
