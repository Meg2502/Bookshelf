using BookshelfBL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using BookshelfBL.Models;

namespace BookshelfBL.Recommendations
{
    public class ContentBasedRecommender : IRecommender
    {
        public List<BookModel> GetRecommendations(UserModel user)
        {
            throw new NotImplementedException();
        }
    }
}
