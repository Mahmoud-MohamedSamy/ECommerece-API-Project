using ECommerce.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ECommerce.Domain.Entities.Products
{
    public class Product : BaseEntity<int>
    {
        public String Name { get; set; } = default!;
        public String Description { get; set; } = default!;
        public String PictureUrl { get; set; } = default!;
        public Decimal Price { get; set; } = default!;
        public ProductBrand ProductBrand { get; set; } = default!;
        public int BrandId { get; set; }
        public ProductType ProductType { get; set; } = default!;
        public int TypeId { get; set; }
    }
}
