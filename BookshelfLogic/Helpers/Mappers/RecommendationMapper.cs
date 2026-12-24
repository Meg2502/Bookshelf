using BookshelfBL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using BookshelfDAL.DTO;

namespace BookshelfBL.Helpers.Mappers
{
    internal static class RecommendationMapper
    {
        internal static UserBookModel ReviewToUserBook (ReviewDTO review)
        {
            UserBookModel UserBook = new UserBookModel(
                userId: review.UserId,
                book: BookMapper.MapToBusiness(review.Book),
                reviewed: true,
                userRating: review.OverallRating
            );

            return UserBook;
        }

        internal static List<UserBookModel> ReviewToUserBookList(List<ReviewDTO> reviews)
        {
            List<UserBookModel> userBooks = new List<UserBookModel>();

            foreach (ReviewDTO review in reviews)
            {
                userBooks.Add(ReviewToUserBook(review));
            }

            return userBooks;
        }
    }
}
