using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BookshelfBL.Models
{
    public class ReviewModel
    {
        
        public UserModel User { get; private set; }
        public BookModel Book { get; private set; }
        public int StoryRating { get; private set; }
        public int CharacterRating { get; private set; }
        public int WritingRating { get; private set; }
        public int OriginalityRating { get; private set; }
        public decimal OverallRating { get; private set; }
        public string WrittenReview { get; private set; } = string.Empty;
        public bool Spoiler { get; private set; }
        public int Visibility { get; private set; }
        public DateTime Date { get; private set; }

        private decimal GetOverallRating(int storyrating, int characterrating, int writingrating, int originalityrating)
        {
            decimal OverallRating = (storyrating + characterrating + writingrating + originalityrating) / 4;
            return OverallRating;
        }

        public ReviewModel(UserModel user, BookModel book, int storyR, int characterR, int writingR,
                            int originalityR,  bool spoiler, int visibility, string writtenreview = "")
        {
            RatingCheck(storyR);
            RatingCheck(characterR);
            RatingCheck(writingR);
            RatingCheck(originalityR);

            User = user;
            Book = book;
            StoryRating = storyR;
            CharacterRating = characterR;
            WritingRating = writingR;
            OriginalityRating = originalityR;
            Spoiler = spoiler;
            Visibility = visibility;
            Date = DateTime.UtcNow;
            WrittenReview = writtenreview;
            OverallRating = GetOverallRating(storyR, characterR, writingR, originalityR);
        }

        private void RatingCheck(int rating)
        {
            if (rating < 0 || rating > 5)
            {
                throw new InvalidOperationException("Rating must be between 1 and 5");
            }

            if (rating == 0)
            {
                throw new InvalidOperationException("Rating cannot be empty");
            }
        }

    }
}
