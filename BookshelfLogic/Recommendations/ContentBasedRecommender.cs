using BookshelfBL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using BookshelfBL.Models;
using BookshelfDAL.Interfaces;
using BookshelfDAL.DTO;
using BookshelfBL.Helpers.Mappers;
using Org.BouncyCastle.Security;

namespace BookshelfBL.Recommendations
{
    public class ContentBasedRecommender : IRecommender
    {
        private readonly IReviewRepo _reviewRepo;

        public ContentBasedRecommender (IReviewRepo reviewRepo)
        {
            _reviewRepo = reviewRepo;
        }

        public List<UserBookModel> GetRecommendationsCandidates(List<ReviewDTO> reviews)
        {
            List<UserBookModel> userBooks = new List<UserBookModel>();

            foreach (ReviewDTO review in reviews)
            {
                if (review.OverallRating >= 3.5)
                {
                    userBooks.Add(RecommendationMapper.ReviewToUserBook(review));
                }
            }

            //call upon factory

            return userBooks;
        }

        public List<BookModel> GetRecommendations(UserModel user)
        {
            List<ReviewDTO> reviews = _reviewRepo.GetAllUserReviews(user.Id);

           List<UserBookModel> userBooks = GetRecommendationsCandidates(reviews);

 
            throw new NotImplementedException();
        }
    }
}
