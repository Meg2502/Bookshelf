
using BookshelfDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using BookshelfDAL.DTO;

namespace TestProject.FakeRepos
{
    public class FakeAuthorRepository : IAuthorRepo
    {
        public List<AuthorDTO> Authors { get; } = new List<AuthorDTO>();

        public void Add(AuthorDTO dto)
        {
            throw new NotImplementedException();
        }

        public List<AuthorDTO> GetAllAuthors()
        {
            throw new NotImplementedException();
        }

        public List<AuthorDTO> GetAuthorsDD()
        {
            throw new NotImplementedException();
        }

        public AuthorDTO? GetOneAuthorFromDB(int authorId)
        {
            throw new NotImplementedException();
        }
    }
}