using LinqAss02.DataSources;
using LinqAss02.Models;

namespace LinqAss02.Questiones;

internal class Question
{
    #region Q1
    //public static void Q1()
    //{
    //	var result = Source.ProductList.OrderByDescending(P => P.UnitPrice).Take(3);
    //       foreach (var item in result)
    //       {
    //           Console.WriteLine(item);
    //       }
    //   }
    #endregion

    #region Q2
    //public static void Q2()
    //   {
    //       var result = Source.ProductList.Skip(1 * 5).Take(5);
    //       foreach (var item in result)
    //       {
    //           Console.WriteLine(item);
    //       }
    //   }
    #endregion

    #region Q3
    //public static void Q3()
    //{
    //    var result = Source.ProductList.OrderBy(P => P.UnitPrice).TakeWhile(P => P.UnitPrice < 25);
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q4
    //public static void Q4()
    //{
    //    var result = Source.ProductList.Where(P => P.Category == "Seafood").All(p => p.UnitsInStock > 0);
    //    Console.WriteLine(result);
    //}
    #endregion

    #region Q5
    //public static void Q5()
    //{
    //    int[] ids = { 3, 9, 13, 18 };
    //    var result = ids.Contains(9);
    //    Console.WriteLine(result);
    //}
    #endregion

    #region Q6
    //public static void Q6()
    //{
    //    var result = Source.ProductList.GroupBy(P => P.Category)
    //        .Select(g => new
    //        {
    //            Category = g.Key,
    //            Count = g.Count(),

    //        });

    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q7
    //public static void Q7()
    //{
    //    var result = Source.ProductList.GroupBy(P => P.Category)
    //        .Select(g => new
    //        {
    //            Category = g.Key,
    //            ProductName = g.Select(p => p.ProductName).ToList()

    //        });
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item.Category);
    //        foreach (var product in item.ProductName)
    //        {
    //            Console.WriteLine($" - {product}");
    //        }
    //    }
    //}
    #endregion

    #region Q8
    //public static void Q8()
    //{
    //    var result = Source.ProductList.GroupBy(P => P.Category).Where(g => g.Count() > 3)
    //        .Select(g => new
    //        {
    //            Category = g.Key,

    //        });
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q9
    //public static void Q9()
    //{
    //    var result = from C in Source.CustomerList
    //                 group C by C.City into g
    //                 select new
    //                {
    //                    City = g.Key,
    //                    CustomerCount = g.Count(),
    //                    TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
    //                };
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q10
    //public static void Q10()
    //{
    //    var result = Source.ProductList.Sum(p => p.UnitsInStock);
    //    Console.WriteLine(result);
    //}
    #endregion

    #region Q11
    //public static void Q11()
    //{
    //    var Expensive = Source.ProductList.MaxBy(p => p.UnitPrice);
    //    Console.WriteLine($"Expensive Product: {Expensive.ProductName}, Price: {Expensive.UnitPrice}");
    //    var Cheapest = Source.ProductList.MinBy(p => p.UnitPrice);
    //    Console.WriteLine($"Cheapest Product: {Cheapest.ProductName}, Price: {Cheapest.UnitPrice}");
    //}
    #endregion

    #region Q12
    //public static void Q12()
    //{
    //    var result = Source.ProductList.DistinctBy(p => p.ProductName).ToList();
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q13
    //public static void Q13()
    //{
    //    int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
    //    int[] setB = { 3, 6, 9, 12, 15, 13 };
    //    var result = setA.Except(setB);
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q14
    //public static void Q14()
    //{
    //    string[] list1 = { "Germany", "France", "UK", "Spain" };
    //    string[] list2 = { "france", "SPAIN", "Italy" };
    //    var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q15
    //public static void Q15()
    //{
    //   Dictionary<int, Product> result = Source.ProductList.ToDictionary(p => p.ProductID);
    //    var product = result[18];
    //    Console.WriteLine(product);
    //}
    #endregion

    #region Q16
    //public static void Q16()
    //{
    //    var result = Source.ProductList.First(p => p.UnitPrice > 50);
    //    Console.WriteLine(result);
    //}
    #endregion

    #region Q17
    //public static void Q17()
    //{
    //    var result = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);
    //    Console.WriteLine(result);
    //}
    #endregion

    #region Q18
    //public static void Q18()
    //{
    //    var result = Enumerable.Range(1, 10).Select(n => n * 7);

    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q19
    //public static void Q19()
    //{
    //   var result = Enumerable.Range(1,30).Where(n => n % 2 == 0);
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q20
    //public static void Q20()
    //{
    //   var result = Source.ProductList.Select(p => p.ProductName).Take(3).Concat(Source.CustomerList.Select(C=> C.Country).Take(3));
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion

    #region Q21
    //public static void Q21()
    //{
    //    var result = Source.ProductList.Select(p => p.ProductName).Zip(Source.CustomerList.Select(C => C.Country), (p, c) => new { Product = p, Country = c });
    //    foreach (var item in result)
    //    {
    //        Console.WriteLine(item);
    //    }
    //}
    #endregion
}
