using System;
using System.Collections.Generic;
using System;
using System.Linq;

namespace Lab2
{
    public class LibraryCatalog
    {
        private List<LibraryItem> items = new List<LibraryItem>();

        public void AddItem(LibraryItem item)
        {
            items.Add(item);
        }

        public List<LibraryItem> FindItem(string search)
        {
            return items.Where(i => i.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                    i.Author.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public void DisplayItems()
        {
            Console.WriteLine();
            var defaultColor = Console.ForegroundColor;
            
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========================================= LIBRARY CATALOG =========================================");
          
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"{ "Type",-6} | { "Title",-25} | { "Author",-20} | { "Year",-4} | { "Extra",-20} | { "Status",-10}");
            Console.ForegroundColor = defaultColor;
            Console.WriteLine(new string('-', 99));
            foreach (var item in items)
            {
               
                if (item is Book)
                    Console.ForegroundColor = ConsoleColor.Cyan;
                else if (item is DVD)
                    Console.ForegroundColor = ConsoleColor.Magenta;
                else
                    Console.ForegroundColor = defaultColor;
                string type = item is Book ? "Book" : item is DVD ? "DVD" : "Item";
                Console.Write($"{type,-6}  ");
              
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"{item.Title,-25}  ");
               
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write($"{item.Author,-20}  ");
               
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"{item.PublicationDate.Year,-4}  ");
                
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                string extra = item is Book b ? $"Genre: {b.Genre}" : item is DVD d ? $"Runtime: {d.RuntimeMinutes} min" : "";
                Console.Write($"{extra,-20}  ");
                
                if (item.Available)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.Red;
                string status = item.Available ? "Available" : "Checked out";
                Console.WriteLine($"{status,-10}");
                Console.ForegroundColor = defaultColor;
            }
            Console.WriteLine(new string('=', 99));
        }
    }
}
