using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using BookshelfBL.Models;
using Google.Protobuf.WellKnownTypes;

namespace BookshelfBL.Services
{
    public class ReviewService
    {
        public void RatingCheck (int rating)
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
        public void CreateReview(ReviewModel review)
        {
            if (review.UserId < 0)
            {
                throw new InvalidOperationException("Review needs to be coupled to a user");
            }

            if (review.BookId > 0)
            {
                throw new InvalidOperationException("Review needs to be coupled to a book");
            }

            RatingCheck(review.StoryRating);
            RatingCheck(review.CharacterRating);
            RatingCheck(review.WritingRating);
            RatingCheck(review.OriginalityRating);

            //int overallrating = review.GetOverallRating(review.StoryRating, review.CharacterRating, review.WritingRating, review.OriginalityRating);
            //ToDo create DTO?
        }
    }
}
