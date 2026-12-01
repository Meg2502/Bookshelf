using BookshelfDAL.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfDAL.Interfaces
{
    public interface IReviewRepo
    {
        void AddReview(ReviewDTO dto);
    }
}
