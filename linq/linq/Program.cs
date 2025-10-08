namespace linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerators.GetProductList();
            var customers = ListGenerators.GetCustomerList();
            var orders = ListGenerators.GetOrderList();

            string[] dictionaryWords = { "apple", "banana", "cherry", "date", "elderberry", "fig", "grape", "honeydew", "kiwi", "lemon" }; 
            string[] digitNames = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            Console.WriteLine("=== LINQ - Restriction Operators ===");
            // 1. Find all products that are out of stock.
            var outOfStockProducts = products.Where(p => p.UnitsInStock == 0);
            Console.WriteLine("1. Out of stock products:");
            foreach (var p in outOfStockProducts) Console.WriteLine($"- {p.ProductName}");

            // 2. Find all products that are in stock and cost more than 3.00 per unit.
            var expensiveInStockProducts = products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
            Console.WriteLine("2. Expensive in-stock products:");
            foreach (var p in expensiveInStockProducts) Console.WriteLine($"- {p.ProductName} ({p.UnitPrice})");

            // 3. Returns digits whose name is shorter than their value.
            var shortDigitNames = digitNames
                .Select((name, index) => new { Name = name, Value = index })
                .Where(d => d.Name.Length < d.Value)
                .Select(d => d.Name);
            Console.WriteLine("3. Digits with shorter names:");
            foreach (var name in shortDigitNames) Console.WriteLine($"- {name}");

            Console.WriteLine("\n=== LINQ - Element Operators ===");
            // 1. Get first Product out of Stock
            var firstOutOfStock = products.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine($"1. First out of stock: {firstOutOfStock?.ProductName ?? "None"}");

            // 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            var firstExpensive = products.FirstOrDefault(p => p.UnitPrice > 1000m);
            Console.WriteLine($"2. First product >1000: {firstExpensive?.ProductName ?? "None"}");

            // 3. Retrieve the second number greater than 5
            var secondGreaterThan5 = numbers.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine($"3. Second number >5: {secondGreaterThan5}");

            Console.WriteLine("\n=== LINQ - Set Operators ===");
            // 1. Find the unique Category names from Product List
            var uniqueCategories = products.Select(p => p.Category).Distinct();
            Console.WriteLine("1. Unique categories:");
            foreach (var cat in uniqueCategories) Console.WriteLine($"- {cat}");

            // 2. Produce a Sequence containing the unique first letter from both product and customer names.
            var productFirstLetters = products.Select(p => p.ProductName[0]).Distinct();
            var customerFirstLetters = customers.Select(c => c.CompanyName[0]).Distinct();
            var uniqueFirstLetters = productFirstLetters.Union(customerFirstLetters);
            Console.WriteLine("2. Unique first letters:");
            foreach (var letter in uniqueFirstLetters) Console.WriteLine($"- {letter}");

            // 3. Create one sequence that contains the common first letter from both product and customer names.
            var commonFirstLetters = productFirstLetters.Intersect(customerFirstLetters);
            Console.WriteLine("3. Common first letters:");
            foreach (var letter in commonFirstLetters) Console.WriteLine($"- {letter}");

            // 4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            var productOnlyLetters = productFirstLetters.Except(customerFirstLetters);
            Console.WriteLine("4. Product-only first letters:");
            foreach (var letter in productOnlyLetters) Console.WriteLine($"- {letter}");

            // 5. Create one sequence that contains the last Three Characters in each names of all customers and products, including any duplicates
            var lastThreeChars = products.Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName)
                .Concat(customers.Select(c => c.CompanyName.Length >= 3 ? c.CompanyName.Substring(c.CompanyName.Length - 3) : c.CompanyName));
            Console.WriteLine("5. Last three chars:");
            foreach (var chars in lastThreeChars) Console.WriteLine($"- {chars}");

            Console.WriteLine("\n=== LINQ - Aggregate Operators ===");
            // 1. Uses Count to get the number of odd numbers in the array
            var oddCount = numbers.Count(n => n % 2 == 1);
            Console.WriteLine($"1. Odd numbers count: {oddCount}");

            // 2. Return a list of customers and how many orders each has.
            var customerOrderCounts = customers.Select(c => new
            {
                CustomerID = c.CustomerID,
                OrderCount = orders.Count(o => o.CustomerID == c.CustomerID)
            });
            Console.WriteLine("2. Customer order counts:");
            foreach (var c in customerOrderCounts) Console.WriteLine($"- {c.CustomerID}: {c.OrderCount} orders");

            // 3. Return a list of categories and how many products each has
            var categoryCounts = products.GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() });
            Console.WriteLine("3. Category product counts:");
            foreach (var cat in categoryCounts) Console.WriteLine($"- {cat.Category}: {cat.Count} products");

            // 4. Get the total of the numbers in an array.
            var total = numbers.Sum();
            Console.WriteLine($"4. Total of numbers: {total}");

            // 5. Get the total number of characters of all words in dictionary_english.txt (using sample)
            var totalChars = dictionaryWords.Sum(w => w.Length);
            Console.WriteLine($"5. Total chars in words: {totalChars}");

            // 6. Get the total units in stock for each product category.
            var categoryStockTotals = products.GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, TotalStock = g.Sum(p => p.UnitsInStock) });
            Console.WriteLine("6. Category stock totals:");
            foreach (var cat in categoryStockTotals) Console.WriteLine($"- {cat.Category}: {cat.TotalStock}");

            // 7. Get the length of the shortest word in dictionary_english.txt
            var shortestLength = dictionaryWords.Min(w => w.Length);
            Console.WriteLine($"7. Shortest word length: {shortestLength}");

            // 8. Get the cheapest price among each category's products
            var minPricesPerCategory = products.GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, MinPrice = g.Min(p => p.UnitPrice) });
            Console.WriteLine("8. Min prices per category:");
            foreach (var cat in minPricesPerCategory) Console.WriteLine($"- {cat.Category}: {cat.MinPrice}");

            // 9. Get the products with the cheapest price in each category (Use Let)
            var cheapestInCategory = from p in products
                                     let minPriceInCategory = products.Where(x => x.Category == p.Category).Min(x => x.UnitPrice)
                                     where p.UnitPrice == minPriceInCategory
                                     select p;
            Console.WriteLine("9. Cheapest products per category:");
            foreach (var p in cheapestInCategory) Console.WriteLine($"- {p.ProductName} ({p.Category})");

            // 10. Get the length of the longest word in dictionary_english.txt
            var longestLength = dictionaryWords.Max(w => w.Length);
            Console.WriteLine($"10. Longest word length: {longestLength}");

            // 11. Get the most expensive price among each category's products.
            var maxPricesPerCategory = products.GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
            Console.WriteLine("11. Max prices per category:");
            foreach (var cat in maxPricesPerCategory) Console.WriteLine($"- {cat.Category}: {cat.MaxPrice}");

            // 12. Get the products with the most expensive price in each category.
            var mostExpensiveInCategory = from p in products
                                          let maxPriceInCategory = products.Where(x => x.Category == p.Category).Max(x => x.UnitPrice)
                                          where p.UnitPrice == maxPriceInCategory
                                          select p;
            Console.WriteLine("12. Most expensive products per category:");
            foreach (var p in mostExpensiveInCategory) Console.WriteLine($"- {p.ProductName} ({p.Category})");

            // 13. Get the average length of the words in dictionary_english.txt
            var avgLength = dictionaryWords.Average(w => w.Length);
            Console.WriteLine($"13. Average word length: {avgLength}");

            // 14. Get the average price of each category's products.
            var avgPricesPerCategory = products.GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, AvgPrice = g.Average(p => p.UnitPrice) });
            Console.WriteLine("14. Avg prices per category:");
            foreach (var cat in avgPricesPerCategory) Console.WriteLine($"- {cat.Category}: {cat.AvgPrice:F2}");

            Console.WriteLine("\n=== LINQ - Ordering Operators ===");
            // 1. Sort a list of products by name
            var sortedByName = products.OrderBy(p => p.ProductName);
            Console.WriteLine("1. Products sorted by name:");
            foreach (var p in sortedByName) Console.WriteLine($"- {p.ProductName}");

            // 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            string[] wordsArray = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var caseInsensitiveSorted = wordsArray.OrderBy(w => w.ToUpper());
            Console.WriteLine("2. Case-insensitive sorted words:");
            foreach (var w in caseInsensitiveSorted) Console.WriteLine($"- {w}");

            // 3. Sort a list of products by units in stock from highest to lowest.
            var sortedByStockDesc = products.OrderByDescending(p => p.UnitsInStock);
            Console.WriteLine("3. Products by stock descending:");
            foreach (var p in sortedByStockDesc) Console.WriteLine($"- {p.ProductName}: {p.UnitsInStock}");

            // 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            var sortedDigits = digitNames.OrderBy(name => name.Length).ThenBy(name => name);
            Console.WriteLine("4. Digits sorted by length then name:");
            foreach (var name in sortedDigits) Console.WriteLine($"- {name}");

            // 5. Sort first by word length and then by a case-insensitive sort of the words in an array.
            string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortedByLengthThenCaseInsensitive = words.OrderBy(w => w.Length).ThenBy(w => w.ToUpper());
            Console.WriteLine("5. Words by length then case-insensitive:");
            foreach (var w in sortedByLengthThenCaseInsensitive) Console.WriteLine($"- {w}");

            // 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.
            var sortedByCategoryThenPriceDesc = products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            Console.WriteLine("6. Products by category then price desc:");
            foreach (var p in sortedByCategoryThenPriceDesc) Console.WriteLine($"- {p.ProductName} ({p.Category}): {p.UnitPrice}");

            // 7. Sort first by word length and then by a case-insensitive descending sort of the words in an array.
            var sortedByLengthThenDescCase = words.OrderBy(w => w.Length).ThenByDescending(w => w.ToUpper());
            Console.WriteLine("7. Words by length then desc case-insensitive:");
            foreach (var w in sortedByLengthThenDescCase) Console.WriteLine($"- {w}");

            // 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            var reversedWithI = digitNames.Where(name => name.Length > 1 && name[1] == 'i').Reverse();
            Console.WriteLine("8. Reversed digits with 'i' as second letter:");
            foreach (var name in reversedWithI) Console.WriteLine($"- {name}");

            Console.WriteLine("\n=== LINQ - Partitioning Operators ===");
            // 1. Get the first 3 orders from customers in Washington
            var waOrdersTake3 = orders.Where(o => o.ShipRegion == "WA").Take(3);
            Console.WriteLine("1. First 3 WA orders:");
            foreach (var o in waOrdersTake3) Console.WriteLine($"- {o.CustomerID} on {o.OrderDate:yyyy-MM-dd}");

            // 2. Get all but the first 2 orders from customers in Washington.
            var waOrdersSkip2 = orders.Where(o => o.ShipRegion == "WA").Skip(2);
            Console.WriteLine("2. WA orders skipping first 2:");
            foreach (var o in waOrdersSkip2) Console.WriteLine($"- {o.CustomerID} on {o.OrderDate:yyyy-MM-dd}");

            // 3. Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
            var takeWhileGreaterOrEqual = numbers.TakeWhile((n, i) => n >= i);
            Console.WriteLine("3. TakeWhile >= position:");
            foreach (var n in takeWhileGreaterOrEqual) Console.WriteLine($"- {n}");

            // 4. Get the elements of the array starting from the first element divisible by 3.
            var skipWhileNotDivBy3 = numbers.SkipWhile(n => n % 3 != 0);
            Console.WriteLine("4. SkipWhile not div by 3:");
            foreach (var n in skipWhileNotDivBy3) Console.WriteLine($"- {n}");

            // 5. Get the elements of the array starting from the first element less than its position.
            var skipWhileGreaterOrEqual = numbers.SkipWhile((n, i) => n >= i);
            Console.WriteLine("5. SkipWhile >= position:");
            foreach (var n in skipWhileGreaterOrEqual) Console.WriteLine($"- {n}");

            Console.WriteLine("\n=== LINQ - Projection Operators ===");
            // 1. Return a sequence of just the names of a list of products.
            var productNames = products.Select(p => p.ProductName);
            Console.WriteLine("1. Product names:");
            foreach (var name in productNames) Console.WriteLine($"- {name}");

            // 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            string[] wordsProj = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var upperLowerPairs = wordsProj.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            Console.WriteLine("2. Upper/Lower pairs:");
            foreach (var pair in upperLowerPairs) Console.WriteLine($"- Upper: {pair.Upper}, Lower: {pair.Lower}");

            // 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            var productDetails = products.Select(p => new { p.ProductName, p.Category, Price = p.UnitPrice });
            Console.WriteLine("3. Product details:");
            foreach (var detail in productDetails) Console.WriteLine($"- {detail.ProductName} ({detail.Category}): {detail.Price}");

            // 4. Determine if the value of ints in an array match their position in the array.
            var positionMatches = numbers.Select((n, i) => new { Number = n, InPlace = n == i });
            Console.WriteLine("4. Position matches:");
            foreach (var match in positionMatches)
                Console.WriteLine($"{match.Number}: {(match.InPlace ? "True" : "False")}");

            // 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var lessThanPairs = numbersA.SelectMany(a => numbersB, (a, b) => new { A = a, B = b })
                .Where(p => p.A < p.B)
                .Select(p => $"{p.A} is less than {p.B}");
            Console.WriteLine("5. Pairs where A < B:");
            foreach (var pair in lessThanPairs) Console.WriteLine($"- {pair}");

            // 6. Select all orders where the order total is less than 500.00.
            var lowTotalOrders = orders.Where(o => o.Freight < 500m);
            Console.WriteLine("6. Orders <500:");
            foreach (var o in lowTotalOrders) Console.WriteLine($"- {o.CustomerID}: {o.Freight}");

            // 7. Select all orders where the order was made in 1998 or later.
            var orders1998OrLater = orders.Where(o => o.OrderDate.Year >= 1998);
            Console.WriteLine("7. Orders 1998 or later:");
            foreach (var o in orders1998OrLater) Console.WriteLine($"- {o.CustomerID}: {o.OrderDate:yyyy-MM-dd}");

            Console.WriteLine("\n=== LINQ - Quantifiers ===");
            // 1. Determine if any of the words in dictionary_english.txt contain the substring 'ei'.
            bool hasEi = dictionaryWords.Any(w => w.Contains("ei"));
            Console.WriteLine($"1. Any word contains 'ei': {hasEi}");

            // 2. Return a grouped a list of products only for categories that have at least one product that is out of stock.
            var groupsWithOutOfStock = products.GroupBy(p => p.Category)
                .Where(g => g.Any(p => p.UnitsInStock == 0))
                .Select(g => new { Category = g.Key, Products = g.Select(p => p.ProductName) });
            Console.WriteLine("2. Categories with out-of-stock:");
            foreach (var g in groupsWithOutOfStock)
            {
                Console.WriteLine($"- {g.Category}:");
                foreach (var p in g.Products) Console.WriteLine($"  - {p}");
            }

            // 3. Return a grouped a list of products only for categories that have all of their products in stock.
            var groupsAllInStock = products.GroupBy(p => p.Category)
                .Where(g => g.All(p => p.UnitsInStock > 0))
                .Select(g => new { Category = g.Key, Products = g.Select(p => p.ProductName) });
            Console.WriteLine("3. Categories all in-stock:");
            foreach (var g in groupsAllInStock)
            {
                Console.WriteLine($"- {g.Category}:");
                foreach (var p in g.Products) Console.WriteLine($"  - {p}");
            }

            Console.WriteLine("\n=== LINQ - Grouping Operators ===");
            // 1. Use group by to partition a list of numbers by their remainder when divided by 5
            int[] groupNumbers = Enumerable.Range(0, 15).ToArray();
            var remainderGroups = groupNumbers.GroupBy(n => n % 5)
                .Select(g => new { Remainder = g.Key, Numbers = g.OrderBy(x => x) });
            Console.WriteLine("1. Groups by remainder mod 5:");
            foreach (var g in remainderGroups)
            {
                Console.WriteLine($"Remainder {g.Remainder}:");
                foreach (var n in g.Numbers) Console.WriteLine($"  - {n}");
            }

            // 2. Uses group by to partition a list of words by their first letter.
            var firstLetterGroups = dictionaryWords.GroupBy(w => w[0]);
            Console.WriteLine("2. Groups by first letter:");
            foreach (var g in firstLetterGroups)
            {
                Console.WriteLine($"{g.Key}:");
                foreach (var w in g) Console.WriteLine($"  - {w}");
            }

            // 3. Group By with a custom comparer that matches words that consist of the same Characters Together (Anagrams)
            string[] arr = { "from   ", " salt", " earn ", "  last   ", " near ", " form  " };
            var anagramComparer = new AnagramEqualityComparer();
            var anagramGroups = arr.GroupBy(w => w.Trim(), anagramComparer);
            Console.WriteLine("3. Anagram groups:");
            foreach (var g in anagramGroups)
            {
                Console.WriteLine("Group:");
                foreach (var w in g) Console.WriteLine($"  - {w.Trim()}");
            }
        }
    }
}
