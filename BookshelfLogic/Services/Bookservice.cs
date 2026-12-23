using BookshelfBL.Helpers.Mappers;
using BookshelfBL.Models;
using BookshelfDAL;
using BookshelfDAL.Repos;
using BookshelfDAL.DTO;
using BookshelfDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;


namespace BookshelfBL.Services
{
    public class BookService
    {
        private readonly IBookRepo _bookRepository;
        private readonly ISubjectRepo _subjectRepository;
      
        public BookService(IBookRepo bookRepository, ISubjectRepo subjectRepository)
        {
            _bookRepository = bookRepository;
            _subjectRepository = subjectRepository;
        }

        public BookDTO CreateBook(CreateBookModel book)
        {
            if (book.BookGenre.Count == 0)
            {
                book.BookGenre.Add(Genre.Unknown);
            }

            if (_bookRepository.BookExists(book.Title.Trim(), book.AuthorId))
            {
                throw new InvalidOperationException("This book already exists"); 
                
            }

            BookDTO dto = new BookDTO()
            {
                Title = book.Title,
                AuthorId = book.AuthorId,
                Description = book.Description,
                ReleaseDate = book.ReleaseDate,
                Publisher = book.Publisher,
                Rating = 0
            };

            foreach (Genre genre in book.BookGenre)
            {
                dto.BookGenre.Add((int)genre);
            }

            _bookRepository.Add(dto);

                return dto;
            }

        public BookModel GetBookById (int id)
        {
            BookDTO dto = _bookRepository.GetOneBook(id);
            if (dto == null)
            {
                return null;
            }
            return BookMapper.MapToBusiness(dto);
        }

        public void UpdateBook(BookModel book)
        {
            //todo not this iteration
        }

        public void GetBookReviews(BookModel book)
        {

        }

        public List<SubjectModel> GetAllSubjects()
        {
            List<SubjectDTO> dtos = _subjectRepository.GetAllSubjects();
            return SubjectMapper.MapToBusinessList(dtos);
        }


        //public List<BookModel> GetAllBooksForSearch()
        //{
        //    List<BookDTO> dtos = new BookRepo().GetBooksForList();
        //    return BookMapper.MapToBusinessList(dtos);
        //}
    }
}
