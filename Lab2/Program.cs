using System;

namespace Lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var catalog = new LibraryCatalog();
            // Add sample items
            catalog.AddItem(new Book("The Great Gatsby", "F. Scott Fitzgerald", new DateTime(1925, 4, 10), "Classic"));
            catalog.AddItem(new Book("1984", "George Orwell", new DateTime(1949, 6, 8), "Dystopian"));
            catalog.AddItem(new DVD("Inception", "Christopher Nolan", new DateTime(2010, 7, 16), 148));
            catalog.AddItem(new DVD("The Matrix", "The Wachowskis", new DateTime(1999, 3, 31), 136));

            while (true)
            {
                catalog.DisplayItems();
                Console.WriteLine("Options: \n1) Find Item \n2) Checkout \n3) Return \n4) Exit");
                Console.Write("Choose an option: ");
                var input = Console.ReadLine();
                if (input == "1")
                {
                    Console.Write("Enter title or author to search: ");
                    var search = Console.ReadLine();
                    var found = catalog.FindItem(search);
                    if (found.Count == 0)
                        Console.WriteLine("No items found.");
                    else
                        foreach (var item in found)
                            Console.WriteLine($"Found: {item.Title} by {item.Author} | Available: {item.Available}");
                }
                else if (input == "2")
                {
                    Console.Write("Enter title to checkout: ");
                    var title = Console.ReadLine();
                    var item = catalog.FindItem(title).FirstOrDefault(i => i.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
                    if (item != null)
                        item.Checkout();
                    else
                        Console.WriteLine("Item not found.");
                }
                else if (input == "3")
                {
                    Console.Write("Enter title to return: ");
                    var title = Console.ReadLine();
                    var item = catalog.FindItem(title).FirstOrDefault(i => i.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
                    if (item != null)
                        item.ReturnItem();
                    else
                        Console.WriteLine("Item not found.");
                }
                else if (input == "4")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option.");
                }
            }
        }
    }
}
