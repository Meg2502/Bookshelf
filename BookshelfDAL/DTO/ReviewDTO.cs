using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfDAL.DTO
{
    public class ReviewDTO
    {
        public UserDTO User { get;  set; }
        public BookDTO Book { get;  set; }
        public int StoryRating { get;  set; }
        public int CharacterRating { get; set; }
        public int WritingRating { get;  set; }
        public int OriginalityRating { get;  set; }
        public decimal OverallRating { get;  set; }
        public string WrittenReview { get;  set; } = string.Empty;
        public bool Spoiler { get;  set; }
        public int Visibility { get;  set; }
        public DateTime Date {  get; set; }
    }
}
