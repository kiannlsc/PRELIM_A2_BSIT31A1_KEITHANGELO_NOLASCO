using Microsoft.AspNetCore.Mvc;
using PRELIM_A2_BSIT31A1_KEITHANGELO_NOLASCO.Models;
using System.Collections.Generic;
using System.Linq;

namespace PRELIM_A2_BSIT31A1_KEITHANGELO_NOLASCO.Controllers
{
    public class LibraryController : Controller
    {
        private static List<Author> _authors = new List<Author>();
        private static List<Book> _books = new List<Book>();
        private static List<User> _users = new List<User>();

        static LibraryController()
        {
            var author = new Author
            {
                AuthorId = 1,
                Name = "Alice Oseman",
                Biography = "Alice Oseman is an award-winning author, illustrator, and screenwriter, known for the Heartstopper graphic novel series."
            };
            _authors.Add(author);

            _books.Add(new Book { BookId = 1, Title = "Heartstopper: Volume One", ISBN = "978-1444951387", AuthorId = author.AuthorId, IsBorrowed = false });
            _books.Add(new Book { BookId = 2, Title = "Heartstopper: Volume Two", ISBN = "978-1444951400", AuthorId = author.AuthorId, IsBorrowed = false });
            _books.Add(new Book { BookId = 3, Title = "Heartstopper: Volume Three", ISBN = "978-1444952773", AuthorId = author.AuthorId, IsBorrowed = false });
            _books.Add(new Book { BookId = 4, Title = "Heartstopper: Volume Four", ISBN = "978-1444952797", AuthorId = author.AuthorId, IsBorrowed = false });
            _books.Add(new Book { BookId = 5, Title = "Heartstopper: Volume Five", ISBN = "978-1444957655", AuthorId = author.AuthorId, IsBorrowed = false });
        }

        public IActionResult Index()
        {
            var booksWithAuthors = _books.Select(book =>
            {
                var author = _authors.FirstOrDefault(a => a.AuthorId == book.AuthorId);
                book.AuthorName = author?.Name ?? "Unknown";
                return book;
            }).ToList();

            return View(booksWithAuthors);
        }

        [HttpPost]
        public IActionResult AddBook(Book newBook)
        {
            if (newBook != null)
            {
                newBook.BookId = _books.Count + 1;
                _books.Add(newBook);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult BorrowBook(int bookId, string username)
        {
            var book = _books.FirstOrDefault(b => b.BookId == bookId && !b.IsBorrowed);
            if (book != null)
            {
                book.IsBorrowed = true;

                var user = _users.FirstOrDefault(u => u.Username == username);
                if (user == null)
                {
                    user = new User { Username = username, BorrowedBooks = new List<Book>() };
                    _users.Add(user);
                }
                user.BorrowedBooks.Add(book);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ReturnBook(int bookId, string username)
        {
            var user = _users.FirstOrDefault(u => u.Username == username);
            var book = _books.FirstOrDefault(b => b.BookId == bookId);

            if (user != null && book != null && book.IsBorrowed)
            {
                book.IsBorrowed = false;
                user.BorrowedBooks.Remove(book);
            }
            return RedirectToAction("Index");
        }
    }
}
