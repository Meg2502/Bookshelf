using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Models
{
    public class ReviewModel
    {
        public int UserId { get; private set; }
        public int BookId { get; private set; }
        public int StoryRating { get; private set; }
        public int CharacterRating { get; private set; }
        public int WritingRating { get; private set; }
        public int OriginalityRating { get; private set; }
        public decimal OverallRating { get; private set; }
        public string WrittenReview { get; private set; } = string.Empty;
        public bool Spoiler { get; private set; }
        public int Visibility { get; private set; }
        public DateTime Date { get; set; }

        private decimal GetOverallRating(int storyrating, int characterrating, int writingrating, int originalityrating)
        {
            decimal OverallRating = (storyrating + characterrating + writingrating + originalityrating) / 4;
            return OverallRating;
        }

        public ReviewModel(int userId, int bookId, int storyR, int characterR, int writingR,
                            int originalityR,  bool spoiler, int visibility, string writtenreview = "")
        {
            UserId = userId;
            BookId = bookId;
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

    }
}
