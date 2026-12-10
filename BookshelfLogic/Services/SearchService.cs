using BookshelfBL.Helpers.Mappers;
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
                List<Genre> genres = new List<Genre>();

                // Hier BookGenre overzetten naar een lijst met ints
                if (dto.BookGenre != null)
                {
                    foreach (int genreid in dto.BookGenre)
                    {
                        genres.Add((Genre)genreid);
                    }
                }

                AuthorModel Author = AuthorMapper.MapToBusiness(dto.Author);

                results.Books.Add(new BookModel(dto.Id, dto.Title, Author, genres, dto.Description, dto.ReleaseDate, dto.Publisher));
            }

            foreach (AuthorDTO dto in _repo.GetAuthorSearchResults(searchstring))
            {
                results.Authors.Add(new AuthorModel(dto.Name, dto.Id, dto.Birthdate, dto.Gender, dto.Biography));
            }

            return results;
        }

        public List<BookModel> SearchBooksToLog(string booksearch)
        {
            List<BookModel> bookresults = new List<BookModel>();

            foreach (BookDTO dto in _repo.GetBookSearchResults(booksearch))
            {
                List<Genre> genres = new List<Genre>();

                // Hier BookGenre overzetten naar een lijst met ints
                if (dto.BookGenre != null)
                {
                    foreach (int genreid in dto.BookGenre)
                    {
                        genres.Add((Genre)genreid);
                    }
                }

                AuthorModel Author = AuthorMapper.MapToBusiness(dto.Author);

                bookresults.Add(new BookModel(dto.Id, dto.Title, Author, genres, dto.Description, dto.ReleaseDate, dto.Publisher));
            }
            return bookresults;
        }
    }
}
