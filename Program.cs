//Exercise1
    // // 1.
    // List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
    //
    // // 2.
    // Console.WriteLine("All Grades:");
    // grades.ForEach(g => Console.Write(g + " "));
    //         
    // Console.WriteLine("\nCount: " + grades.Count);
    // Console.WriteLine("First: " + grades.First());
    // Console.WriteLine("Last: " + grades.Last());
    //
    // // 3.
    // var sortedGrades = grades.OrderBy(g => g).ToList();
    // Console.WriteLine("\nSorted Grades:");
    // sortedGrades.ForEach(g => Console.Write(g + " "));
    //
    // // 4.
    // var firstAbove90 = grades.FirstOrDefault(g => g > 90);
    // Console.WriteLine("\nFirst grade > 90: " + firstAbove90);
    //
    // // 5.
    // var failingGrades = grades.Where(g => g < 75).ToList();
    // Console.WriteLine("Failing Grades:");
    // failingGrades.ForEach(g => Console.Write(g + " "));
    //
    // // 6.
    // grades.RemoveAll(g => g < 75);
    // Console.WriteLine("\nAfter Removing Failing Grades:");
    // grades.ForEach(g => Console.Write(g + " "));
    //
    // // 7.
    // bool hasHundred = grades.Any(g => g == 100);
    // Console.WriteLine("\nContains 100? " + hasHundred);
    //
    //
    // List<string> gradeStrings = grades
    //     .Select(g => $"Grade: {g}")
    //     .ToList();
    //
    // Console.WriteLine("String List:");
    // gradeStrings.ForEach(s => Console.WriteLine(s));




// Exercise02
    // // 1.
    // SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>()
    // {
    //     {500, "Ahmed"},
    //     {200, "Sara"},
    //     {800, "Ali"},
    //     {350, "Mona"}
    // };
    //
    // // 2.
    // Console.WriteLine("Leaderboard:");
    // foreach (var item in leaderboard)
    // {
    //     Console.WriteLine($"{item.Key} : {item.Value}");
    // }
    //
    // // 3.
    // Console.WriteLine("\nFirst Key: " + leaderboard.First().Key);
    // Console.WriteLine("First Value: " + leaderboard.First().Value);
    //
    // // 4.
    // Console.WriteLine("\nContains 500? " + leaderboard.ContainsKey(500));
    //
    // // 5.
    // if (leaderboard.TryGetValue(999, out string player))
    //     Console.WriteLine(player);
    // else
    //     Console.WriteLine("Score 999 not found");
    //
    // // 6.
    // leaderboard.Remove(200);
    //
    // Console.WriteLine("\nAfter removing 200:");
    // foreach (var item in leaderboard)
    // {
    //     Console.WriteLine($"{item.Key} : {item.Value}");
    // }
    
    
    
    
//Exercise03
    // // 1.
    //     Dictionary<string, string> phoneBook = new Dictionary<string, string>()
    //     {
    //         {"Ahmed", "01011111111"},
    //         {"Sara", "01022222222"},
    //         {"Ali", "01033333333"},
    //         {"Mona", "01044444444"}
    //     };
    //
    //     // 2.
    //     phoneBook["Omar"] = "01055555555";
    //     phoneBook["Ahmed"] = "99999999999";
    //
    //     // 3.
    //     try
    //     {
    //         phoneBook.Add("Ahmed", "123");
    //     }
    //     catch (Exception ex)
    //     {
    //         Console.WriteLine("Error: " + ex.Message);
    //     }
    //
    //     // 4.
    //     bool added = phoneBook.TryAdd("Ahmed", "123");
    //     Console.WriteLine("TryAdd success? " + added);
    //
    //     // 5.
    //     Console.WriteLine("Contains 'Khaled'? " + phoneBook.ContainsKey("Khaled"));
    //
    //     // 6.
    //     string result = phoneBook.ContainsKey("Khaled")
    //         ? phoneBook["Khaled"]
    //         : "Not Found";
    //
    //     Console.WriteLine("Khaled: " + result);
    //     
    //     // 7.
    //     Console.WriteLine("\nKeys:");
    //     Console.WriteLine(string.Join(" , ", phoneBook.Keys));
    //
    //     Console.WriteLine("Values:");
    //     Console.WriteLine(string.Join(" , ", phoneBook.Values));
    
    
    
