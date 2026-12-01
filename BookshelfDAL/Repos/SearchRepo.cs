using BookshelfDAL.Author;
using BookshelfDAL.DTO;
using BookshelfDAL.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace BookshelfDAL.Repos
{
    public class SearchRepo : ISearchRepo
    {
        public List<BookDTO> GetBookSearchResults(string searchstring)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                List<BookDTO> bookresults = new List<BookDTO>();

                connection.Open();
                SqlCommand command = new SqlCommand("SELECT book.bookid, book.title, author.name FROM book INNER JOIN author ON book.authorid = author.authorid WHERE book.title LIKE @searchstring", connection);

                command.Parameters.AddWithValue("@searchstring", "%" + searchstring + "%");

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BookDTO book = new BookDTO
                        {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                AuthorName = reader.GetString(2),
                        };
                        bookresults.Add(book);
                    }
                }
                return bookresults;
            }
        }

        public List<AuthorDTO> GetAuthorSearchResults(string searchstring)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                List<AuthorDTO> authorresults = new List<AuthorDTO>();

                connection.Open();

                SqlCommand command = new SqlCommand("SELECT author.authorid, name, birthdate FROM author WHERE author.name LIKE @searchstring", connection);
                
                command.Parameters.AddWithValue("@searchstring", "%" + searchstring + "%");
                
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                            AuthorDTO author = new AuthorDTO
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Birthdate = DateOnly.FromDateTime(reader.GetDateTime(2)),
                            };
                            authorresults.Add(author);
                    }
                }
                return authorresults;
            }
        }
    }
}
