using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BookshelfDAL.DTO
{
    public class BookDTO
    {
        public int Id { get; set; }
        public string Title { get;  set; }
        public AuthorDTO Author { get; set; }   //bookmodel
        public int AuthorId { get; set; }       //createbookmodel
        public List<int> BookGenre { get; set; } = new List<int>();
        public List<SubjectDTO> BookSubjects { get; set; } = new List<SubjectDTO>();

        public string? Description { get; set; }
        public DateOnly? ReleaseDate { get; set; }
        public string? Publisher { get; set; }
        public int Rating { get; set; }
        public int? SeriesId { get;  set; }
        public int? SeriesNumber { get;  set; }



    }
}
