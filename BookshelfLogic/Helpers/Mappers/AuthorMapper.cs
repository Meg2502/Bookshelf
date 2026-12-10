using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BookshelfDAL.DTO;
using BookshelfBL.Models;


namespace BookshelfBL.Helpers.Mappers
{
    internal static class AuthorMapper
    {
        //Hier doe je de data van je DTO overzetten naar je business laag dus authormodel
        internal static AuthorModel MapToBusiness(AuthorDTO dto)
        {
            //Eerst checken bestaat ie al
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            //dan hier maak je een nieuw object ervan aan met de data uit de dto (dto.data)
            AuthorModel author = new AuthorModel(dto.Name, dto.Id, dto.Birthdate, dto.Gender, dto.Biography);
           
            return author;
        }

        //hier maak je een lijst van je dtos die je hebt omgezet
        internal static List<AuthorModel> MapToBusinessList(List<AuthorDTO> dtos)
        {
            if (dtos == null)
            {
                return new List<AuthorModel>();
            }

            return dtos.Select(dto => MapToBusiness(dto)).ToList();
        }

        internal static AuthorDTO MapToDTO(AuthorModel author)
        {
            if (author == null)
            {
                throw new ArgumentNullException(nameof(author));
            }

            AuthorDTO dto = new AuthorDTO
            { Name =author.Name,
                Id = author.Id,
                Birthdate = author.Birthdate,
                Gender = author.Gender,
                Biography = author.Biography
            };

            return dto;
        }

        
    }
}
