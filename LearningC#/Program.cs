List<string> todoitems = new List<string>();

bool running = true;

while (running == true){
    Console.WriteLine("Do you want to (A) add an item");
    Console.WriteLine("(B) remove an item");
    Console.WriteLine("(C) View your items");
    Console.WriteLine("(D) Exit");

    string userchoice = Console.ReadLine().ToLower();

    switch (userchoice)
    {
        case "a":
            Console.WriteLine("What task would you like to add?");
            string addingtask = Console.ReadLine();

            todoitems.Add(addingtask);

            break;

        case "b":
            Console.WriteLine("What would you like to remove? (use number to indicate item)");

            for (int i = 0; i < todoitems.Count; i++){
                Console.WriteLine($"{i + 1}. { todoitems[i]}");
            }

            int removechoice = int.Parse(Console.ReadLine());
            todoitems.RemoveAt(removechoice - 1);

            break;

        case "c":
            foreach (var item in todoitems)
            {
                Console.WriteLine($"* {item}");
            }
            break;

        case "d":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid Option");
            break;

    }
}