//Exercise04
    // // 1.
    // HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    //
    // // 2. Add emails
    // emails.Add("ahmed@test.com");
    // emails.Add("AHMED@test.com");
    // emails.Add("sara@test.com");
    // emails.Add("Sara@Test.Com");
    //
    // // 3.
    // Console.WriteLine("Count: " + emails.Count);
    //
    // Console.WriteLine("Emails:");
    // foreach (var email in emails)
    // {
    //     Console.WriteLine(email);
    // }
    //
    // // 4.
    // HashSet<int> setA = new HashSet<int> {1,2,3,4,5};
    // HashSet<int> setB = new HashSet<int> {4,5,6,7,8};
    //
    // // Union
    // var union = new HashSet<int>(setA);
    // union.UnionWith(setB);
    // Console.WriteLine("\nUnion:");
    // foreach (var x in union) Console.Write(x + " ");
    //
    // // Intersection
    // var intersect = new HashSet<int>(setA);
    // intersect.IntersectWith(setB);
    // Console.WriteLine("\nIntersect:");
    // foreach (var x in intersect) Console.Write(x + " ");
    //
    // // Except
    // var except = new HashSet<int>(setA);
    // except.ExceptWith(setB);
    // Console.WriteLine("\nExcept (A - B):");
    // foreach (var x in except) Console.Write(x + " ");
    //
    // // 6.
    // HashSet<int> subset = new HashSet<int> {1,2};
    // Console.WriteLine("\nIs {1,2} subset of A? " + subset.IsSubsetOf(setA));
    
    
    
//Exercise05

    // Queue<string> printerQueue = new Queue<string>();
    //
    // printerQueue.Enqueue("Report.pdf");
    // printerQueue.Enqueue("Invoice.pdf");
    // printerQueue.Enqueue("Letter.docx");
    // printerQueue.Enqueue("Resume.pdf");
    // printerQueue.Enqueue("Photo.jpg");
    //
    // // 1.
    // Console.WriteLine("Queue contents:");
    // foreach (var doc in printerQueue)
    // {
    //     Console.WriteLine(doc);
    // }
    // Console.WriteLine("Count: " + printerQueue.Count);
    //
    // // 2.
    // Console.WriteLine("\nNext to print (Peek): " + printerQueue.Peek());
    //
    // // 3.
    // Console.WriteLine("\nPrinting process:");
    // while (printerQueue.Count > 0)
    // {
    //     string doc = printerQueue.Dequeue();
    //     Console.WriteLine("Printing: " + doc);
    // }
    //
    // // 4.
    // Console.WriteLine("\nTryDequeue on empty queue:");
    //
    // if (printerQueue.TryDequeue(out string result))
    // {
    //     Console.WriteLine("Printing: " + result);
    // }
    // else
    // {
    //     Console.WriteLine("Queue is empty, nothing to dequeue");
    // }
    
    
    
//Exercise06
    // 1.
    Stack<string> history = new Stack<string>();

    history.Push("google.com");
    history.Push("github.com");
    history.Push("stackoverflow.com");
    history.Push("youtube.com");
    history.Push("claude.ai");

    // 2.
    Console.WriteLine("Current page: " + history.Peek());

    Console.WriteLine("\nGoing back...");

    // 3.
    for (int i = 0; i < 3; i++)
    {
        if (history.Count > 0)
        {
            Console.WriteLine("Leaving: " + history.Pop());
        }
    }

    // 4.
    Console.WriteLine("\nCurrent page after back: " + history.Peek());

    // 5.
    Console.WriteLine("\nTrying TryPop on empty stack...");

    Stack<string> emptyStack = new Stack<string>();

    if (emptyStack.TryPop(out string result))
    {
        Console.WriteLine("Popped: " + result);
    }
    else
    {
        Console.WriteLine("Stack is empty — nothing to pop!");
    }