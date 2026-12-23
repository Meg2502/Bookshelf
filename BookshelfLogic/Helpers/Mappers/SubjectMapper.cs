using System;
using System.Collections.Generic;
using System.Text;
using BookshelfDAL.DTO;
using BookshelfBL.Models;

namespace BookshelfBL.Helpers.Mappers
{
    internal static class SubjectMapper
    {
        internal static List<SubjectModel> MapToBusinessList(List<SubjectDTO> dtos)
        {
            List<SubjectModel> models = new();

            foreach (SubjectDTO dto in dtos)
            {
                models.Add(MapToBusiness(dto));
            }
            return models;
        }

        internal static SubjectModel MapToBusiness(SubjectDTO dto)
        {
            return new SubjectModel(dto.Id, dto.Name);
        }

        internal static SubjectDTO MapToDTO(SubjectModel model)
        {
            SubjectDTO dto = new SubjectDTO
            {
                Id = model.Id,
                Name = model.Name
            };

            return dto;
        }
    }
}
