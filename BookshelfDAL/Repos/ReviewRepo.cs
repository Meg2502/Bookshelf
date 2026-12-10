using BookshelfDAL.DTO;
using BookshelfDAL.Interfaces;
using Microsoft.Data.SqlClient;
using Mysqlx.Crud;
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
                int UserId = dto.User.Id;
                int BookId = dto.Book.Id;
                connection.Open();
                SqlCommand command = new SqlCommand(
                    "INSERT INTO review(userid, bookid, storyrating, characterrating, writingrating, originalityrating," +
                    "overallrating, writtenreview, spoiler, visibility, date)" +
                    "VALUES (@userid, @bookid, @storyrating, @characterrating, @writingrating, @originalityrating," +
                    "@overallrating, @writtenreview, @spoiler, @visibility, @date)", connection);

                command.Parameters.AddWithValue("@userid", UserId);
                command.Parameters.AddWithValue("@bookid", BookId);
                command.Parameters.AddWithValue("@storyrating", dto.StoryRating);
                command.Parameters.AddWithValue("@characterrating", dto.CharacterRating);
                command.Parameters.AddWithValue("@writingrating", dto.WritingRating);
                command.Parameters.AddWithValue("@originalityrating", dto.OriginalityRating);
                command.Parameters.AddWithValue("@overallrating", dto.OverallRating);
                command.Parameters.AddWithValue("@writtenreview", (object?)dto.WrittenReview ?? DBNull.Value);
                command.Parameters.AddWithValue("@spoiler", dto.Spoiler);
                command.Parameters.AddWithValue("@visibility", dto.Visibility);
                command.Parameters.AddWithValue("@date", dto.Date);
                command.ExecuteNonQuery();

            }
        }

        public bool ReviewExists(int bookid, int userid)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                SqlCommand command = new SqlCommand(@"SELECT COUNT(1)
                FROM review
                WHERE userid = @UserId AND bookid = @BookId", connection);

                command.Parameters.Add("@BookId", System.Data.SqlDbType.Int).Value = bookid;
                command.Parameters.Add("@UserId", System.Data.SqlDbType.Int).Value = userid;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        //public List<ReviewDTO> GetAllUserReviews(int userid)
        //{
        //    using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
        //    {
        //        List<ReviewDTO> userreviews = new List<ReviewDTO>();

        //        connection.Open();
        //        SqlCommand command = new SqlCommand("SELECT review.userid, bookid, storyrating, characterrating, writingrating, originalityrating, " +
        //            "overallrating, writtenreview, spoiler, visibility, date) FROM review  WHERE review.userid LIKE @userid", connection);


        //        using (SqlDataReader reader = command.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                ReviewDTO review = new ReviewDTO
        //                {
        //                    User = reader.GetInt32(0), //todo
        //                    Book = reader.GetInt32(1), //todo
        //                    StoryRating = reader.GetInt32(2),
        //                    CharacterRating = reader.GetInt32(3),
        //                    WritingRating = reader.GetInt32(4),
        //                    OriginalityRating = reader.GetInt32(5),
        //                    OverallRating = reader.GetDecimal(6),
        //                    WrittenReview = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
        //                    Spoiler = reader.GetBoolean(8),
        //                    Visibility = reader.GetInt32(9),
        //                    Date = reader.GetDateTime(10)
        //                };
        //                userreviews.Add(review);
        //            }
        //        }
        //        return userreviews;
        //    }
        //}
    }
    
}

