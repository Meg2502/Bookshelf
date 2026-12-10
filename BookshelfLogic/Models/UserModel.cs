using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Models
{
    public class UserModel
    {
        public int Id { get; private set; }

        public UserModel (int id)
        {
            Id = id;
        }
    }
}
