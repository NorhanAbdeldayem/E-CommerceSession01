using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class Product:BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
        public decimal Price { get; set; }


        #region Product Type
        // Foreign Key
        public int TypeId { get; set; }
        // Navigation Property
        public ProductType ProductType { get; set; }
        #endregion
        #region Product Brand
        // Foreign Key
        public int BrandId { get; set; }
        // Navigation Property
        public ProductBrand ProductBrand { get; set; }
        #endregion
    }
}
