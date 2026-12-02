using System.ComponentModel.DataAnnotations;

namespace Bookshelf.ViewModels
{
    public class CreateReviewViewModel
    {
        
        public int UserId { get; set; }
        public int BookId { get; set; }
        [Required (ErrorMessage ="Please select a rating.")]
        public int StoryRating { get; set; }
        [Required(ErrorMessage = "Please select a rating.")]
        public int CharacterRating { get; set; }
        [Required(ErrorMessage = "Please select a rating.")]
        public int WritingRating { get; set; }
        [Required(ErrorMessage = "Please select a rating.")]
        public int OriginalityRating { get; set; }
        public int OverallRating { get; set; }
        public string WrittenReview { get; set; } = string.Empty;
        public bool Spoiler { get; set; }
        public int Visibility { get; set; }
        public DateTime Date { get; set; }
    }
}
