//using LibraryAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kiss_Mate_BackEnd.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Kiss_Mate_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly LibraryDbConn _context;

        public BookController(LibraryDbConn context)
        {
            _context = context;
        }

        // GET api/book
        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            try
            {
                var books = await _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.Category)
                    .ToListAsync();

                var result = books.Select(b => new
                {
                    b.BookId,
                    b.Title,
                    b.PublishDate,
                    b.AuthorId,
                    AuthorName = b.Author?.AuthorName,
                    b.CategoryId,
                    CategoryName = b.Category?.CategoryName
                }).ToList();

                return StatusCode(200, new { Message = "Books retrieved", result });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Unable to connect to any of the specified MySQL hosts" });
            }
        }
    }
}