using System;

namespace Lab2
{
    public class DVD : LibraryItem
    {
        public int RuntimeMinutes { get; private set; }

        public DVD(string title, string author, DateTime publicationDate, int runtimeMinutes)
            : base(title, author, publicationDate)
        {
            RuntimeMinutes = runtimeMinutes;
        }

        public override void Checkout()
        {
            if (Available)
            {
                Available = false;
                Console.WriteLine($"DVD '{Title}' checked out.");
            }
            else
            {
                Console.WriteLine($"DVD '{Title}' is not available.");
            }
        }

        public override void ReturnItem()
        {
            if (!Available)
            {
                Available = true;
                Console.WriteLine($"DVD '{Title}' returned.");
            }
            else
            {
                Console.WriteLine($"DVD '{Title}' was not checked out.");
            }
        }
    }
}
