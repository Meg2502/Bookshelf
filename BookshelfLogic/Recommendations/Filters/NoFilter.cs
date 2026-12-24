using System;
using System.Collections.Generic;
using System.Text;
using BookshelfBL.Interfaces;
using BookshelfBL.Models;
using BookshelfBL.Helpers.Enums;

namespace BookshelfBL.Recommendations.Filters
{
    internal class NoFilter : IBookFilter
    {

        public List<Recommendation> FindCandidates(List<UserBookModel> reviewedbooks)
        {
            //repo call 
            return new List<Recommendation>();
        }

        public CandidateSelectionModel FindSelected(List<UserBookModel> reviewedbooks)
        {
            CandidateSelectionModel selection = new();

            foreach (UserBookModel book in reviewedbooks) 
            {
                foreach(Genre genre in book.Book.BookGenre)
                {
                    selection.Genres.Add(genre);
                }
                
                foreach (SubjectModel subject in book.Book.BookSubjects)
                {
                    selection.Subjects.Add(subject);
                }

                selection.Authors.Add(book.Book.Author);
                
            }

            return selection;
        }
    }
}
