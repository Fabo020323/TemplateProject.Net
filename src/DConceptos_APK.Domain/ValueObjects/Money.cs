namespace DConceptos_APK.Domain.ValueObjects;

using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Exceptions;

public class Money : ValueObject
{

    public decimal Amount { get; }
    //USD, EUR, etc.
    public string Currency { get; }

   
    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Create(decimal amount, string currency)
    {
        // Validación: Amount no puede ser negativo
        if (amount < 0)
            throw new InvalidValueException("NEGATIVE_AMOUNT",
                         "La cantidad de dinero no puede ser negativa");

        // Validación: Currency es requerida
        if (string.IsNullOrWhiteSpace(currency))
            throw new InvalidValueException("INVALID_CURRENCY",
                         "La moneda es requerida");

        // Validación: Currency debe ser 3 caracteres (ISO 4217)
        if (currency.Length != 3)
            throw new InvalidValueException("INVALID_CURRENCY_FORMAT",
                         "La moneda debe ser código ISO de 3 letras (ej: USD, EUR)");

        return new Money(amount, currency.ToUpperInvariant());
    }

    /// <summary>
    /// Crea Money en dólares estadounidenses.
    /// </summary>
    public static Money FromUSD(decimal amount)
    {
        return Create(amount, "USD");
    }

    /// <summary>
    /// Money con valor cero en la moneda especificada.
    /// </summary>
    public static Money Zero(string currency) => new(0, currency);

    /// <summary>
    /// Suma dos cantidades de dinero.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Si las monedas son diferentes
    /// </exception>
    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException(
                $"No se puede sumar {other.Currency} a {Currency}. " +
                $"Las monedas deben ser iguales.");

        return new Money(Amount + other.Amount, Currency);
    }

    /// <summary>
    /// Resta dos cantidades de dinero.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Si las monedas son diferentes o si el resultado sería negativo
    /// </exception>
    public Money Subtract(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException(
                $"No se puede restar {other.Currency} de {Currency}");

        var result = Amount - other.Amount;

        if (result < 0)
            throw new InvalidOperationException(
                "El resultado de la resta no puede ser negativo");

        return new Money(result, Currency);
    }

    /// <summary>
    /// Multiplica la cantidad por un factor.
    /// </summary>
    public Money Multiply(decimal factor)
    {
        if (factor < 0)
            throw new ArgumentException("Factor no puede ser negativo", nameof(factor));

        return new Money(Amount * factor, Currency);
    }

    /// <summary>
    /// Verifica si esta cantidad es mayor que otra.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Si las monedas son diferentes
    /// </exception>
    public bool IsGreaterThan(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException(
                "No se pueden comparar monedas diferentes");

        return Amount > other.Amount;
    }

    /// <summary>
    /// Verifica si esta cantidad es menor que otra.
    /// </summary>
    public bool IsLessThan(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException(
                "No se pueden comparar monedas diferentes");

        return Amount < other.Amount;
    }

    /// <summary>
    /// Componentes para igualdad del Value Object.
    /// </summary>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    /// <summary>
    /// Representación en cadena del dinero.
    /// </summary>
    public override string ToString() => $"{Amount:N2} {Currency}";
}
