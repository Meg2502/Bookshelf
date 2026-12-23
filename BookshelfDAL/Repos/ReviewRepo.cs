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
                int UserId = dto.UserId;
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

        public List<ReviewDTO> GetAllUserReviews(int userid)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                List<ReviewDTO> userreviews = new List<ReviewDTO>();

                connection.Open();
                SqlCommand command = new SqlCommand("SELECT r.userid, r.bookid, r.storyrating, r.characterrating," +
                   " r.writingrating, r.originalityrating, r.overallrating," +
                   " r.writtenreview, r.spoiler, r.visibility, r.date," +
                   " b.title, b.authorid, b.releasedate, b.description," +
                   " b.publisher, b.rating, b.seriesid, b.seriesnumber" +
                   " a.name, a.birthdate, a.gender, a.biography," +
                   " g.genreid" +
                   " FROM review AS r" +
                   " INNER JOIN book AS b ON r.bookid = b.bookid" +
                   " INNER JOIN author AS a ON b.authorid = a.authorid" +
                   " LEFT JOIN book_genre AS g ON b.bookid = g.bookid" +
                   " LEFT JOIN book_subject AS s ON b.bookid = s.bookid" +
                   " LEFT JOIN subject AS s ON bs.subjectid = s.subjectid" +
                   " WHERE r.userid = @userid" +
                   " ORDER BY r.bookid", connection);

                command.Parameters.Add("@userid", System.Data.SqlDbType.Int).Value = userid;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    ReviewDTO? currentReview = null;        //nodig want anders voor elke genre haalt ie een op

                    while (reader.Read())
                    {
                        int bookId = reader.GetInt32(1);

                        if (currentReview == null || currentReview.Book.Id != bookId)   //hier check ie zodat er maar 1 review voor elke word aangemaakt
                        {
                            AuthorDTO bookauthor = new AuthorDTO
                            {
                                Id = reader.GetInt32(12),
                                Name = reader.GetString(19),
                                Birthdate = DateOnly.FromDateTime(reader.GetDateTime(20)),
                                Gender = reader.IsDBNull(19) ? null : reader.GetInt32(21),
                                Biography = reader.IsDBNull(20) ? null : reader.GetString(22)
                            };

                            BookDTO book = new BookDTO
                            {
                                Id = bookId,
                                Title = reader.GetString(11),
                                Author = bookauthor,
                                BookGenre = new List<int>(),
                                ReleaseDate = DateOnly.FromDateTime(reader.GetDateTime(13)),
                                Description = reader.GetString(14),
                                Publisher = reader.GetString(15),
                                Rating = reader.GetInt32(16),
                                SeriesId = reader.IsDBNull(17) ? null : reader.GetInt32(17),
                                SeriesNumber = reader.IsDBNull(18) ? null : reader.GetInt32(18)
                            };

                            currentReview = new ReviewDTO
                            {
                                UserId = reader.GetInt32(0),
                                Book = book,
                                StoryRating = reader.GetInt32(2),
                                CharacterRating = reader.GetInt32(3),
                                WritingRating = reader.GetInt32(4),
                                OriginalityRating = reader.GetInt32(5),
                                OverallRating = reader.GetDecimal(6),
                                WrittenReview = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                                Spoiler = reader.GetBoolean(8),
                                Visibility = reader.GetInt32(9),
                                Date = reader.GetDateTime(10)
                            };

                            userreviews.Add(currentReview);
                        }

                        if (!reader.IsDBNull(23))
                        {
                            currentReview.Book.BookGenre.Add(reader.GetInt32(23));
                        }

                        if (!reader.IsDBNull(24))
                        {
                            int subjectId = reader.GetInt32(24);

                            if (!currentReview.Book.BookSubjects.Any(s => s.Id == subjectId))
                            {
                                SubjectDTO subject = new SubjectDTO
                                {
                                    Id = subjectId,
                                    Name = reader.GetString(24)
                                };

                                currentReview.Book.BookSubjects.Add(subject);
                            }
                        }
                    }
                }
                return userreviews;
            }
        }
    }
    
}

