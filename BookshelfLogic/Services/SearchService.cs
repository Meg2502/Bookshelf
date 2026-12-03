using BookshelfBL.Models;
using BookshelfDAL;
using BookshelfDAL.DTO;
using BookshelfDAL.Interfaces;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Services
{
    public class SearchService
    {
        private readonly ISearchRepo _repo;
        public SearchService(ISearchRepo repo)
        {
            _repo = repo;
        }
        public SearchResult GetSearchResults(string searchstring)
        {
            SearchResult results = new SearchResult();
 
            foreach (BookDTO dto in _repo.GetBookSearchResults(searchstring))
            {
                results.Books.Add(new BookSearchModel(dto.Id, dto.Title, dto.AuthorName));
            }

            foreach (AuthorDTO dto in _repo.GetAuthorSearchResults(searchstring))
            {
                results.Authors.Add(new AuthorSearchModel(dto.Id, dto.Name, dto.Birthdate));
            }

            return results;
        }

        public List<BookSearchModel> SearchBooksToLog(string booksearch)
        {
            List<BookSearchModel> bookresults = new List<BookSearchModel>();

            foreach (BookDTO dto in _repo.GetBookSearchResults(booksearch))
            {
                bookresults.Add(new BookSearchModel(dto.Id, dto.Title, dto.AuthorName));
            }
            return bookresults;
        }
    }
}
