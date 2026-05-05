using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Exceptions;

namespace DConceptos_APK.Domain.Entities;

public class PriceConfiguration: BaseEntity
{
    public string Name { get; set; }
    public double Price { get; set; }

    private PriceConfiguration(string name, double price)
    {
        Name = name;
        Price = price;
    }

    public static PriceConfiguration Create(string name, double price)
    {
        return new PriceConfiguration(name, price);
    }

    public void UpdatePrice(double newPrice)
    {
        if (newPrice <= 0)
            throw new InvalidValueException("PRICE_CONFIGURATION_INVALID_PRICE", 
                "El precio debe ser mayor a 0");
        
        Price = newPrice;

    }

}