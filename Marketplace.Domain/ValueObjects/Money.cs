using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Humanizer;

namespace Marketplace.Domain.ValueObjects;
public enum Currency
{
    UAH,
    USD,
    EUR
}
public class Money
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    public Money(decimal amount, Currency currency)
    {
        if (amount < 0)
            throw new ArgumentException("Сума не може бути від'ємною.", nameof(amount));

        Amount = amount;
        Currency = currency;
    }

    // Форматування з Humanizer
    public string ToHumanizedString()
    {
        return $"{Amount.ToString("N2")} {Currency}".Humanize();
    }

    public override string ToString()
    {
        return $"{Amount:F2} {Currency}";
    }
}
