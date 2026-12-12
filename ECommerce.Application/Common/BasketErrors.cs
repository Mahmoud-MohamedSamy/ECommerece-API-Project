namespace ECommerce.Application.Common
{
    public static class BasketErrors
    {
        public static Error NotFound(string id)
            => Error.NotFound("Basket.NotFound", $"Basket with id '{id}' was not found.");

        public static Error InvalidId
            => Error.Validation("Basket.InvalidId", "The basket id is required.");

        public static Error SaveFailed
            => Error.Failure("Basket.SaveFailed", "The basket could not be saved.");

        public static Error StorageUnavailable
            => Error.Unavailable("Basket.StorageUnavailable", "The basket storage is currently unavailable. Please try again later.");
    }
}
