using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Threading;

namespace Assignment_Linq02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators
            #region 1. Get first Product out of Stock 
            //var result = ListGenerator.ProductsList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine(result);  
            #endregion
            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var result = ListGenerator.ProductsList.SingleOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(result != null ? result : "null");
            #endregion
            #region 3. Retrieve the second number greater than 5 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Where(n=> n > 5).Skip(1).FirstOrDefault();
            //Console.WriteLine(result);
            #endregion
            #endregion
            #region LINQ - Aggregate Operators

            #region 1. Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Count(n => n % 2 == 1);
            //Console.WriteLine(result);

            #endregion
            #region 2. Return a list of customers and how many orders each has.
            //var result = ListGenerator.CustomersList.Select(c=> new 
            //{
            //    CustomerName = c.CustomerName,
            //    OrdersCount = c.Orders.Count()
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.CustomerName} - {item.OrdersCount}");
            //}
            #endregion

            #region 3. Return a list of categories and how many products each has
            //var result = ListGenerator.ProductsList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        CategoryProductCount = g.Count()
            //    });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category} - {item.CategoryProductCount}");
            //}
            #endregion
            #region 4. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Sum(x => x);
            //Console.WriteLine(result);

            #endregion

            #region 5. Get the total number of characters of all words in dictionary_english.txt 
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //int totalChars = words.Sum(x => x.Length);

            //Console.WriteLine(totalChars);
            #endregion
            #region 6. Get the length of the shortest word in dictionary_english.txt 
            //(Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //int shortest = words.Min(x => x.Length);
            //Console.WriteLine(shortest);
            #endregion
            #region 7. Get the length of the longest word in dictionary_english.txt 
            //(Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //int longest = words.Max(x => x.Length);
            //Console.WriteLine(longest);
            #endregion
            #region 8. Get the average length of the words in dictionary_english.txt 
            //(Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //double avg = words.Average(x => x.Length);
            //Console.WriteLine(avg);
            #endregion
            #endregion
            #region LINQ - Ordering Operators
            #region 1. Sort a list of products by name
            //var result = ListGenerator.ProductsList.OrderBy(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.ProductName);
            //}
            #endregion
            #region 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(word => word, StringComparer.OrdinalIgnoreCase);
            //foreach (var str in result)
            //{
            //    Console.WriteLine(str);
            //}
            #endregion
            #region 3. Sort a list of products by units in stock from highest to lowest.
            //var result = ListGenerator.ProductsList.OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.UnitsInStock);
            //}
            #endregion
            #region 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr.OrderBy(word => word.Length).ThenBy(word=> word);
            //foreach (var name in result)
            //{
            //    Console.WriteLine(name);
            //}


            #endregion
            #region 5. Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(word=> word.Length).ThenBy(word=> word, StringComparer.OrdinalIgnoreCase);
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var result = ListGenerator.ProductsList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(word => word.Length).ThenByDescending(word => word, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion
            //#region 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var result = Arr.Where(word => word[1] == 'i').Reverse();
            //foreach (var item in result)
            //{ 
            //    Console.WriteLine(item); 
            //}
            //#endregion
            #endregion
            #region LINQ – Transformation Operators
            #region 1.Return a sequence of just the names of a list of products.
            //var result = ListGenerator.ProductsList.Select(p => p.ProductName);

            //foreach (var name in result)
            //{
            //    Console.WriteLine(name);
            //}
            #endregion
            #region 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var result = words.Select(w => new
            //{
            //    Upper = w.ToUpper(),
            //    Lower = w.ToLower()
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Upper: {item.Upper}, Lower: {item.Lower}");
            //}

            #endregion
            #region 3. Produce a sequence containing some properties of Products, 
            //including UnitPrice which is renamed to Price in the resulting type.
            //var result = ListGenerator.ProductsList.Select(p => new { ProductName = p.ProductName, Price = p.UnitPrice });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Product Name:{item.ProductName} \t Price:{item.Price}");
            //}

            #endregion
            #region 4. Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select(digit => new { Digit = digit,True = Arr[digit] == digit});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Digit}: {item.True}");
            //}
            #endregion
            #region 5. Returns all pairs of numbers from both arrays such that the number
            //from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var result = numbersA.SelectMany(a => numbersB.Where(b => a < b).Select(b => new { A = a, B = b }));

            //foreach (var pair in result)
            //{
            //    Console.WriteLine($"{pair.A} is less than {pair.B}");
            //}

            #endregion
            #region 6. Select all orders where the order total is less than 500.00.
            //List<Order> orders = new List<Order>
            //{
            //    new Order { Total = 450 },
            //    new Order { Total = 600 },
            //    new Order { Total = 300 }
            //};
            //var result = orders.Where(o => o.Total < 500).ToList();
            //foreach (var order in result)
            //{
            //    Console.WriteLine(order.Total);
            //}
            #endregion
            #region 7. Select all orders where the order was made in 1998 or later.
            //List<Order> orders = new List<Order>
            //{
            //    new Order { OrderID = 1, Total = 450, OrderDate = new DateTime(1997, 5, 1) },
            //    new Order { OrderID = 2, Total = 600, OrderDate = new DateTime(1998, 6, 15) },
            //    new Order { OrderID = 3, Total = 300, OrderDate = new DateTime(1999, 3, 20) }
            //};
            //var result = orders.Where(o => o.OrderDate.Year >= 1998);
            //foreach (var order in result)
            //{
            //    Console.WriteLine(order);
            //}
            #endregion
            #endregion

        }
    }
}
