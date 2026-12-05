using LabApp.Models;

namespace LabApp.Models.Ef;

public class OutClassName(IEnumerable<Book> all)
{
    public IEnumerable<Book> All { get; } = all;
}

public class EfBookService(AppDbContext context): iBookservice
{
    public OutClassName findAll()
    {
       return new OutClassName(context.Books.ToList());
    }

    public Book? findById(int Id)
    {
        return context.Books.FirstOrDefault(x => x.Id == Id);
    }

    public void add(Book book)
    {
      context.Books.Add(book);
      context.SaveChanges();
    }

    public void update(Book book)
    {
       context.Books.Update(book);
       context.SaveChanges();
    }

    public void delete(int Id)
    {
        var book = context.Books.FirstOrDefault(x => x.Id == Id);
        if (book != null)
        {
            return;
        }
        context.Books.Remove(book);
        context.SaveChanges();
    }
}