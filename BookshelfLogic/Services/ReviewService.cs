using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using BookshelfBL.Models;
using BookshelfBL.Helpers.Mappers;
using BookshelfDAL.DTO;
using BookshelfDAL.Interfaces;
using Google.Protobuf.WellKnownTypes;

namespace BookshelfBL.Services
{
    public class ReviewService
    {
        private readonly IReviewRepo _reviewRepository;

        public ReviewService(IReviewRepo reviewrepo)
        {
            _reviewRepository = reviewrepo;
        }

        private void RatingCheck (int rating)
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
            if (_reviewRepository.ReviewExists(review.Book.Id, review.User.Id))
            {
                throw new InvalidOperationException("You can only write one review per book");
            }

            if (review.User.Id < 0)
            {
                throw new InvalidOperationException("Review needs to be coupled to a user");
            }

            if (review.Book.Id < 0)
            {
                throw new InvalidOperationException("Review needs to be coupled to a book");
            }

            RatingCheck(review.StoryRating);
            RatingCheck(review.CharacterRating);
            RatingCheck(review.WritingRating);
            RatingCheck(review.OriginalityRating);

            ReviewDTO dto = new ReviewDTO()
            {
                User = UserMapper.MapToDTO(review.User),
                Book = BookMapper.MapToDTO(review.Book),
                StoryRating = review.StoryRating,
                CharacterRating = review.CharacterRating,
                WritingRating = review.WritingRating,
                OriginalityRating = review.OriginalityRating,
                Spoiler = review.Spoiler,
                Visibility = review.Visibility,
                WrittenReview = review.WrittenReview,
                OverallRating = review.OverallRating,
                Date = review.Date
            };

            _reviewRepository.AddReview(dto);

        }

        //public List<ReviewModel> GetReviews(int id)
        //{

        //}

    }
}
