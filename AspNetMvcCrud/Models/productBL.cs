namespace AspNetMvcCrud.Models
{
    public class productBL
    {
        List<product> products;
        public productBL()
        {
            products = new List<product>();
            products.Add(new product()
            {
                Id = 1,
                Name = "yogurt",
                Address = "Alex",
                ImgUrl = "item1.jpg",
                Price = 2000,

            });
            products.Add(new product()
            {
                Id = 2,
                Name = "milk",
                Address = "sohag",
                ImgUrl = "item2.jpg",
                Price = 4000,

            });
            products.Add(new product()
            {
                Id = 3,
                Name = "chocolate",
                Address = "assuit",
                ImgUrl = "item4.jpg",
                Price = 4000,

            });
            products.Add(new product()
            {
                Id = 4,
                Name = "bread",
                Address = "cairo",
                ImgUrl = "item3.jpg",
                Price = 5000,

            });
        }

        public List<product> GetAll()
        {
           return products;
        }


    }
}
