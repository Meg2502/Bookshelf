using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Models
{
    public class CandidateSelectionModel
    {
        public HashSet<Genre> Genres { get; set; } = new();
        public HashSet<SubjectModel> Subjects { get; set; } = new();
        public HashSet<AuthorModel> Authors { get; set; } = new();
    }
}
