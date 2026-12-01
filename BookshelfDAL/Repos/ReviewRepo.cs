using BookshelfDAL.DTO;
using BookshelfDAL.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfDAL.Repos
{
    public class ReviewRepo : IReviewRepo
    {
       
        public void AddReview(ReviewDTO dto)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(
                    "INSERT INTO review(userid, bookid, storyrating, characterrating, writingrating, originalityrating" +
                    "overallrating, writtenreview, spoiler, visibility, date" +
                    "VALUES (@userid, @bookid, @storyrating, @characterrating, @writingrating, @originalityrating)" +
                    "@overallrating, @writtenreview, @spoiler, @visibility, @date", connection);

                command.Parameters.AddWithValue("@userid", dto.UserId);
                command.Parameters.AddWithValue("@bookid", dto.BookId);
                command.Parameters.AddWithValue("@storyrating", dto.StoryRating);
                command.Parameters.AddWithValue("@characterrating", dto.CharacterRating);
                command.Parameters.AddWithValue("writingrating", dto.WritingRating);
                command.Parameters.AddWithValue("originalityrating", dto.OriginalityRating);
                command.Parameters.AddWithValue("@overallrating", dto.OverallRating);
                command.Parameters.AddWithValue("@writtenreview", (object?)dto.WrittenReview ?? DBNull.Value);
                command.Parameters.AddWithValue("@spoiler", dto.Spoiler);
                command.Parameters.AddWithValue("@visibility", dto.Visibility);
                command.Parameters.AddWithValue("@date", dto.Date);
                command.ExecuteNonQuery();

            }
        }
    }
}
