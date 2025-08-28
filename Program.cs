using Microsoft.EntityFrameworkCore;
using Sql2;


#region Eager Loading


using var context = new LibraryContext();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("BOOKS BY AUTHOR");
Console.ResetColor();
var books = context.Authors
    .Include(b=>b.Books)
    .ToList();

foreach (var book in books)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(book.FirstName + " " + book.LastName);
    Console.ResetColor();
    foreach (var b in book.Books)
    {
        Console.WriteLine("   " + b.Name);
    }

}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("BOOKS BY CATEGORY");
Console.ResetColor();

var books2 = context.Categories
    .Include(b => b.Books)
    .ToList();
foreach (var book in books2)
    {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(book.Name);
    Console.ResetColor();
    foreach (var b in book.Books)
    {
        Console.WriteLine("   " + b.Name);
    }
}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("BOOKS BY TOPIC");
Console.ResetColor();

var books3 = context.Themes
    .Include(b => b.Books)
    .ToList();
foreach (var book in books3)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(book.Name);
    Console.ResetColor();
    foreach (var b in book.Books)
    {
        Console.WriteLine("   " + b.Name);
    }

}
#endregion

Console.WriteLine();

#region Explicit Loading

using var context2 = new LibraryContext();

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("BOOKS BY AUTHOR (Explicit Loading)");
Console.ResetColor();
var authors = context2.Authors.ToList();
foreach (var auth in authors)
    {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(auth.FirstName + " " + auth.LastName);
    Console.ResetColor();
    context2.Books
        .Where(b=>b.IdAuthor==auth.Id)
        .Load();

    foreach (var b in auth.Books)
    {
        Console.WriteLine("   " + b.Name);
    }
}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("BOOKS BY CATEGORY (Explicit Loading)");
Console.ResetColor();
var authors2 = context2.Categories.ToList();
foreach(var auth in authors2)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(auth.Name);
    Console.ResetColor();
    context2.Books
        .Where(b => b.IdCategory == auth.Id)
        .Load();
    foreach (var b in auth.Books)
    {
        Console.WriteLine("   " + b.Name);
    }
}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("BOOKS BY TOPIC (Explicit Loading)");
Console.ResetColor();
var authors3 = context2.Themes.ToList();
foreach (var auth in authors3)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(auth.Name);
    Console.ResetColor();
    context2.Books
        .Where(b => b.IdThemes == auth.Id)
        .Load();
    foreach (var b in auth.Books)
    {
        Console.WriteLine("   " + b.Name);
    }
}

#endregion

Console.WriteLine();

#region Lazy Loading

using var context3 = new LibraryContext();
Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("BOOKS BY AUTHOR (Lazy Loading)");
Console.ResetColor();
var authors4 = context3.Authors.ToList();
Console.WriteLine();
foreach (var auth in authors4)
    {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(auth.FirstName + " " + auth.LastName);
    Console.ResetColor();
    foreach (var b in auth.Books)
    {
        Console.WriteLine("   " + b.Name);
    }
}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("BOOKS BY CATEGORY (Lazy Loading)");
Console.ResetColor();
var authors5 = context3.Categories.ToList();
foreach (var auth in authors5)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(auth.Name);
    Console.ResetColor();
    foreach (var b in auth.Books)
    {
        Console.WriteLine("   " + b.Name);
    }
}

Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("BOOKS BY TOPIC (Lazy Loading)");
Console.ResetColor();
var authors6 = context3.Themes.ToList();
foreach (var auth in authors6)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(auth.Name);
    Console.ResetColor();
    foreach (var b in auth.Books)
    {
        Console.WriteLine("   " + b.Name);
    }
}
#endregion