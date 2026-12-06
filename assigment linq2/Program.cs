using LINQ.DataSources;

namespace assigment_linq2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var result = Source.ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            var showpages = Source.ProductList.Skip((2 - 1 ) * 5).Take(5);
            foreach (var item in showpages)
            {
                Console.WriteLine(item);
            }

            var productlist = Source.ProductList.TakeWhile(p => p.UnitPrice < 25);
            foreach (var item in productlist)
            {
                Console.WriteLine(item);
            }



            var seafood = Source.ProductList.Where(p => p.Category == "Seafood").All(p=>p.UnitPrice>0);
            Console.WriteLine(seafood);

            int[] ids = { 3, 9, 13, 18 };
            var contains = ids.Contains(9);
            Console.WriteLine(contains);



            var groupproduct = Source.ProductList.GroupBy(p => p.Category);
            foreach(var item in groupproduct)
            {
                Console.WriteLine(item.Count());
            }

            var catogrymorethan3 = Source.ProductList.GroupBy(p => p.Category).Where(c => c.Count() > 3);
            foreach (var item in catogrymorethan3)
            {
                Console.WriteLine(item);
            }


            var qsentax  = from c in Source.CustomerList
                         group c by c.Country into q
                         select new
                         {
                             
                             Count = q.Count(),
                             TotalOrderValue = q.Sum(c => c.Orders.Sum(o => o.Total))
                         };

            foreach (var item in qsentax)
            {
                Console.WriteLine(item);
            }

            var totalstock = Source.ProductList.Sum(p => p.UnitsInStock);

            Console.WriteLine(totalstock);




            var cheapest = Source.ProductList.Min(p => p.UnitPrice);
            var expensive = Source.ProductList.Max(p => p.UnitPrice);

            Console.WriteLine(cheapest);
            Console.WriteLine(expensive);







            var categories = Source.ProductList .Select(p => p.Category).Distinct();

            foreach (var item in categories)
            {
                Console.WriteLine(item);
            }







            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            var inanotb = setA.Except(setB);

            foreach (var item in inanotb)
            {
                Console.WriteLine(item);
            }






            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            var countries = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            foreach (var item in countries)
            {
                Console.WriteLine(item);
            }


            var products = Source.ProductList.ToDictionary(p => p.ProductID);

            var dic = products[18];

            Console.WriteLine(dic.ProductName);
            Console.WriteLine(dic.UnitPrice);






            var firstproduts = Source.ProductList.First(p => p.UnitPrice > 50);

            Console.WriteLine(firstproduts.ProductName);
            Console.WriteLine(firstproduts.UnitPrice);











        }
    }
   
}
