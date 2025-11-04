using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.Arm;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Linq;
using LINQ_Ass_1.Data;
using static LINQ_Ass_1.Data.ListGenerator;
namespace LINQ_Ass_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Linq Ass 1
            //******************LINQ - Restriction Operators************************
            Console.WriteLine("******************LINQ - Restriction Operators************************");
            ////1.Find all products that are out of stock.
            //Method syntax [fluent]
            var ProductsOutOfStock1 = ProductList?.Where(P => P.UnitsInStock == 0);
            //Query syntax 
            var ProductsOutOfStock2 = from p in ProductList
                                      where p.UnitsInStock == 0
                                      select p;

            foreach (var product in ProductsOutOfStock1 ?? Enumerable.Empty<object>()) Console.WriteLine(product);

            Console.WriteLine("*****************************");

            ////2.Find all products that are in stock and cost more than 3.00 per unit.
            //Method syntax [fluent]
            var ProductsInStock1 = ProductList?.Where(P => P.UnitsInStock > 0 && P.UnitPrice > 3.00m);
            //Query syntax
            var ProductsInStock2 = from p in ProductList
                                   where p.UnitsInStock > 0 && p.UnitPrice > 3.00m
                                   select p;

            foreach (var product in ProductsInStock1 ?? Enumerable.Empty<object>()) Console.WriteLine(product);
            Console.WriteLine("*****************************");
            //3.Returns digits whose name is shorter than their value.
            String[] Arr1 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //Method syntax 
            var result = Arr1.Where((E, I) => E.Length < I);
            foreach (var number in result) Console.WriteLine(number);
            Console.WriteLine("*****************************");



            //*******************LINQ - Ordering Operators****************
            Console.WriteLine("*******************LINQ - Ordering Operators****************");
            //1.Sort a list of products by name
            var result1 = ProductList.OrderBy(p => p.ProductName);

            foreach (var product in result1) Console.WriteLine(product);
            Console.WriteLine("*****************************");

            //2.Uses a custom comparer to do a case -insensitive sort of the words in an array.
            String[] Arr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var result2 = Arr2.OrderBy(s => s, StringComparer.OrdinalIgnoreCase);
            foreach (var word in result2) Console.WriteLine(word);
            Console.WriteLine("*****************************");

            //3.Sort a list of products by units in stock from highest to lowest.
            var result3 = ProductList.OrderByDescending(P => P.UnitsInStock);
            foreach (var i in result3) Console.WriteLine(i);
            Console.WriteLine("*****************************");

            //4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            string[] Arr3 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var result4 = Arr3.OrderBy(s => s.Length).ThenBy(s => s);
            foreach (var s in result4) Console.WriteLine(s);
            Console.WriteLine("*****************************");
            //5.Sort first by-word length and then by a case -insensitive sort of the words in an array.
            String[] Arr4 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result5 = Arr4.OrderBy(word => word.Length).ThenBy(word => word, StringComparer.OrdinalIgnoreCase);
            foreach (var w in result5) Console.WriteLine(w);
            Console.WriteLine("*****************************");

            //6.Sort a list of products, first by category, and then by unit price, from highest to lowest.
            var result6 = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            foreach (var p in result6) Console.WriteLine(p);
            Console.WriteLine("*****************************");

            //7.Sort first by-word length and then by a case -insensitive descending sort of the words in an array.
            String[] Arr5 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result7 = Arr5.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var p in result7) Console.WriteLine(p);
            Console.WriteLine("*****************************");
            //8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            string[] Arr6 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result8 = Arr6.Where(s => s[1] == 'i').Reverse();
            foreach (var s in result8) Console.WriteLine(s);
            Console.WriteLine("*****************************");


            //***************LINQ – Transformation Operators*****************
            Console.WriteLine("***************LINQ – Transformation Operators*****************");


            //1.Return a sequence of just the names of a list of products.
            var ProductsName = ProductList.Select(P => P.ProductName);
            foreach (var p in ProductsName) Console.WriteLine(p);
            Console.WriteLine("*****************************");

            //2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var sequence0 = words.Select(w => new
            {
                lower = w.ToLower(),
                upper = w.ToUpper()
            });
            foreach (var w in sequence0) Console.WriteLine(w);
            Console.WriteLine("*****************************");

            //3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            var sequence1 = ProductList.Select(p => new
            {
                p.ProductName,
                Price = p.UnitPrice
            });
            foreach (var w in sequence1) Console.WriteLine(w);
            Console.WriteLine("*****************************");

            //4.Determine if the value of int in an array matches their position in the array.
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var Match = Arr.Select((E, I) => new
            {
                value = E,
                match = (E == I)
            });
            Console.WriteLine("Number: In-Place?");
            foreach (var e in Match) Console.WriteLine($"{e.value}: {e.match}");
            Console.WriteLine("*****************************");

            // **//5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var ListLess = from a in numbersA
                           from b in numbersB
                           where a < b
                           select (a, b);
            foreach (var i in ListLess) Console.WriteLine(i);
            Console.WriteLine("*****************************");

            //6. Select all orders where the order total is less than 500.00.
            var Ans = CustomerList?.SelectMany(c => c.Orders)
                .Where(o => o.Total > 500.00m);
            foreach (var j in Ans) Console.WriteLine(j);
            //Console.WriteLine("***************************");
            ////Ans = from c in CustomerList
            ////      from o in c.Orders
            ////      where o.Total > 500.00m
            ////      select o;
            ////foreach (var j in Ans) Console.WriteLine(j);
            Console.WriteLine("*****************************");

            //7. Select all orders where the order was made in 1998 or later.
            var Answer = CustomerList?.SelectMany(c => c.Orders)
               .Where(o => o.OrderDate.Year >= 1998);
            foreach (var j in Answer) Console.WriteLine(j);

            Console.WriteLine("*****************************");



            #endregion


            #region Linq Ass 2
            //*******************LINQ - Element Operators*******************
            Console.WriteLine("*******************LINQ - Element Operators*******************");

            //1. Get first Product out of Stock 
            var product1 = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(product1);
            Console.WriteLine("*****************************");

            //2. Return the first product whose Price > 1000
            var product2 = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(product2);
            Console.WriteLine("*****************************");

            //3. Retrieve the second number greater than 5 
            int[] Arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var num = Arr1.Where(n => n > 5).ElementAt(1);
            Console.WriteLine(num);
            Console.WriteLine("*****************************");


            //*******************LINQ - Aggregate Operators*******************
            Console.WriteLine("*******************LINQ - Aggregate Operators*******************");

            //1. Count odd numbers in array
            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var countOfOddNumber = Arr2.Count(n => n % 2 != 0);
            Console.WriteLine(countOfOddNumber);
            Console.WriteLine("*****************************");

            //2. Number of orders per customer (no group by)
            var aggResult1 = CustomerList.Select(c => new
            {
                Customer = c.CustomerName,
                NumberOfOrders = c.Orders.Count()
            });
            Printer<dynamic>.Print(aggResult1);
            Console.WriteLine("*****************************");

            //3. Number of products per category
            var aggResult2 = ProductList.Select(p => new
            {
                Category = p.Category,
                NumberOfProduct = ProductList.Count(pr => pr.Category == p.Category)
            }).Distinct().ToList();
            Printer<dynamic>.Print(aggResult2);
            Console.WriteLine("*****************************");

            //4. Total sum of numbers
            var sum = Arr2.Sum();
            Console.WriteLine(sum);
            Console.WriteLine("*****************************");

            //5. Total number of characters in dictionary file
            var words = File.ReadAllLines("dictionary_english.txt");
            var totalChars = words.Sum(w => w.Length);
            Console.WriteLine(totalChars);
            Console.WriteLine("*****************************");

            //6. Shortest word length
            int minLen = words.Min(w => w.Length);
            Console.WriteLine(minLen);
            Console.WriteLine("*****************************");

            //7. Longest word length
            int maxLen = words.Max(w => w.Length);
            Console.WriteLine(maxLen);
            Console.WriteLine("*****************************");

            //8. Average word length
            double avgLen = words.Average(w => w.Length);
            Console.WriteLine(avgLen);
            Console.WriteLine("*****************************");

            //9. Total units in stock for each category
            var totalUnits = ProductList.GroupBy(p => p.Category)
                                        .Select(pc => new
                                        {
                                            Category = pc.Key,
                                            TotalUnits = pc.Sum(p => p.UnitsInStock)
                                        });
            Printer<dynamic>.Print(totalUnits);
            Console.WriteLine("*****************************");

            //10. Cheapest price per category
            var cheapestPrice = ProductList.GroupBy(p => p.Category)
                                           .Select(pc => new
                                           {
                                               Category = pc.Key,
                                               CheapestProduct = pc.Min(pr => pr.UnitPrice)
                                           });
            Printer<dynamic>.Print(cheapestPrice);
            Console.WriteLine("*****************************");

            //11. Products with cheapest price (using let)
            var cheapestProducts = from p in ProductList
                                   group p by p.Category into pc
                                   let cheapest = pc.Where(p => p.UnitPrice == pc.Min(p => p.UnitPrice))
                                   select cheapest;
            foreach (var item in cheapestProducts)
            {
                foreach (var product in item)
                    Console.WriteLine($"Category : {product.Category} , Name : {product.ProductName}, Price : {product.UnitPrice}");
            }
            Console.WriteLine("*****************************");

            //12. Most expensive price per category
            var expensivePrice = ProductList.GroupBy(p => p.Category)
                                            .Select(pc => new
                                            {
                                                Category = pc.Key,
                                                MostExpensivePrice = pc.Max(pr => pr.UnitPrice)
                                            });
            Printer<dynamic>.Print(expensivePrice);
            Console.WriteLine("*****************************");

            //13. Products with most expensive price
            var expensiveProducts = ProductList.GroupBy(p => p.Category)
                                               .Select(pc => new
                                               {
                                                   Category = pc.Key,
                                                   Products = pc.Where(p => p.UnitPrice == pc.Max(pr => pr.UnitPrice))
                                               });
            foreach (var item in expensiveProducts)
            {
                Console.WriteLine($"Category : {item.Category}");
                foreach (var p in item.Products)
                    Console.WriteLine(p);
            }
            Console.WriteLine("*****************************");

            //14. Average price per category
            var avgPrice = ProductList.GroupBy(p => p.Category)
                                      .Select(pc => new
                                      {
                                          Category = pc.Key,
                                          AVGPrice = pc.Average(pr => pr.UnitPrice)
                                      });
            Printer<dynamic>.Print(avgPrice);
            Console.WriteLine("*****************************");


            //*******************LINQ - Set Operators*******************
            Console.WriteLine("*******************LINQ - Set Operators*******************");

            //1. Unique categories
            var categories = ProductList.Select(p => p.Category).Distinct().ToList();
            Printer<string>.Print(categories);
            Console.WriteLine("*****************************");

            //2. Unique first letters (Union)
            var unionResult = ProductList.Select(p => p.ProductName[0])
                                         .Union(CustomerList.Select(c => c.CustomerName[0]));
            Printer<char>.Print(unionResult);
            Console.WriteLine("*****************************");

            //3. Common first letters (Intersect)
            var intersectResult = ProductList.Select(p => p.ProductName[0])
                                             .Intersect(CustomerList.Select(c => c.CustomerName[0]));
            Printer<char>.Print(intersectResult);
            Console.WriteLine("*****************************");

            //4. First letters in products but not in customers (Except)
            var exceptResult = ProductList.Select(p => p.ProductName[0])
                                          .Except(CustomerList.Select(c => c.CustomerName[0]));
            Printer<char>.Print(exceptResult);
            Console.WriteLine("*****************************");

            //5. Last three characters in all names
            var concatResult = CustomerList.Select(c => c.CustomerName[^3..])
                                           .Concat(ProductList.Select(p => p.ProductName[^3..]));
            Printer<string>.Print(concatResult);
            Console.WriteLine("*****************************");


            //*******************LINQ - Partitioning Operators*******************
            Console.WriteLine("*******************LINQ - Partitioning Operators*******************");

            //1. First 3 orders from customers in WA
            var first3Orders = CustomerList.Where(c => c.Region == "WA")
                                           .SelectMany(c => c.Orders)
                                           .Take(3)
                                           .ToList();
            Printer<Order>.Print(first3Orders);
            Console.WriteLine("*****************************");

            //2. Skip first 2 orders from WA
            var skip2Orders = CustomerList.Where(c => c.Region == "WA")
                                          .SelectMany(c => c.Orders)
                                          .Skip(2)
                                          .ToList();
            Printer<Order>.Print(skip2Orders);
            Console.WriteLine("*****************************");

            //3. TakeWhile (num > index)
            int[] numbers1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var takeWhileResult = numbers1.TakeWhile((num, index) => num > index);
            Printer<int>.Print(takeWhileResult);
            Console.WriteLine("*****************************");

            //4. SkipWhile (first divisible by 3)
            int[] numbers2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var skipWhileResult1 = numbers2.SkipWhile(n => n % 3 != 0).ToList();
            Printer<int>.Print(skipWhileResult1);
            Console.WriteLine("*****************************");

            //5. SkipWhile (first less than position)
            var skipWhileResult2 = numbers2.SkipWhile((n, i) => n >= i);
            Printer<int>.Print(skipWhileResult2);
            Console.WriteLine("*****************************");


            //*******************LINQ - Quantifiers*******************
            Console.WriteLine("*******************LINQ - Quantifiers*******************");

            //1. Any word contains 'ei'
            var dictWords = File.ReadAllLines("dictionary_english.txt");
            bool hasEi = dictWords.Any(w => w.Contains("ei"));
            Console.WriteLine(hasEi);
            Console.WriteLine("*****************************");

            //2. Categories with at least one product out of stock
            var anyOutOfStock = ProductList.GroupBy(p => p.Category)
                                           .Where(p => p.Any(pr => pr.UnitsInStock == 0))
                                           .Select(pc => new
                                           {
                                               Category = pc.Key,
                                               Products = pc.ToList()
                                           });
            foreach (var item in anyOutOfStock)
            {
                Console.WriteLine(item.Category);
                foreach (var p in item.Products)
                    Console.WriteLine(p);
            }
            Console.WriteLine("*****************************");

            //3. Categories with all products in stock
            var allInStock = ProductList.GroupBy(p => p.Category)
                                        .Where(p => p.All(pr => pr.UnitsInStock > 0))
                                        .Select(pc => new
                                        {
                                            Category = pc.Key,
                                            Products = pc.ToList()
                                        });
            foreach (var item in allInStock)
            {
                Console.WriteLine(item.Category);
                foreach (var p in item.Products)
                    Console.WriteLine(p);
            }
            Console.WriteLine("*****************************");


            //*******************LINQ - Grouping Operators*******************
            Console.WriteLine("*******************LINQ - Grouping Operators*******************");

            //1. Group numbers by remainder when divided by 5
            List<int> numbers3 = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var groupByRemainder = numbers3.GroupBy(num => num % 5);
            foreach (var item in groupByRemainder)
            {
                Console.WriteLine($"Remainder : {item.Key}");
                foreach (var number in item)
                    Console.WriteLine(number);
            }
            Console.WriteLine("*****************************");

            //2. Group dictionary words by first letter
            var groupedWords = dictWords.GroupBy(w => w[0]);
            foreach (var item in groupedWords)
            {
                Console.WriteLine($"First Letter : {item.Key}");
                foreach (var word in item)
                    Console.WriteLine(word);
            }
            Console.WriteLine("*****************************");

            //3. Group words consisting of same characters
            string[] Arr4 = { "from", "salt", "earn", "last", "near", "form" };
            var customGroup = Arr4.GroupBy(w => w, new EqualityComparer());
            foreach (var item in customGroup)
            {
                Console.WriteLine($"Key : {item.Key}");
                foreach (var word in item)
                    Console.WriteLine(word);
            }
            Console.WriteLine("*****************************");

            #endregion

        }
    }
}
