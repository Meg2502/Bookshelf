using BookshelfBL.Models;
using BookshelfDAL.DTO;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace BookshelfBL.Helpers.Mappers
{
    internal static class BookMapper
    {
        //Hier doe je de data van je DTO overzetten naar je business laag dus bookmodel
        internal static BookModel MapToBusiness(BookDTO dto)
        {
            //Eerst checken bestaat ie al
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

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

            //dan hier maak je een nieuw object ervan aan met de data uit de dto (dto.data)
            BookModel book = new BookModel(dto.Id, dto.Title, Author, genres, dto.Description, dto.ReleaseDate, dto.Publisher, subjects, dto.SeriesId, dto.SeriesNumber);

            return book;
        }

        //hier maak je een lijst van je dtos die je hebt omgezet
        internal static List<BookModel> MapToBusinessList(List<BookDTO> dtos)
        {
            if (dtos == null)
            {
                return new List<BookModel>();
            }

            return dtos.Select(dto => MapToBusiness(dto)).ToList();
        }

        internal static BookDTO MapToDTO (BookModel book)
        {
            BookDTO dto = new BookDTO()
            {
                Id = book.Id,
                Title = book.Title,
                Author = AuthorMapper.MapToDTO(book.Author),
                Description = book.Description,
                ReleaseDate = book.ReleaseDate,
                Publisher = book.Publisher,
                SeriesId = book.SeriesId,
                SeriesNumber = book.SeriesNumber,
                Rating = 0
            };

            foreach (Genre genre in book.BookGenre)
            {
                dto.BookGenre.Add((int)genre);
            }

            foreach (SubjectModel subject in book.BookSubjects)
            {
                dto.BookSubjects.Add(SubjectMapper.MapToDTO(subject));
            }

            return dto;
        }
    }
}
