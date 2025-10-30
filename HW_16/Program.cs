using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.IO;
using System.Text.Unicode;

namespace HW_16
{
    internal class Program
    {
        static void Main(string[] args)        
        {
            int n = 5;
            string path = @"C:\Users\Admin\Documents\new\Products.json";

            Product[] products = new Product[n];

            // Ввод данных о товарах
            for (int i = 0; i < n; i++)
            {
                Product product = new Product();
                Console.WriteLine("Код товара: ");
                int code = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Название товара: ");
                string name = Console.ReadLine();
                Console.WriteLine("Цена товара: ");
                int price = Convert.ToInt32(Console.ReadLine());

                products[i] = new Product() { Code = code, Name = name, Price = price };
            }
                
            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
                WriteIndented = true
            };

            string jsonString = JsonSerializer.Serialize(products, options);

            using (StreamWriter sw = new StreamWriter(path))
            { 
                sw.WriteLine(jsonString);
            }
            Console.ReadKey();
        }
    }
}
