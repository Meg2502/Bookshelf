using System;
using System.Collections.Generic;
using System.Text;
using BookshelfDAL;
using BookshelfDAL.Book;
using BookshelfDAL.Interfaces;
using BookshelfDAL.Author;
using BookshelfBL.Models;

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
    }
}
