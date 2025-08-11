namespace DemoLinq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Demo Session

            #region Implicity Typed local variable [var-dynamic]
            #region var
            //string Data = "Rana";
            // var Data = "Rana";
            //Pased on the initial value
            //compiler will Detect The Datatype of variable A Compilation Time
            //var x; invalid
            //var x= null; //invalid
            //  Data = null;
            //  Data = 5; //you can not change variable Datatype after initialization
            #endregion
            #region dynamic
            //dynamic Data = "Rana";
            //CLR => will Detect Datatype of Variable at RunTime
            //Based on it is last assigned value
            //dynamic x; //valid
            //can declare variable with dynamic without intialization
            //dynamic y = null;
            //can be  iniliazed with null;
            // Data = 5;
            // Data = true;
            //after inilization ,you can change datatype of value
            #endregion
            //var X = null;
            //dynamic X = null;
            //Console.WriteLine(X);
            #endregion

            #region Extension Methods
            // Demonstrating how to use built-in LINQ extension methods like 'Where' 
            // to filter collections based on specific conditions in a clean and readable way.
            #endregion

            #region Anonymous Type
            //Employee employee01 = new Employee()
            //{
            //    Id = 10,
            //    Name = "Rana",
            //    Salary = 1000
            //};
            //var employee01 = new
            //{
            //    Id = 10,
            //    Name = "Rana",
            //    Salary = 1000
            //};
            //employee01.Salary = 5000;
            //var employee02 = new
            //{
            //    Id = employee01.Id,
            //    Name = employee01.Name,
            //    Salary = 2000
            //};
            // var employee02 = employee01 with { Salary = 3000 };
            //Console.WriteLine(employee01.GetType().Name);
            //var employee02 = new
            //{
            //    Id = 20,
            //    Name = "Ali",
            //    Salary = 2000
            //};
            //Console.WriteLine(employee02.GetType().Name);
            //var employee03 = new
            //{
            //    id = 30,
            //    Name = "Ahmed",
            //    Salary = 3000
            //};
            //Console.WriteLine(employee03.GetType().Name);

            #endregion

            #region What Is LINQ
            // LINQ = Language Integrated Query
            #endregion

            #region LINQ Syntax 
            // List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            #region fluent syntax
            //1-call "Linq" operator as static method
            //var oddnumbers = Enumerable.Where(numbers, n => n % 2 != 0);
            //2-call "Linq" operator as extension method[Recommended]
            //var oddnumbers = numbers.Where(n => n % 2 != 0);
            //foreach (var item in oddnumbers)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region query syntax
            //var oddnumbers = from n in numbers
            //                where n % 2 == 1
            //                select n;
            #endregion
            #endregion

            #region linq extension ways
            #region Deferred execution
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //var oddnumbers = numbers.Where(n => n % 2 == 1);
            //numbers.AddRange(new List<int>() { 11, 12, 13, 14, 15 });
            //foreach (var item in oddnumbers)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region immediate execution
            //List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //List<int> oddnumbers = numbers.Where(n => n % 2 == 1) .ToList();
            //numbers.AddRange(new List<int>() { 11, 12, 13, 14, 15 });
            //foreach (var item in oddnumbers)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

            #region Data Steup
            //Console.WriteLine(ListGenerator.ProductsList[0]);
            #endregion

            #region filtration [Restriction] operators =where
            #region Get products out of stock
            //fluemt syntax
            //var result = ListGenerator.ProductsList
            //    .Where(p => p.UnitsInStock == 0);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            //query syntax
            //var result = from p in ListGenerator.ProductsList 
            //                                  where p.UnitsInStock == 0 select p;
            // foreach (var item in result)
            //     {
            //     Console.WriteLine(item);
            // }
            #endregion
            #region Get Elements in stock and in category of meat/poultry
            //fluemt syntax
            //var result = ListGenerator.ProductsList
            //    .Where(p => p.UnitsInStock > 0 && (p.Category == "Meat/poultry " );
            //--------------------------
            //query syntax
            //var result = from p in ListGenerator.ProductsList
            //                where p.UnitsInStock > 0 && (p.Category == "Meat/poultry")
            //                select p;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region indexed where
            //var result = ListGenerator.ProductsList.Where((P, I) => I < 10 && P.UnitsInStock == 0);
            //foreach (var item in result)
            //    {
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion
            #endregion


            #region Solv Assignment 01 LINQ
            /*
             * LINQ - Restriction Operators
                1. Find all products that are out of stock.
                2. Find all products that are in stock and cost more than 3.00 per unit.
                3. Returns digits whose name is shorter than their value.
                String [] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"}; */
            //var outOfStockProducts = ListGenerator.ProductsList
            //    .Where(p => p.UnitsInStock == 0);


            //Console.WriteLine(" Products Out of Stock ");
            //foreach (var item in outOfStockProducts)
            //{
            //    Console.WriteLine(item);
            //}
            //var inStockProducts = ListGenerator.ProductsList
            //    .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
            //Console.WriteLine(" Products In Stock and Cost More Than 3.00 ");
            //foreach (var item in inStockProducts)
            //{
            //    Console.WriteLine(item);
            //}
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var shortNameDigits = Arr
            //    .Select((name, index) => new { Name = name, Index = index })
            //    .Where(x => x.Name.Length < x.Index);
            //Console.WriteLine(" Digits whose name is shorter than their value ");
            //foreach (var item in shortNameDigits)
            //{
            //    Console.WriteLine($"Name: {item.Name}, Index: {item.Index}");
            //}
            #endregion



        }
    }
}
