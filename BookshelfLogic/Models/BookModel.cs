using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using static BookshelfBL.Models.BookModel;


namespace BookshelfBL.Models
{
    public class BookModel
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public AuthorModel Author { get; private set; }
        public List<Genre> BookGenre { get; private set; }
        public string? Description { get; private set; }
        public DateOnly? ReleaseDate { get; private set; }
        public string Publisher { get; private set; }
        public decimal Rating { get; private set; }
        public List<SubjectModel> BookSubjects { get; private set; }
        public int ? SeriesId { get; private set; }
        public int? SeriesNumber { get; private set; }


        //TODO image

        public BookModel(int id, string title, AuthorModel author, List<Genre> bookgenre,
                           string? description, DateOnly? releasedate, string publisher, List<SubjectModel> booksubjects, int? seriesId, int? seriesNumber)
        {
            Id = id;
            Title = title;
            Author = author;
            BookGenre = bookgenre;
            Description = description;
            Publisher = publisher;
            Rating = 0;
            BookSubjects = booksubjects;
            SeriesId = seriesId;
            SeriesNumber = seriesNumber;

            if (string.IsNullOrWhiteSpace(Title))
            {
                throw new InvalidOperationException("Please fill in book title");
            }

            if (Title.Length > 100)
            {
                throw new InvalidOperationException("Book title is too long");
            }

            if (Title.Length < 2)
            {
                throw new InvalidOperationException("Book title is too short");
            }

            if (Author == null)
            {
                throw new InvalidOperationException("Please select an author");
            }


        }
    }
}
