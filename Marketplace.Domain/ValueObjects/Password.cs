using Marketplace.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Marketplace.Domain.ValueObjects;
public class Password
{
    public string Value { get; init; }
    public Password(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Пароль не може бути пустим.");
        if (!IsValidPassword(value))
            throw new DomainException("Неправильний формат паролю.");

        Value = value;
    }

    public override string ToString() => "********"; // Не показуємо реальний пароль

    private static bool IsValidPassword(string password)
    {
        var hasNumber = new Regex(@"[0-9]+"); //мінімум одна цифра
        var hasUpperChar = new Regex(@"[A-Z]+"); //мінімум одна велика літера
        var hasMinimum8Chars = new Regex(@".{8,}"); //мінімум 8 символів

        var isValidated = hasNumber.IsMatch(password) && hasUpperChar.IsMatch(password) && hasMinimum8Chars.IsMatch(password);
        return isValidated;
    }
}
