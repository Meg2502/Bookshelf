using BookshelfBL.Helpers.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Models
{
    public class UserBookModel
    {
        public int UserId { get; set; }
        public BookModel Book { get; private set; }
        public bool Reviewed { get; private set; }
        public double UserRating { get; private set; }
        public ReadingStatus Status { get; private set; }
        public bool? Owned { get; private set; }
        public int? ISBN { get; private set; } = null;
        public DateOnly? StartDate { get; private set; }
        public DateOnly? EndDate { get; private set; }
        
        public UserBookModel(int userId, BookModel book, bool reviewed, double userRating)
        {
            UserId = userId;
            Book = book;
            Reviewed = reviewed;
            UserRating = userRating;
        }

        public UserBookModel(int userId, BookModel book, bool reviewed, double userRating, ReadingStatus status, bool owned, int? isbn, DateOnly? startDate, DateOnly? endDate) : this(userId, book, reviewed, userRating)
        {
            Status = status;
            Owned = owned;
            ISBN = isbn;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}