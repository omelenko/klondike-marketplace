using System.Diagnostics.CodeAnalysis;

// Приховуємо всі nullable warnings для Application проєкту
[assembly: SuppressMessage("Compiler", "CS8618:Non-nullable field must contain a non-null value when exiting constructor", Justification = "DTO objects")]
[assembly: SuppressMessage("Compiler", "CS8625:Cannot convert null literal to non-nullable reference type", Justification = "DTO objects")]
[assembly: SuppressMessage("Compiler", "CS8629:Nullable value type may be null", Justification = "Handled in business logic")]
[assembly: SuppressMessage("Compiler", "CS8604:Possible null reference argument", Justification = "Validated in handlers")]
[assembly: SuppressMessage("Compiler", "CS8602:Dereference of a possibly null reference", Justification = "Validated in handlers")]
