using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities.Products;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Application.Mapping
{
    public class PictureUrlResolver(IConfiguration configuration) : IValueResolver<Product, ProductDto, string>
    {
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source.PictureUrl))
                return string.Empty;

            var baseUrl = configuration["BaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
                return source.PictureUrl;

            return $"{baseUrl.TrimEnd('/')}/{source.PictureUrl.TrimStart('/')}";
        }
    }
}
