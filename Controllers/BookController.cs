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
            Id = BookStoreMemory.Books.Max(x => x.Id)+1,
            Title = model.Title,
            Author = model.Author,
            Price = model.Price,
            NumPages =  model.NumPages,
            Isbn = model.Isbn,
            PublicationDate = model.PublicationDate
        });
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