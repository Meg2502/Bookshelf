using System;
using System.Collections.Generic;
using System.Text;
using BookshelfDAL.DTO;

namespace BookshelfDAL.DTO;

public class AuthorDTO
{
    public string Name { get;  set; }
    public int Id { get;  set; }

    public DateOnly Birthdate { get;  set; }
    public int? Gender { get; set; }
    public string? Biography { get;  set; }
    

}
