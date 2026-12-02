using BookshelfBL.Helpers.Mappers;
using BookshelfBL.Models;
using BookshelfDAL.DTO;
using BookshelfDAL.Repos;
using BookshelfDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using BookshelfDAL.Author;

namespace BookshelfBL.Services
{
    public class AuthorService
    {
        //readonly = repository word 1x ingesteld, zo gaat de service geen andere gebruiken
        private readonly IAuthorRepo _authorRepository;
        public AuthorService(IAuthorRepo authorrepo)
        {
            _authorRepository = authorrepo;
        }

        public AuthorService() { }

       

        //Hier maak je een lijst van al je bestaande auteurs, via je mapper die alles van dtos heeft omgezet naar authormodels
        public List<AuthorModel> GetAllAuthors()
        {
            List<AuthorDTO> dtos = new AuthorRepo().GetAllAuthors();
            return AuthorMapper.MapToBusinessList(dtos);
        }

        public List<AuthorModel> GetAuthorsDD()
        {
            List<AuthorDTO> authorsdd = new AuthorRepo().GetAuthorsDD();
            return AuthorMapper.MapToBusinessList(authorsdd);
        }
    }
}
