
using BookshelfDAL.DTO;
using BookshelfDAL.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.PortableExecutable;
using System.Text;

namespace BookshelfDAL.Repos
{
    public class SearchRepo : ISearchRepo
    {
        

        public (List<BookDTO>, List<AuthorDTO>) GetSearchResults(string searchstring)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                List<BookDTO> bookresults = new List<BookDTO>();
                List<AuthorDTO> authorresults = new List<AuthorDTO>();

                connection.Open();
                SqlCommand command = new SqlCommand(
                    "SELECT b.bookid, b.title, b.authorid, b.releasedate, b.description, b.publisher, b.rating, b.seriesid, b.seriesnumber, " +
                    "a.authorid, a.name, a.birthdate, a.gender, a.biography," +
                    "g.genreid " +
                    "FROM book AS b " +
                    "INNER JOIN author AS a ON b.authorid = a.authorid " +      
                    "INNER JOIN book_genre AS g ON b.bookid = g.bookid " +      // op het moment dat je boeken zonder genre hebt gebruik je hier left join
                    "WHERE b.title LIKE @searchstring; " +

                    "SELECT a.authorid, a.name, a.birthdate, a.gender, a.biography " +
                    "FROM author AS a " +
                    "WHERE a.name LIKE @searchstring", connection);

                command.Parameters.AddWithValue("@searchstring", "%" + searchstring + "%");

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int currentid = reader.GetInt32(0);

                        BookDTO book = bookresults.FirstOrDefault(b => b.Id == currentid);

                        if (book == null)
                        {
                            AuthorDTO bookauthor = new AuthorDTO
                            {
                                Id = reader.GetInt32(9),
                                Name = reader.GetString(10),
                                Birthdate = DateOnly.FromDateTime(reader.GetDateTime(11)),
                                Gender = reader.IsDBNull(10) ? null : reader.GetInt32(12),
                                Biography = reader.IsDBNull(11) ? null :reader.GetString(13),
                            };

                            book = new BookDTO
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Author = bookauthor,
                                BookGenre = new List<int>(),
                                ReleaseDate = DateOnly.FromDateTime(reader.GetDateTime(3)),
                                Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                                Publisher = reader.GetString(5),
                                Rating = reader.GetInt32(6),
                                SeriesId = reader.IsDBNull(7) ? null : reader.GetInt32(7),
                                SeriesNumber = reader.IsDBNull(8) ? null : reader.GetInt32(8)
                            };

                            bookresults.Add(book);
                        }

                        if (!reader.IsDBNull(14))
                            {
                                book.BookGenre.Add(reader.GetInt32(14));
                            }
                    }

                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {

                           authorresults.Add(new AuthorDTO
                           {
                               Id = reader.GetInt32(0),
                               Name = reader.GetString(1),
                               Birthdate = DateOnly.FromDateTime(reader.GetDateTime(2)),
                               Gender = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                               Biography = reader.IsDBNull(4) ? null : reader.GetString(4)
                           });
                         
                        }
                    }
                }
                return (bookresults, authorresults);
            }
            
        }

        public List<BookDTO> GetBookSearchResults(string searchstring)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                List<BookDTO> bookresults = new List<BookDTO>();


                connection.Open();
                SqlCommand command = new SqlCommand(
                    "SELECT b.bookid, b.title, b.authorid, b.releasedate, b.description, b.publisher, b.rating, b.seriesid, b.seriesnumber, " +
                    "a.authorid, a.name, a.birthdate, a.gender, a.biography," +
                    "g.genreid " +
                    "FROM book AS b " +
                    "INNER JOIN author AS a ON b.authorid = a.authorid " +
                    "INNER JOIN book_genre AS g ON b.bookid = g.bookid " +      // op het moment dat je boeken zonder genre hebt gebruik je hier left join
                    "WHERE b.title LIKE @searchstring" 
                    , connection);

                command.Parameters.AddWithValue("@searchstring", "%" + searchstring + "%");

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int currentid = reader.GetInt32(0);

                        BookDTO book = bookresults.FirstOrDefault(b => b.Id == currentid);

                        if (book == null)
                        {
                            AuthorDTO bookauthor = new AuthorDTO
                            {
                                Id = reader.GetInt32(9),
                                Name = reader.GetString(10),
                                Birthdate = DateOnly.FromDateTime(reader.GetDateTime(11)),
                                Gender = reader.IsDBNull(12) ? null : reader.GetInt32(12),
                                Biography = reader.IsDBNull(13) ? null : reader.GetString(13),
                            };

                            book = new BookDTO
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Author = bookauthor,
                                BookGenre = new List<int>(),
                                ReleaseDate = DateOnly.FromDateTime(reader.GetDateTime(3)),
                                Description = reader.GetString(4),
                                Publisher = reader.GetString(5),
                                Rating = reader.GetInt32(6),
                                SeriesId = reader.IsDBNull(7) ? null : reader.GetInt32(7),
                                SeriesNumber = reader.IsDBNull(8) ? null : reader.GetInt32(8)
                            };

                            bookresults.Add(book);
                        }

                        if (!reader.IsDBNull(14))
                        {
                            book.BookGenre.Add(reader.GetInt32(14));
                        }

                    }
                }
                return bookresults;
            }
        }


        //public List<AuthorDTO> GetAuthorSearchResults(string searchstring)
        //{
        //    using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
        //    {
        //        List<AuthorDTO> authorresults = new List<AuthorDTO>();

        //        connection.Open();

        //        SqlCommand command = new SqlCommand("SELECT author.authorid, name, birthdate, gender, biography FROM author WHERE author.name LIKE @searchstring", connection);

        //        command.Parameters.AddWithValue("@searchstring", "%" + searchstring + "%");

        //        using (SqlDataReader reader = command.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                    AuthorDTO author = new AuthorDTO
        //                    {
        //                        Id = reader.GetInt32(0),
        //                        Name = reader.GetString(1),
        //                        Birthdate = DateOnly.FromDateTime(reader.GetDateTime(2)),
        //                        Gender = reader.GetInt32(3),
        //                        Biography = reader.GetString(4),
        //                    };
        //                    authorresults.Add(author);
        //            }
        //        }
        //        return authorresults;
        //    }
        //}
    }
}
