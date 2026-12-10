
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
        private readonly IAuthorRepo _authorRepo;
        public SearchRepo(IAuthorRepo authorrepo)
        {
            _authorRepo = authorrepo;
        }

        public List<BookDTO> GetBookSearchResults(string searchstring)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                List<BookDTO> bookresults = new List<BookDTO>();

                connection.Open();
                SqlCommand command = new SqlCommand("SELECT book.book.title, authorid, releasedate, description, publisher, rating, FROM book  WHERE book.title LIKE @searchstring", connection);


                command.Parameters.AddWithValue("@searchstring", "%" + searchstring + "%");

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int authorid = reader.GetInt32(2);
                        AuthorDTO authorDTO = _authorRepo.GetOneAuthorFromDB(authorid);

                        BookDTO book = new BookDTO
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Author = authorDTO,
                            BookGenre = new List<int>(),
                            ReleaseDate = DateOnly.FromDateTime(reader.GetDateTime(3)),
                            Description = reader.GetString(4),
                            Publisher = reader.GetString(5),
                            Rating = reader.GetInt32(6),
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

                SqlCommand command = new SqlCommand("SELECT author.authorid, name, birthdate, gender, biography FROM author WHERE author.name LIKE @searchstring", connection);
                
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
                                Gender = reader.GetInt32(3),
                                Biography = reader.GetString(4),
                            };
                            authorresults.Add(author);
                    }
                }
                return authorresults;
            }
        }
    }
}
