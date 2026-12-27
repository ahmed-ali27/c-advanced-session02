namespace ShopMaster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ProductList
            List<Product> catalog = new()
            {
                new Product {Id=1,
                    Name="lapTop",
                    Category="Electronics",
                    Price=1200,
                    Stock=10
                },
                new Product {
                    Id=2,
                    Name="Phone",
                    Category="Electronics",
                    Price=800,
                    Stock=25
                },
                new Product {
                    Id=3,
                    Name="T_shirt",
                    Category="Clothing",
                    Price=30,
                    Stock=100
                },
                new Product {
                    Id=4,
                    Name="Jeans",
                    Category="Clothing",
                    Price=60,
                    Stock=50
                },
                new Product {
                    Id=5,
                    Name="Chocolate",
                    Category="Food",
                    Price=5,
                    Stock=200
                },
                new Product {
                    Id=6,
                    Name="Coffee Bean",
                    Category="Food",
                    Price=15,
                    Stock=80
                },
                new Product {
                    Id=7,
                    Name="C#Book"
                    ,Category="Books",
                    Price=45,
                    Stock=30
                },
                new Product {
                    Id=8,
                    Name="Novel",
                    Category="Books",
                    Price=20,
                    Stock=60
                },
                new Product {
                    Id=9,
                    Name="HeadPhone",
                    Category="Electronics",
                    Price=150,
                    Stock=40
                },
                new Product {
                    Id=10,
                    Name="Jacket",
                    Category="Clothing",
                    Price=120,
                    Stock=15
                },
            };
            #endregion

            ProductService productService = new ProductService();

            #region Category
            var category = productService.SearchProducts(catalog, C => C.Category == "Electronics");
            Console.WriteLine("***** Electrical products only *****");
            foreach (var item in category)
            {
                Console.WriteLine($"NameProduct: {item.Name}");//lapTop | Phone| HeadPhone
            }
            #endregion

            #region Price
            var price = productService.SearchProducts(catalog, C => C.Price < 50);
            Console.WriteLine("***** Products that cost less than 50 *****");
            foreach (var item in price)
            {
                Console.WriteLine($"NameProduct: {item.Name} && PriceProduct: {item.Price}");
                //OUTPUT==> T_shirt &&  30|| Chocolate &&  5||Coffee Bean &&  15|| C#Book &&  45|| Novel &&  20
            }
            #endregion

            #region Stock
            var stock = productService.SearchProducts(catalog, C => C.Stock > 0);
            Console.WriteLine("***** Products with stock greater than zero *****");
            foreach (var item in stock)
            {
                Console.WriteLine($"NameProduct: {item.Name}");//outPut==> All Product
            }

            #endregion

            #region Clothing&&Price
            var clothing = productService.SearchProducts(catalog, C => C.Category == "Clothing" && C.Price < 100);
            Console.WriteLine("***** The products are clothing only, and their price is less than 100 *****");
            foreach (var item in clothing)
            {
                Console.WriteLine($"NameProduct:{item.Name} && price less than 100: {item.Price}");
                //outPut==>T_shirt && 30  || Jeans && 60
            }
            #endregion

            #region Short Report
            productService.PrintReport(catalog, action => Console.WriteLine($"{action.Name} - ${action.Price}"));
            productService.PrintReport(catalog, action => Console.WriteLine($"[{action.Category}] {action.Name} | Price: ${action.Price} | Stock: {action.Stock}"));
            #endregion

            #region TransformProducts

            Console.WriteLine("***** Summary List *****");

            var summaryList = productService.TransformProducts(catalog, product => $"{product.Name} (${product.Price})");

            foreach (var item in summaryList)
            {
                Console.WriteLine(item);
            }

            #endregion

            #region PriceLabels

            Console.WriteLine("**** Price Labels *****");

            var priceLabels = productService.TransformProducts(catalog, product => $"{product.Name}: {(product.Price > 100 ? "Expensive!" : "Affordable")}");

            foreach (var item in priceLabels)
            {
                Console.WriteLine(item);
            }

            #endregion

            #region Predicate
            var resultOutPut = productService.FilterProducts(catalog, filtering => filtering.Stock < 20);

            foreach (var item in resultOutPut)
            {
                Console.WriteLine($"[LOW STOCK] {item.Name}: only {item.Stock}Left! ");

            }
            #endregion


        }
    }
}
