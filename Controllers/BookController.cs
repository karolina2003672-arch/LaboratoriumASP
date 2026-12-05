using LabApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace LabApp.Controllers;

public class BookController : Controller
{  private readonly iBookservice _books;
    public BookController(iBookservice books) => _books = books;
    // GET

    public IActionResult Index()
    {
        return View(model:BookStoreMemory.Books);
    }
    public IActionResult Details(int id)
    {
        var book = BookStoreMemory.Books.FirstOrDefault(b => b.Id == id);
        return book is null ? NotFound() : View(book);
    }
[HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(BookFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return  View(model);
        }
        BookStoreMemory.Books.Add(new Book()
        {
            Id = BookStoreMemory.Books.Select(x => x.Id).DefaultIfEmpty().Max() + 1,
            Title = model.Title,
            Author = model.Author,
            Price = model.Price,
            NumPages =  model.NumPages,
            Isbn = model.Isbn,
            PublicationDate = model.PublicationDate
        });
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var book = BookStoreMemory.Books.FirstOrDefault(b => b.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        return View(new BookFormViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            NumPages = book.NumPages,
            Isbn = book.Isbn,
            PublicationDate = book.PublicationDate
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(BookFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var book = BookStoreMemory.Books.FirstOrDefault(b => b.Id == model.Id);
        if (book is null)
        {
            return NotFound();
        }

        book.Title = model.Title;
        book.Author = model.Author;
        book.Price = model.Price;
        book.NumPages = model.NumPages;
        book.Isbn = model.Isbn;
        book.PublicationDate = model.PublicationDate;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var book = BookStoreMemory.Books.FirstOrDefault(b => b.Id == id);
        if (book is null)
        {
            return NotFound();
        }

        BookStoreMemory.Books.Remove(book);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult ByYear(int year)
    {
        var books = BookStoreMemory.Books
            .Where(b => b.PublicationDate.HasValue && b.PublicationDate.Value.Year == year)
            .ToList();
       /* filtruj listę po roku, zwróć widok Index */
        return View("index", books);

    }

    public IActionResult ByIsbn(string isbn)
    {
        if(string.IsNullOrWhiteSpace(isbn)){
            return NotFound();
        }

        var book = BookStoreMemory.Books.FirstOrDefault(b => b.Isbn == isbn);
        if (book == null)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id = book.Id });
    }
}