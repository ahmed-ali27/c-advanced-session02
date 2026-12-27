using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ShopMaster
{
    public class ProductService
    {
        public List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();

            foreach (var item in products)
            {
                if (filter(item))
                {
                    result.Add(item);

                }
            }
            return result;
        }


        public void PrintReport(List<Product> productt, Action<Product> action)
        {
            foreach (var item in productt)
            {
                action(item);
            }

        }

        public List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new List<string>();
            foreach (var item in products)
            {
                result.Add(transform(item));
            }
            return result;
        }

        public List<Product> FilterProducts(List<Product> product, Predicate<Product> filtering)
        {
            List<Product> result = new List<Product>();

            foreach (var item in product)
            {
                if (filtering(item))
                {

                    result.Add(item);

                }

            }
            return result;
        }
    }
}
