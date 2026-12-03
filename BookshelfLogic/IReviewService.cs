using BookshelfBL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL
{
    public interface IReviewService
    {
        List<ReviewModel> GetReviews(int id);
    }
}
