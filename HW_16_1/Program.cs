using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Text.Json;

namespace HW_16_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string jsonString = String.Empty;
            using (StreamReader sr = new StreamReader(@"C:\Users\Admin\Documents\new\Products.json"))
            {
                jsonString = sr.ReadToEnd();
            }
            Product[] product = JsonSerializer.Deserialize<Product[]>(jsonString);

            Product mostExpensive = product[0];
            for (int i = 1; i < product.Length; i++)
            {
                if (product[i].Price > mostExpensive.Price)
                {
                    mostExpensive = product[i];
                }
            }

            Console.WriteLine($"\nСамый дорогой товар: {mostExpensive.Name}");
            Console.WriteLine($"Код товара: {mostExpensive.Code}");
            Console.WriteLine($"Цена: {mostExpensive.Price}");
            Console.ReadKey();
        }
    }
}
