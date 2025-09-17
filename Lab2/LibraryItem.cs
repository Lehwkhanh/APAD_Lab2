using System;

namespace Lab2
{
    // Abstract base class
    public abstract class LibraryItem
    {
        public string Title { get; private set; }
        public string Author { get; private set; }
        public DateTime PublicationDate { get; private set; }
        public bool Available { get; protected set; }

        public LibraryItem(string title, string author, DateTime publicationDate)
        {
            Title = title;
            Author = author;
            PublicationDate = publicationDate;
            Available = true;
        }

        public abstract void Checkout();
        public abstract void ReturnItem();
    }
}
