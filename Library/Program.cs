using Library;

Console.WriteLine("Hello, World!");

List<LibraryBook> books = [];

LibraryBook book1 = new LibraryBook("Javascript: zero to hero", "Ali");
LibraryBook book2 = new LibraryBook("c#: zero to hero", "Ceyhun");
LibraryBook book3 = new LibraryBook("Php: zero to hero", "Bahruz");

book1.Borrow();
// book1.Borrow();
var copy = book1;
copy.Return();
// copy.Return();

// book1 yuxarida yarananda IsBorrowed = false;
// book1 Borrow etdi true oldu
// copy.Return() eyni obyekte baxir o IsBorrowed = false etdi yeniden
Console.WriteLine(book1.IsBorrowed); // false



// Id-ler avtomatik generate olunur
Console.WriteLine(book1.Id);
Console.WriteLine(book2.Id);
Console.WriteLine(book3.Id);
