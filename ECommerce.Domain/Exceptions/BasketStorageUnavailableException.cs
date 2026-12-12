namespace ECommerce.Domain.Exceptions
{
    public class BasketStorageUnavailableException(string message, Exception innerException)
        : Exception(message, innerException)
    {
    }
}
