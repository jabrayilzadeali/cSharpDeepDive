using System.Reflection;

namespace Library;

public class LibraryBook
{

    // public string Id = Guid.NewGuid().ToString(); // ideally

    //  this value will be shared accross  
    public static int LastId { get; private set; } = 1; 
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public bool IsBorrowed { get; set; } = false;
    
    public LibraryBook(string title, string author)
    {
        this.Title = title;
        this.Author = author;
        this.Id = LastId;
        LastId++;
    }
    
    public void Borrow()
    {
        if (this.IsBorrowed) throw new Exception("You can't borrow twice");
        this.IsBorrowed = true;
    }
    
    public void Return()
    {
        if (!this.IsBorrowed) throw new Exception("You don't have the book to return it");
        this.IsBorrowed = false;
        
    }

}
