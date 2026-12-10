using BookshelfBL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using BookshelfDAL.DTO;

namespace BookshelfBL.Helpers.Mappers
{
    internal static class UserMapper
    {
        public static UserDTO MapToDTO(UserModel user)
        {
            UserDTO dto = new UserDTO()
            {
                Id = user.Id
            };
            return dto;
        }
    }
}
