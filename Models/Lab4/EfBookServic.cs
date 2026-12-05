namespace LabApp.Models.Ef;

public class EfBookService(AppDbontext context): iBookservice
{
    public IEnumerable<Book> findAll()
    {
       
    }

    public Book? findById(int Id)
    {
        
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