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
            List<BookModel> bookresults = new List<BookModel>();
            List<AuthorModel> authorresults = new List<AuthorModel>();

            var (booksearchresults, authorsearchresults) = _repo.GetSearchResults(searchstring)
                
            ;

            foreach (BookDTO dto in booksearchresults)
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

                List<SubjectModel> subjects = new List<SubjectModel>();
                if (dto.BookSubjects != null)
                {
                    foreach (SubjectDTO subject in dto.BookSubjects)
                    {
                        subjects.Add(SubjectMapper.MapToBusiness(subject));
                    }
                }

                AuthorModel Author = AuthorMapper.MapToBusiness(dto.Author);
                bookresults.Add(new BookModel(dto.Id, dto.Title, Author, genres, dto.Description, dto.ReleaseDate, dto.Publisher, subjects));

            }

            foreach (AuthorDTO dto in authorsearchresults)
            {
                authorresults.Add(new AuthorModel(dto.Name, dto.Id, dto.Birthdate, dto.Gender, dto.Biography));
            }

            return new SearchResult(bookresults, authorresults);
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

                List<SubjectModel> subjects = new List<SubjectModel>();
                if (dto.BookSubjects != null)
                {
                    foreach (SubjectDTO subject in dto.BookSubjects)
                    {
                        subjects.Add(SubjectMapper.MapToBusiness(subject));
                    }
                }

                AuthorModel Author = AuthorMapper.MapToBusiness(dto.Author);

                bookresults.Add(new BookModel(dto.Id, dto.Title, Author, genres, dto.Description, dto.ReleaseDate, dto.Publisher, subjects));
            }
            return bookresults;
        }
    }
}
