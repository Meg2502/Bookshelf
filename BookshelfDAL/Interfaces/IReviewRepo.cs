using BookshelfDAL.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfDAL.Interfaces
{
    public interface IReviewRepo
    {
        void AddReview(ReviewDTO dto);
        bool ReviewExists(int bookid, int userid);
        //List<ReviewDTO> GetAllUserReviews(int userid);
        
    }
}
