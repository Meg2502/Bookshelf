using BookshelfDAL.DTO;
using BookshelfDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestProject.FakeRepos
{
    public class FakeReviewRepository : IReviewRepo
    {
        

        public List<ReviewDTO> Reviews { get; } = new();
        public bool AddWasCalled { get; private set; }
        public void AddReview(ReviewDTO dto)
        {
            AddWasCalled = true;
            Reviews.Add(dto);
        }

        public bool ReviewExists(int bookid, int userid)
        {
            return Reviews.Any(review => review.Book.Id == bookid && review.User.Id == userid);
        }
    }
}
