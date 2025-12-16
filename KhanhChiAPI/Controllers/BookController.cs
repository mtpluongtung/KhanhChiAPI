using KhanhChiAPI.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace KhanhChiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BookContext _context;
        public BooksController(BookContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<Book> GetAll()
        {
            return _context.Books.ToList();
        }

        // GET /api/books/search?keyword=...
        [HttpGet("search")]
        public IEnumerable<Book> Search(string keyword)
        {
            return _context.Books
                .Where(b => b.Title.Contains(keyword) || b.Author.Contains(keyword))
                .ToList();
        }

        // GET /api/books/maxprice
        [HttpGet("maxprice")]
        public Book MaxPrice()
        {
            return _context.Books
                .OrderByDescending(b => b.Price)
                .First();
        }
    }
}
