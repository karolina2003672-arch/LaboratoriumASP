using LabApp.Models.Ef;
using Microsoft.EntityFrameworkCore;

namespace LabApp.Models;

public class BookService : iBookservice
    {
        private readonly AppDbContext _db;
        public BookService(AppDbContext db) => _db = db;

        public async Task<PagedResult<Book>> GetPageAsync(int page, int pageSize, string? search = null)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            IQueryable<Book> q = _db.Books.AsNoTracking();                 // odczyt bez śledzenia zmian
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(b => b.Title.Contains(search));
            var total = await q.CountAsync();
            var items = await q.OrderBy(b => b.Title)
                .Skip((page - 1) * pageSize).Take(pageSize)  // stronicowanie
                .ToListAsync();
            return new PagedResult<Book>(items, page, pageSize, total);
        }

        public OutClassName findAll()
        {
            throw new NotImplementedException();
        }

        public Book? findById(int Id)
        {
            throw new NotImplementedException();
        }

        public void add(Book book)
        {
            throw new NotImplementedException();
        }

        public void update(Book book)
        {
            throw new NotImplementedException();
        }

        public void delete(int Id)
        {
            throw new NotImplementedException();
        }
    }

