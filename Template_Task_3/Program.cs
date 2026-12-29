using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

       do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    string ReadLine = Console.ReadLine(); 
                    decimal betterPrice = GetPriceBetter(ReadLine.ToUpper());
                    Console.WriteLine( betterPrice == -1 ? $"Produkten med kod {ReadLine.ToUpper()} finns inte." : 
                        $"Pris för produkt {ReadLine.ToUpper()}: {betterPrice}");                    
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while(running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        products["KAF"] = new Product("KAF", "Kaffe", 15.00m, 50);
        products["TE"] = new Product("TE", "Te", 12.00m, 40);
        products["BUL"] = new Product("BUL", "Bulle", 18.00m, 25);
        products["MCK"] = new Product("MCK", "Macka", 35.00m, 15);
        products["JUI"] = new Product("JUI", "Juice", 20.00m, 30);
        products["VAT"] = new Product("VAT", "Vatten", 10.00m, 60);
        products["SAL"] = new Product("SAL", "Sallad", 65.00m, 10);
        products["KAK"] = new Product("KAK", "Kaka", 14.00m, 35);
        products["GLA"] = new Product("GLA", "Glass", 22.00m, 20);
        products["FRU"] = new Product("FRU", "Frukt", 8.00m, 1);



    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");
        decimal totalValue = 0;
        foreach (var product in products.Values)
        {
            Console.WriteLine(product);
            totalValue += product.Price * product.Stock;
        }
        Console.WriteLine($"Totalt lagervärde: {totalValue} kr");
        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine("Svar: Dictionary är bra för ett produktregister eftersom det tillåter snabb uppslagning av produkter baserat på ");
        Console.WriteLine("deras unika produktkod (nyckel). Detta gör att man kan hitta, lägga till eller ändra produkter effektivt utan att behöva söka igenom hela listan.");
    }

    static void FindProduct()
    {
        Console.Write("Ange produktkod: ");
        
        string code = ReadLine.ToUpper();
        if (products.TryGetValue(code, out Product product))
        {
            Console.WriteLine(product);
        }
        else
        {
            Console.WriteLine($"Produkten med kod '{code}' finns inte.");
        }

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("Svar: TODO - tryGetValue är bättre eftersom det ger en säker metod att kontrollera om produkten finns och hantera fallet när den inte gör det utan att krascha programmet.");
    }

    static void AddProduct()
    {
        Console.WriteLine("TODO: Implementera AddProduct.");
        Console.WriteLine("Lägg till en ny produkt i produktregistret.");
        string code = InputHelpers.ReadString("Ange produktkod: ").ToUpper();
        if (products.TryGetValue(code, out Product product))
        {
            Console.WriteLine($"Produkten med kod '{code}' finns redan: {product}");
            return;
        }
        string name = InputHelpers.ReadString("Ange produktnamn: ");
        decimal price = InputHelpers.ReadDecimal("Ange pris: ");
        int stock = InputHelpers.ReadInt("Ange lagersaldo: ");

        Product newProduct = new Product(code, name, price, stock);
        products.Add(code, newProduct);

        logMessages.Add($"Ny produkt tillagd: {newProduct}");
        Console.WriteLine($"Produkten '{name}' med kod '{code}' har lagts till i registret.");

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine("Svar: en nyckeln är en string det är product code och värdet är ett Product-objekt.");
    }

    static void ChangeStock()
    {
        Console.WriteLine("TODO: Implementera ChangeStock.");
        Console.WriteLine("Ändra lagersaldo för en produkt.");
        string code = InputHelpers.ReadString("Ange produktkod: ").ToUpper();
        if (products.TryGetValue(code, out Product product))
        {
            Console.WriteLine($"Nuvarande lagersaldo för {product.Name} ({product.Code}): {product.Stock}");
            int newStock = InputHelpers.ReadInt("Ange nytt lagersaldo: ");
            if (newStock < 0)
            {
                Console.WriteLine("Lagersaldo kan inte vara negativt.");
                return;
            }
            product.Stock = newStock;
            logMessages.Add($"Lagersaldo ändrat för {product.Name} ({product.Code}) till {newStock}");
            Console.WriteLine($"Lagersaldo för {product.Name} ({product.Code}) har ändrats till {newStock}.");
        }
        else
        {
            Console.WriteLine($"Produkten med kod '{code}' finns inte.");
        }
       

    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        
        Dictionary<string, decimal> productPrices = new Dictionary<string, decimal>
        {
            { "KAF", 15 },
            { "TE", 12 },
            { "BUL", 18 },
            { "MCK", 35 }
        };
        if (productPrices.TryGetValue(code, out decimal price))
        {
            return price;
        }
        Console.WriteLine("Svar: Jag behöver bara lägga till en ny rad i dictionaryn för att lägga till en ny produkt, istället för att skriva en ny if-sats. Det gör koden mer lättläst och underhållbar.");

        return -1;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        string name = InputHelpers.ReadString("Ange kundens namn: ");
 
        Customer customer = new(name);
        Console.WriteLine(customer.ToString());
        customerQueue.Enqueue(customer);
 
    
        Console.WriteLine($"{customer.Name} har plats {customerQueue.Count} i kön.");
        logMessages.Add($"Kund i kö: {customer.Name}");

        
        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine("Svar: FIFO betyder First In, First Out. Det innebär att den första kunden som läggs till i kön är den första som går out.");
    }

    static void ServeNextCustomer()
    {
        Console.WriteLine("TODO: Implementera ServeNextCustomer.");
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom.");     
            return;      
        }
        else
        {
            Customer nextCustomer = customerQueue.Dequeue();
            Console.WriteLine($"Betjänar kund: {nextCustomer.Name} ");
            logMessages.Add($"Kund {nextCustomer.Name} betjänades och togs bort från kön.");
        }
        
       
        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("Svar: TODO - Queue passar bättre än Stack för en kundkö eftersom Queue följer FIFO-principen (First In, First Out), vilket är önskvärt för en kundkö där kunder betjänas i den ordning de kommer.");
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");
         if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom.");     
            return;      
        }
        int position = 1;
        foreach (Customer customer in customerQueue)
        {
            Console.WriteLine($"{position}. {customer.Name} ({customer.AddedAt:yyyy-MM-dd HH:mm})");
            position++;
        }

       

        Console.WriteLine("TODO: Implementera PrintCustomerQueue.");
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        // TODO:

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kundkön är tom. Ingen kund att betjäna.");
            return;
        }
        String FirstCustomer = customerQueue.Peek().Name;
        Console.WriteLine($"Första kunden i kön: {FirstCustomer}");
        String productCode = InputHelpers.ReadString("Ange produktkod: ").ToUpper();
        if(products.TryGetValue(productCode, out Product product))
        {
            if (product.Stock > 0)
            {
                product.Stock--;
                Sale sale = new (product.Code, product.Name, product.Price, FirstCustomer);
                saleHistory.Push(sale);
                logMessages.Add($"Försäljning: {sale.ProductName} ({sale.ProductCode}) såld till {sale.CustomerName} för {sale.Price} kr.");
                Console.WriteLine($"Försäljning genomförd: {sale.ProductName} ({sale.ProductCode}) såld till {sale.CustomerName} för {sale.Price} kr.");
                
            }
            else
            {
                Console.WriteLine($"Produkten {product.Name} ({product.Code}) är slut i lager.");
            }
        }
        else
        {
            Console.WriteLine($"Produkten med kod '{productCode}' finns inte.");
        }
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        Console.WriteLine("TODO: Implementera SellProduct.");

        // Fråga:
        // Varför sparar vi försäljningar i en Stack?
        Console.WriteLine("Svar: TODO - svar: Vi sparar försäljningar i en Stack eftersom vi vill kunna ångra den senaste försäljningen först (LIFO - Last In, First Out). Detta gör det enkelt att hantera återköp eller korrigeringar av den senaste transaktionen.");
    }

    static void UndoLastSale()
    {
        Console.WriteLine("TODO: Implementera UndoLastSale.");

        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Det finns ingen försäljning att ångra.");
            return;
        }
    
        Sale sale = saleHistory.Pop();
    
        if (products.TryGetValue(sale.ProductCode, out Product? product))
        {
            product.Stock++;
        }
    
        logMessages.Add($"Ångrad försäljning: {sale}");
        Console.WriteLine($"Ångrade: {sale}");


        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("Svar: TODO - LIFO betyder Last In, First Out.");
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
 
        string text = InputHelpers.ReadString("Skriv en text: ");
        Stack<char> letters = new Stack<char>();
    
        foreach (char letter in text)
        {
            letters.Push(letter);
        }
    
        while (letters.Count > 0)
        {
            Console.Write(letters.Pop());
        }
    
        Console.WriteLine();

       
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
        }
        else
        {
            foreach (string message in logMessages)
            {
                Console.WriteLine(message);
            }
        }
        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("Svar: Det följer ordningen och växer av sig självt.");
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        // TODO:
        // Lägg till minst 4 egna varor med en loop.
        // Skriv ut hela listan.

        string[] additionalItems = { "Ägg", "Bananer", "Tomater", "Kaffe" };
        foreach (string item in additionalItems)
        {
            shoppingList.Add(item);
        }
        PrintListInfo(shoppingList, "Efter tillägg");

        // Fråga 1:
        // Vad betyder Count?
        Console.WriteLine("Svar 1: Antalet element i listan just nu.");

        // Fråga 2:
        // Vad betyder Capacity?
        Console.WriteLine("Svar 2: Hur många element som får plats i den list");
        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        Console.WriteLine("Svar 3: Att öka storleken innebär att en ny array skapas och allt innehåll kopieras över.");

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine("Svar 4: Nej. Du kan anropa TrimExcess() om du vill minska den.");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];
        for(int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }

        foreach (string day in weekdays)
        {
            Console.WriteLine(day);
        }

    

        // Fråga 1:
        // När passar en array bättre än en List?
        Console.WriteLine("Svar 1: När vi vet exakt hur många element vi behöver lagra och inte behöver ändra storleken på samlingen. Arrays är också mer minnes- och prestandaeffektiva för fasta storlekar.");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Svar 2: Det kommer att kasta ett IndexOutOfRangeException eftersom index 5 är utanför arrayens gränser (0-4).");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Svar 3: Eftersom arrays har en fast storlek som inte kan ändras efter att de har skapats. Detta gör att minnet kan allokeras effektivt.");
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        //ToDo: Skriv koden för CountWords
        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        char[] separators = new char[] { ' ', '.', '!', '?', ':', ';' };
        string [] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);    

        foreach (string word in words)
        {
            string lowerWord = word.ToLower();
            if (wordCounts.ContainsKey(lowerWord))
            {
                wordCounts[lowerWord]++;
            }
            else
            {
                wordCounts[lowerWord] = 1;
            }
        }
       
        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Svar: nyckeln är ordet (string) och värdet är antalet förekomster av det ordet (int).");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }

        
    }

    static bool CheckParentheses(string text)
    {
        // TODO:
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        Dictionary<char, char> matchingParentheses = new Dictionary<char, char>
        {
            [')'] = '(',
            [']'] = '[',
            ['}'] = '{'
        };


        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        Stack<char> openParentheses = new Stack<char>();
        foreach (char c in text)
        {
            if (matchingParentheses.ContainsValue(c))
            {
                openParentheses.Push(c);
            }
            else if (matchingParentheses.ContainsKey(c))
            {
                if (openParentheses.Count == 0 || openParentheses.Pop() != matchingParentheses[c])
                {
                    return false;
                }
            }
        }
    
        // Fråga:
        // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        Console.WriteLine("Svar: Dictionary + Stack är bättre för att en lookup behöver inte flera if/else-satser, vilket gör koden mer läsbar och lättare att underhålla.");

        return false;
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1: number1 ändras inte när number2 ändras eftersom int är en value type. När number2 tilldelas number1 skapas en kopia av värdet. Ändringar i number2 påverkar inte number1.");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2: ScoreValue är en struct, vilket är en value type. När score2 tilldelas score1 skapas en kopia av värdet. Ändringar i score2 påverkar inte score1.");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3: Product är en class, vilket är en reference type. När product2 tilldelas product1 skapas ingen ny kopia av objektet. Båda variablerna pekar på samma objekt i minnet. Ändringar i ett av dem påverkar det andra.");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4: Product är en reference type.");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5: Product-objektet ligger på heapen, medan variablerna product1 och product2 är referenser som ligger på stacken och pekar på samma objekt på heapen.");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6: Båda variablerna refererar till samma minnesadress på heapen, så ändringar via en referens syns när man använder den andra referensen.");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7: Stack<T> är en datastruktur som implementerar LIFO-principen, medan stacken i minnet är en del av datorns minneshantering där lokala variabler och method  lagras.");
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
