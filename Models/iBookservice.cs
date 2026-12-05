using LabApp.Models.Ef;
using Microsoft.EntityFrameworkCore;

namespace LabApp.Models;

public interface iBookservice
{
    IEnumerable<Book> findAll();
    Book? findById(int Id);
    void add(Book book);
    void update(Book book);
    void delete(int Id);
}
public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
