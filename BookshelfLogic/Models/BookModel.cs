using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net;
using static BookshelfBL.Models.BookModel;


namespace BookshelfBL.Models
{
    public class BookModel
    {
        public int Id { get; private set; }

        [Required (ErrorMessage = "Please fill in book title")]
        [MinLength (1)]
        [MaxLength (100)]
        public string Title { get; private set; }

        [Required (ErrorMessage = "Book needs an author to exist.")]
        public AuthorModel Author { get; private set; }
        public List<Genre> BookGenre { get; private set; }
        public string? Description { get; private set; }
        public DateOnly? ReleaseDate { get; private set; }
        public string Publisher { get; private set; }
        public decimal Rating { get; private set; }


        //TODO image

        public BookModel(int id, string title, AuthorModel author, List<Genre> bookgenre,
                           string? description, DateOnly? releasedate, string publisher)
        {
            Id = id;
            Title = title;
            Author = author;
            BookGenre = bookgenre;
            Description = description;
            Publisher = publisher;
            Rating = 0;
        }
    }
}
