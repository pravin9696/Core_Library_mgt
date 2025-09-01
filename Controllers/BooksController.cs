using Core_Library_mgt.Models;
using Microsoft.AspNetCore.Mvc;

namespace Core_Library_mgt.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryDBContext dbo;
        public BooksController(LibraryDBContext _dbo)
        {
            dbo = _dbo;
        }
        public IActionResult Index()
        {
            List<Book> books = dbo.Books.ToList();
            return View(books);
        }
        public IActionResult AddBook()
            {
             return View();
            }
        public IActionResult DeleteBook(int id) {
            var bk= dbo.Books.Find(id);
            if(bk != null)
            {
                dbo.Books.Remove(bk);
                dbo.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult EditBook(int id)
        {
            var bk = dbo.Books.Find(id);    
            if(bk != null)
            {
                return View(bk);
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult EditBook(Book bk)
        {
            var book = dbo.Books.Find(bk.Id);
            if(book != null)
            {
                book.Title = bk.Title;
                book.Author = bk.Author;
                book.Genre = bk.Genre;
                book.Year = bk.Year;
                dbo.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(bk);
        }
    }
}
