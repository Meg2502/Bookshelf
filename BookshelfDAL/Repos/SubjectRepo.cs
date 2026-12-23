using BookshelfDAL.DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using BookshelfDAL.Interfaces;

namespace BookshelfDAL.Repos
{
    public class SubjectRepo : ISubjectRepo
    {
        public List<SubjectDTO> GetAllSubjects()
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                List<SubjectDTO> subjects = new List<SubjectDTO>();

                connection.Open();

                using SqlCommand command = new SqlCommand(@"
                SELECT subjectid, name
                FROM subject
                ORDER BY name", connection);

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    SubjectDTO subject = new SubjectDTO
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    };

                    subjects.Add(subject);
                }

                return subjects;
            }
        }
    }
}
