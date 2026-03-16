using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_1
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

        public override string ToString()
        {
            return $"{Id,-5} | {Name,-20} | {Price,10:N0} | {Category}";
        }
    }

    class Program
    {

        static void Main(string[] args)
        {   
            Console.OutputEncoding = Encoding.UTF8;
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop Dell XPS", Price = 1500, Category = "Electronics" },
                new Product { Id = 2, Name = "Chuột Logitech", Price = 25, Category = "Accessories" },
                new Product { Id = 3, Name = "Bàn phím Cơ", Price = 120, Category = "Accessories" },
                new Product { Id = 4, Name = "Màn hình Samsung 4K", Price = 800, Category = "Electronics" },
                new Product { Id = 5, Name = "iPhone 15 Pro", Price = 1100, Category = "Mobile" },
                new Product { Id = 6, Name = "Cáp sạc USB-C", Price = 15, Category = "Accessories" }
            };

            Console.WriteLine("--- DANH SÁCH SẢN PHẨM BAN ĐẦU ---");
            products.ForEach(p => Console.WriteLine(p));

            // Bài 3: LINQ
            Console.WriteLine("\n1. Sản phẩm có giá > 500:");
            var highPrice = products.Where(p => p.Price > 500);
            foreach (var p in highPrice) Console.WriteLine(p);

            Console.WriteLine("\n2. Sắp xếp theo Price tăng dần:");
            var sorted = products.OrderBy(p => p.Price);
            foreach (var p in sorted) Console.WriteLine(p);

            Console.WriteLine("\n3. Lấy 3 sản phẩm rẻ nhất:");
            var top3Cheapest = products.OrderBy(p => p.Price).Take(3);
            foreach (var p in top3Cheapest) Console.WriteLine(p);

            Console.WriteLine("\n4. Tìm kiếm sản phẩm theo tên:");
            Console.Write("Nhập tên cần tìm: ");
            string keyword = Console.ReadLine();
            var searchResult = products.Where(p => p.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
            if (searchResult.Any())
                foreach (var p in searchResult) Console.WriteLine(p);
            else
                Console.WriteLine("Không tìm thấy sản phẩm nào.");

            // Bài 4: Thống kê
            Console.WriteLine("\n--- THỐNG KÊ ---");
            decimal totalValue = products.Sum(p => p.Price);
            decimal avgPrice = products.Average(p => p.Price);

            Console.WriteLine($"Tổng giá trị tất cả sản phẩm: {totalValue:N0}");
            Console.WriteLine($"Giá trung bình sản phẩm:     {avgPrice:N2}");

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
