using static LINQ02.DataSources.Source;
namespace LINQ02
{
    class Program
    {
        static void Main()
        {
            #region Q1
                // var result = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q2
                // var result = ProductList.Skip(5).Take(5);
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q3
                // var result = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q4
                // var result = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
                // Console.WriteLine(result);
            #endregion
            #region Q5
                // int[] ids = { 3, 9, 13, 18 };
                // var result = ids.Contains(9);
                // Console.WriteLine(result);
            #endregion
            #region Q6
                // var result = ProductList.GroupBy(p => p.Category);
                // foreach (var item in result)
                // {
                //    Console.WriteLine($"{item.Key}: {item.Count()}");
                // }
            #endregion
            #region Q7
                // var result = ProductList.GroupBy(p => p.Category);
                // foreach (var group in result)
                // {
                //     Console.WriteLine($"{group.Key}:");
                //     foreach (var item in group)
                //         Console.WriteLine($"    {item.ProductName}");
                // }
            #endregion
            #region Q8
                // var result = ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3).Select(g => new { Category = g.Key, Count = g.Count() });;
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q9
                // var result = from c in CustomerList
                //              group c by c.Country into g
                //              select new
                //              {
                //                  Country = g.Key,
                //                  Count = g.Count(),
                //                  TotalOrderValue = g.SelectMany(c => c.Orders).Sum(o => o.Total)
                //              };
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q10
                // var result = ProductList.Sum(p => p.UnitsInStock);
                // Console.WriteLine(result);
            #endregion
            #region Q11
                // var cheapest = ProductList.Min(p => p.UnitPrice);
                // var expensive = ProductList.Max(p => p.UnitPrice);
                // Console.WriteLine($"Cheapest: {cheapest:C}");
                // Console.WriteLine($"Most Expensive: {expensive:C}");
            #endregion
            #region Q12
                // var result = ProductList.Select(p => p.Category).Distinct();
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q13
                // int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
                // int[] setB = { 3, 6, 9, 12, 15, 13 };
                // var result = setA.Except(setB);
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q14
                // string[] list1 = { "Germany", "France", "UK", "Spain" };
                // string[] list2 = { "france", "SPAIN", "Italy" };
                // var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q15
                // var result = ProductList.ToDictionary(p => p.ProductID);
                // var product = result[18];
                // Console.WriteLine(product);
            #endregion
            #region Q16
                // var result = ProductList.Find(p => p.UnitPrice > 50);
                // Console.WriteLine(result);
            #endregion
            #region Q17
                // var result = ProductList.FirstOrDefault(p => p.UnitPrice > 500, null);
                // Console.WriteLine(result);
            #endregion
            #region Q18
                // var result = Enumerable.Range(1,10).Select(i => $"7 x {i} = {7*i}");
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q19
                // var result = Enumerable.Range(1,30).Where(n => n % 2 == 0);
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q20
                // var result = ProductList.Take(3).Select(p => p.ProductName).Concat(CustomerList.Take(3).Select(c => c.CompanyName));
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
            #region Q21
                // var result = ProductList.Zip(CustomerList, (p,c) => $"{p.ProductName} sold to {c.CompanyName}");
                // foreach (var item in result)
                //     Console.WriteLine(item);
            #endregion
        }
    }
}