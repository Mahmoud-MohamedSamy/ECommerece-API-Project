using System.Text.Json.Serialization;

namespace ECommerce.Application.DTOs
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProductSortingOptions
    {
        NameAsc = 0,
        NameDesc = 1,
        PriceAsc = 2,
        PriceDesc = 3
    }
}
