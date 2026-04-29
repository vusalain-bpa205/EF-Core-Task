using LiquorShop.Models.Common;

namespace LiquorShop.Models
{
    public class Product : BaseEntity
    {
        public string Brand { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
    }
}
