using BookshelfDAL.Book;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BookshelfBL.Models
{
    public class AuthorModel
    {  
        public int Id { get;  private set; }
        public string Name { get;  private set; }
        public DateOnly Birthdate { get; private set; }
        public string Gender { get; private set; }
        public string Biography { get; private set; }

        //TODO image

        
        public AuthorModel(string name, int id, DateOnly birthdate) 
        {
            Id = id;
            Name = name;
            Birthdate = birthdate;
        }


        public AuthorModel(string name, int id, DateOnly birthdate, string gender, string biography) : this(name, id, birthdate)
        {
            Gender = gender;
            Biography = biography;
        }

    }
}
