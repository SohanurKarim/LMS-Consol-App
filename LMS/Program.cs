using System;
using System.Collections.Generic;

// Here coding for base class called "LibraryItem" 
class LibraryItem
{
    //Here coding for properties
    public string Title { get; set; }
    public int ItemId { get; set; }
    public bool IsAvailable { get; set; }

    //Here coding for constructor of LibraryItem class
    public LibraryItem(string title, int itemId, bool isAvailable = true)
    {
        Title = title;
        ItemId = itemId;
        IsAvailable = isAvailable;
    }

    //Here coding for method to display info
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Item ID: {ItemId}");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Available: {IsAvailable}");
    }
}

// Here coding for 1st Derived class: Book
class Book : LibraryItem
{
    //Here coding for property Author
    public string Author { get; set; }

    //Here coding for constructor of Book class
    public Book(string title, int itemId, string author, bool isAvailable = true)
        : base(title, itemId, isAvailable)
    {
        Author = author;
    }

    //Here coding for override method to display info
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Author: {Author}");
    }
}

// Here coding for 2nd Derived class: Magazine
class Magazine : LibraryItem
{
    //Here coding for property IssueNumber
    public int IssueNumber { get; set; }

    //Here coding for constructor of Magazine class
    public Magazine(string title, int itemId, int issueNumber, bool isAvailable = true)
        : base(title, itemId, isAvailable)
    {
        IssueNumber = issueNumber;
    }

    //Here coding for override method to display info
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Issue Number: {IssueNumber}");
    }
}

// Here coding for Main Program
class Program
{
    static void Main(string[] args)
    {
        // Here coding for Library items
        Book book1 = new Book("Bangla", 101, "Jasimuddin");
        Book book2 = new Book("Math", 102, "Tesla");
        Magazine mag1 = new Magazine("National Geographic", 201, 56);

        // Here coding for Store items in a list
        List<LibraryItem> libraryItems = new List<LibraryItem> { book1, book2, mag1 };

        // Here coding for Display all items
        Console.WriteLine("Library Items:");
        foreach (var item in libraryItems)
        {
            item.DisplayInfo();
            Console.WriteLine("----------------------");
        }

        //Here coding for Borrow a book
        Console.WriteLine("Borrowing book1...");
        book1.IsAvailable = false;
        

        // Here coding for Display info again to show updated availability
        Console.WriteLine("\nUpdated Library Items:");
        foreach (var item in libraryItems)
        {
            item.DisplayInfo();
            Console.WriteLine("----------------------");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
