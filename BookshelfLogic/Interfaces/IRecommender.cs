using BookshelfBL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Interfaces
{
    public interface IRecommender
    {
        List<BookModel> GetRecommendations(UserModel user);
    }
}
