using AspNetCoreGeneratedDocument;
using Bookshelf.ViewModels;
using BookshelfBL;
using BookshelfBL.Models;
using BookshelfBL.Services;
using Google.Protobuf;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;


namespace Bookshelf.Controllers
{
    public class BookController : Controller
    {
        private readonly AuthorService _authorService ; //Bad example, create an object of the authorservice class
        
        private readonly BookService _bookService;

        public BookController(BookService bookService, AuthorService authorservice)
        {
            _bookService = bookService;
            _authorService = authorservice;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AllBooks()
        {
            return View();
        }

      

        [HttpGet]
        public IActionResult AddBook()
        {
            List<AuthorModel> authorsdd = _authorService.GetAuthorsDD();
            List<SubjectModel> subjects = _bookService.GetAllSubjects();

            
            var model = new CreateBookViewModel
            {
                ExistingAuthors = authorsdd,
                BookSubjects = subjects
            };
            
     

            return View(model);
        }



        [HttpPost]
        public IActionResult AddBook(CreateBookViewModel Book)
        {
            if (!ModelState.IsValid)
            {
                Book.ExistingAuthors = _authorService.GetAuthorsDD();   //elke keer als t niet lukt doet ie de lijst met auteurs weer in de dropdown laden
                return View(Book);
            }

            if (Book.Publisher == null)
            {
                Book.Publisher = "Unknown";
            }

            if (Book.SelectedGenres.Count == 0)
            {
                Book.SelectedGenres.Add(Genre.Unknown);
            }



            CreateBookModel book = new CreateBookModel(Book.Title, Book.AuthorId, Book.SelectedGenres,
                Book.Description, Book.ReleaseDate, Book.Publisher, Book.BookSubjects);

            try 
            { 
                _bookService.CreateBook(book);
                return RedirectToAction(nameof(AllBooks));
            }
            catch (InvalidOperationException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);

                Book.ExistingAuthors = _authorService.GetAuthorsDD();
                Book.BookSubjects = _bookService.GetAllSubjects();

                return View(Book);
            }

             
        }
    }
}
