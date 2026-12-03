using BookshelfBL.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace Bookshelf.ViewModels
{
    public class CreateReviewViewModel
    {
        public int UserId { get; set; }
        public int BookId { get; set; }

        [Range(1, 5, ErrorMessage = "Please select a story rating.")]
        public int StoryRating { get; set; }

        [Range(1, 5, ErrorMessage = "Please select a character rating.")]
        public int CharacterRating { get; set; }

        [Range(1, 5, ErrorMessage = "Please select a writing style rating.")]
        public int WritingRating { get; set; }

        [Range(1, 5, ErrorMessage = "Please select an originality rating.")]
        public int OriginalityRating { get; set; }

        [Range(typeof(decimal), "1", "5",
            ErrorMessage = "Please complete all four aspect ratings.")]
        public decimal OverallRating { get; set; }

        public string? WrittenReview { get; set; }

        public bool Spoiler { get; set; }

        [Range(1, 3, ErrorMessage = "Who is allowed to see your review?")]
        public int Visibility { get; set; } = 1;

        public DateTime Date { get; set; }

    }
}