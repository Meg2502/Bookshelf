using Bookshelf.ViewModels;
using BookshelfBL.Models;
using BookshelfBL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using MySqlX.XDevAPI.Common;

namespace Bookshelf.Controllers
{
    public class SearchController : Controller
    {
        private readonly SearchService _searchservice;
        public SearchController(SearchService searchservice)
        {
            _searchservice = searchservice;
        }


        [HttpGet]
        public IActionResult Search(string searchString)
        {
            if (String.IsNullOrWhiteSpace(searchString))
            {
                return View("NoResultsFound");
            }

            

            SearchResult result = _searchservice.GetSearchResults(searchString);


            //foreach (var book in result.Books)
            //{
            //    Books.Add(new BookSearchViewModel
            //    {
            //        Id = book.Id,
            //        Title = book.Title,
            //        AuthorName = book.Author.Name 
            //    });
            //}

            //foreach (var author in result.Authors)
            //{
            //    Authors.Add(new AuthorSearchViewModel
            //    {
            //        Id = author.Id,
            //        Name = author.Name,
            //        Birthdate = author.Birthdate
            //    });
            //}

            SearchResultsViewModel viewModel = new SearchResultsViewModel
            {
                SearchString = searchString,
                Books = result.Books,
                Authors = result.Authors
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult SearchBooksToLog(string? booksearch)
        {

            if (String.IsNullOrWhiteSpace(booksearch))
            {

                return View(new LogBookResultsViewModel());
            }
            

            List<BookModel> bookresults = _searchservice.SearchBooksToLog(booksearch); //hier krijg je Businessmodel terug


            LogBookResultsViewModel viewModel = new LogBookResultsViewModel //maak er een viewmodel van
            {
                SearchString = booksearch,
                Books = bookresults,

            };

            return View(viewModel);
        }







        //public List<object> LoadSearchResults(List<AuthorModel> authorsforlist, List<BookModel> booksforlist)
        //{
        //        foreach (AuthorModel author in authorsforlist)
        //        {
        //            SearchResult.AddRange(authorsforlist);
        //        }

        //        foreach (BookModel book in booksforlist)
        //        {
        //            SearchResult.AddRange(booksforlist);
        //        }
        //    return SearchResult;

        //}


        //public async Task<IActionResult> Search(string searchString)
        //{
        //    if (SearchResult == null)
        //    {
        //        return string("No results found");
        //    }

        //    var bookresults = from b in BookSearchResult select b;
        //    var authorresults = from a in AuthorSearchResult select a;

        //    if (!String.IsNullOrEmpty(searchString))
        //    {
        //        bookresults = bookresults.Where(b => b.Title!.ToUpper().Contains(searchString.ToUpper()))
        //        || authorresults = authorresults.Where(a => a.Name!.ToUpper().Contains(searchString.ToUpper());
        //    }

        //    return ViewResult(await results.ToListAsync());
        //}
    }
}
