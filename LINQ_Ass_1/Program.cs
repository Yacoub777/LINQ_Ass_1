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

            foreach(var product in result1) Console.WriteLine(product);
            Console.WriteLine("*****************************");

            //2.Uses a custom comparer to do a case -insensitive sort of the words in an array.
            String[] Arr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var result2 = Arr2.OrderBy(s => s, StringComparer.OrdinalIgnoreCase);
            foreach(var  word in result2) Console.WriteLine(word);
            Console.WriteLine("*****************************");

            //3.Sort a list of products by units in stock from highest to lowest.
            var result3 = ProductList.OrderByDescending(P => P.UnitsInStock);
            foreach(var i in result3) Console.WriteLine(i);
            Console.WriteLine("*****************************");

            //4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            string[] Arr3 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            var result4 = Arr3.OrderBy(s => s.Length).ThenBy(s => s);
            foreach(var s in result4) Console.WriteLine(s);
            Console.WriteLine("*****************************");
            //5.Sort first by-word length and then by a case -insensitive sort of the words in an array.
            String[] Arr4 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result5 = Arr4.OrderBy(word => word.Length).ThenBy(word => word, StringComparer.OrdinalIgnoreCase);
            foreach(var w in result5) Console.WriteLine(w);
            Console.WriteLine("*****************************");

            //6.Sort a list of products, first by category, and then by unit price, from highest to lowest.
            var result6 = ProductList.OrderBy(p=>p.Category).ThenByDescending(p=> p.UnitPrice);
            foreach(var p in result6) Console.WriteLine(p);
            Console.WriteLine("*****************************");

            //7.Sort first by-word length and then by a case -insensitive descending sort of the words in an array.
            String[] Arr5 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result7 = Arr5.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var p in result7) Console.WriteLine(p);
            Console.WriteLine("*****************************");
            //8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            string[] Arr6 = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            var result8 = Arr6.Where(s => s[1] == 'i').Reverse(); 
            foreach(var s in result8) Console.WriteLine(s);
            Console.WriteLine("*****************************");


            //***************LINQ – Transformation Operators*****************
            Console.WriteLine("***************LINQ – Transformation Operators*****************");


            //1.Return a sequence of just the names of a list of products.
            var ProductsName = ProductList.Select(P => P.ProductName);
            foreach(var p in ProductsName) Console.WriteLine(p);
            Console.WriteLine("*****************************");

            //2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var sequence0 = words.Select(w => new
            {
                lower = w.ToLower(),
                upper = w.ToUpper()
            });
            foreach(var w in sequence0) Console.WriteLine(w);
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
            var Match = Arr.Select((E, I) => new { 
            value = E,
            match = (E ==I)
            });
            Console.WriteLine("Number: In-Place?");
            foreach(var e in Match) Console.WriteLine($"{e.value}: {e.match}");
            Console.WriteLine("*****************************");

          // **//5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var ListLess = from a in numbersA
                           from b in numbersB
                           where a < b
                           select (a,b);
            foreach(var i in ListLess) Console.WriteLine(i);
            Console.WriteLine("*****************************");

            //6. Select all orders where the order total is less than 500.00.
            var Ans = CustomerList?.SelectMany(c => c.Orders)
                .Where(o => o.Total > 500.00m);
            foreach(var j in Ans) Console.WriteLine(j);   
            //Console.WriteLine("***************************");
            ////Ans = from c in CustomerList
            ////      from o in c.Orders
            ////      where o.Total > 500.00m
            ////      select o;
            ////foreach (var j in Ans) Console.WriteLine(j);
            Console.WriteLine("*****************************");

            //7. Select all orders where the order was made in 1998 or later.
            var Answer = CustomerList?.SelectMany(c => c.Orders)
               .Where(o => o.OrderDate.Year >= 1998 );
            foreach (var j in Answer) Console.WriteLine(j);

            Console.WriteLine("*****************************");



       

        }
    }
}
