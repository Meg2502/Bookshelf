
using BookshelfDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using BookshelfDAL.Author;

namespace TestProject.FakeRepos
{
    public class FakeAuthorRepository : IAuthorRepo
    {
        public List<AuthorDTO> Authors { get; } = new List<AuthorDTO>();
    }
}
