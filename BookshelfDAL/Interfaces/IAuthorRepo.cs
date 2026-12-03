
using BookshelfDAL.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfDAL.Interfaces
{
    public interface IAuthorRepo
    {
        void Add(AuthorDTO dto);
        List<AuthorDTO> GetAuthorsDD();

        List<AuthorDTO> GetAllAuthors();
        AuthorDTO? GetOneAuthorFromDB(int authorId);
    }
}
