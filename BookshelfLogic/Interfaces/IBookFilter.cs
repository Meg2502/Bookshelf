using System;
using System.Collections.Generic;
using System.Text;
using BookshelfBL.Models;
using BookshelfBL.Recommendations;

namespace BookshelfBL.Interfaces
{
    internal interface IBookFilter
    {
        CandidateSelectionModel FindSelected(List<UserBookModel> reviewedbooks);  //First retrieve genres,subjects, authors
        List<Recommendation> FindCandidates(List<UserBookModel> reviewedbooks); //retrieve books from database with matching criteria
    }
}
