using BookshelfBL.Models;
using Bookshelf.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using BookshelfBL.Services;

namespace Bookshelf.Controllers
{
    public class DiscoverController : Controller
    {
        private readonly AuthorService _authorService;
        private readonly BookService _bookService;
        public DiscoverController (BookService bookService, AuthorService authorService)
        {
            _authorService = authorService;
            _bookService = bookService;
        }


        //[HttpGet]
        //public IActionResult Index()
        //{
        //    List<AuthorModel> authorsforlist = _authorService.GetAuthorsDD();
        //    List<BookModel> booksforlist = _bookService.GetAllBooksForSearch();

        //    if (authorsforlist == null || booksforlist == null)
        //    {
        //       // return (ErrorMessage: "Sorry, no books or authors found yet." ); //fix
        //    }
        //    return View();
        //}
    }
}
