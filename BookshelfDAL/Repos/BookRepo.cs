using BookshelfDAL;
using BookshelfDAL.DTO;
using BookshelfDAL.Interfaces;
using Microsoft.Data.SqlClient;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace BookshelfDAL.Repos
{
    public class BookRepo : IBookRepo
    {
        private readonly IAuthorRepo _authorRepo;
        public BookRepo(IAuthorRepo authorrepo)
        {
            _authorRepo = authorrepo;
        }

       
        public int Add(BookDTO dto)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                

                connection.Open();
                SqlCommand command = new SqlCommand(
                    "INSERT INTO book(title, authorid, releasedate, description, publisher, rating)" +
                    " OUTPUT INSERTED.bookid" +
                    " VALUES (@title, @authorid, @releasedate, @description, @publisher, @rating)", connection);

                command.Parameters.AddWithValue("@title", dto.Title);
                command.Parameters.AddWithValue("@authorid", dto.AuthorId);
                command.Parameters.AddWithValue("@releasedate", (object?)dto.ReleaseDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@description", (object?)dto.Description ?? DBNull.Value);
                command.Parameters.AddWithValue("@publisher", dto.Publisher);
                command.Parameters.AddWithValue("@rating", dto.Rating);
                int bookid = Convert.ToInt32(command.ExecuteScalar());

                foreach (int genreId in dto.BookGenre)
                {
                    SqlCommand genreCommand = new SqlCommand(
                        "INSERT INTO book_genre(bookid, genreid) VALUES (@bookid, @genreid)", connection);
                    genreCommand.Parameters.AddWithValue("@bookid", bookid);
                    genreCommand.Parameters.AddWithValue("@genreid", genreId);
                    genreCommand.ExecuteNonQuery();
                }

                foreach (SubjectDTO subject in dto.BookSubjects)
                {
                    SqlCommand subjectCommand = new SqlCommand(
                        "INSERT INTO book_subject(bookid, subjectid) VALUES (@bookid, @subjectid)", connection);
                    subjectCommand.Parameters.AddWithValue("@bookid", bookid);
                    subjectCommand.Parameters.AddWithValue("@subjectid", subject.Id);
                    subjectCommand.ExecuteNonQuery();
                }

                return bookid;
            }
        }

        public bool BookExists(string title, int authorId)
        {

            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                
                SqlCommand command = new SqlCommand(@"SELECT COUNT(1)
                FROM book
                WHERE title = @Title AND authorid = @AuthorId", connection);

                command.Parameters.Add("@Title", System.Data.SqlDbType.NVarChar).Value = title;
                command.Parameters.Add("@AuthorId", System.Data.SqlDbType.Int).Value = authorId;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        //public List<BookDTO> GetAllBooks()      //todo inner join, method not needed at the moment, look in searchrepo for improving
        //{
        //    using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
        //    {
        //        connection.Open();

        //        List<BookDTO> books = new List<BookDTO>();

        //        SqlCommand command = new SqlCommand(
        //            "SELECT title, authorid, releasedate, description, publisher, rating FROM book", connection);
        //        SqlDataReader reader = command.ExecuteReader();
        //        while (reader.Read())
        //        {
        //            int currentId = reader.GetInt32(0);

        //            // 1. Check if the book is already in our list
        //            BookDTO book = books.FirstOrDefault(a => a.Id == currentId);

        //            // 2. If it doesn't exist, create it and add it to the list
        //            if (book == null)
        //            {
        //                int authorid = reader.GetInt32(2);
        //                AuthorDTO authorDTO = _authorRepo.GetOneAuthorFromDB(authorid);

        //                book = new BookDTO
        //                {
        //                    Id = currentId,
        //                    Title = reader.GetString(1),
        //                    Author = authorDTO,
        //                    BookGenre = new List<int>(),
        //                    ReleaseDate = DateOnly.FromDateTime(reader.GetDateTime(3)),
        //                    Description = reader.GetString(4),
        //                    Publisher = reader.GetString(5),
        //                    Rating = reader.GetInt32(6),
        //                };
        //                books.Add(book);
        //            }

        //            using (SqlCommand genreCommand = new SqlCommand(
        //                @"SELECT genreid from book_genre 
        //                    WHERE bookid =@bookid", connection))
        //            {
        //                genreCommand.Parameters.Add("@bookid", System.Data.SqlDbType.Int).Value = book.Id;

        //                SqlDataReader genreReader = command.ExecuteReader();
        //                while (genreReader.Read())
        //                {
        //                    book.BookGenre.Add(genreReader.GetInt32(0));
        //                }
        //            }
        //        }
        //        reader.Close();
        //        connection.Close();

        //        return books;
        //    }
        //}

        public BookDTO GetOneBook(int bookId)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
            {
                connection.Open();

                using SqlCommand command = new SqlCommand(@"
            SELECT b.bookid, b.title, b.authorid, b.releasedate,
                   b.description, b.publisher, b.rating, b.seriesid, b.seriesnumber
                   a.authorid, a.name, a.birthdate, a.gender, a.biography,
                   g.genreid, s.subjectid, s.name
            FROM book AS b
            INNER JOIN author AS a ON b.authorid = a.authorid
            LEFT JOIN book_genre AS g ON b.bookid = g.bookid
            LEFT JOIN book_subject AS bs ON b.bookid = bs.bookid
            LEFT JOIN subject AS s ON bs.subjectid = s.subjectid
            WHERE b.bookid = @bookid", connection);

                command.Parameters.Add("@bookid", System.Data.SqlDbType.Int).Value = bookId;

                using SqlDataReader reader = command.ExecuteReader();

                if (!reader.Read())
                {
                    return null;
                }

                AuthorDTO bookauthor = new AuthorDTO
                {
                    Id = reader.GetInt32(9),
                    Name = reader.GetString(10),
                    Birthdate = DateOnly.FromDateTime(reader.GetDateTime(11)),
                    Gender = reader.IsDBNull(12) ? null : reader.GetInt32(12),
                    Biography = reader.IsDBNull(13) ? null : reader.GetString(13)
                };

                BookDTO book = new BookDTO
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Author = bookauthor,
                    BookGenre = new List<int>(),
                    BookSubjects = new List<SubjectDTO>(),
                    ReleaseDate = DateOnly.FromDateTime(reader.GetDateTime(3)),
                    Description = reader.GetString(4),
                    Publisher = reader.GetString(5),
                    Rating = reader.GetInt32(6),
                    SeriesId = reader.IsDBNull(7) ? null : reader.GetInt32(7),
                    SeriesNumber = reader.IsDBNull(8) ? null : reader.GetInt32(8)
                };

                do
                {
                    if (!reader.IsDBNull(14))
                    {
                        int genreId = reader.GetInt32(14);

                        if (!book.BookGenre.Contains(genreId))
                        {
                            book.BookGenre.Add(genreId);
                        }
                    }

                    if (!reader.IsDBNull(15))
                    {
                        int subjectId = reader.GetInt32(15);

                        if (!book.BookSubjects.Any(s => s.Id == subjectId))
                        {
                            SubjectDTO subject = new SubjectDTO
                            {
                                Id = subjectId,
                                Name = reader.GetString(16)
                            };

                            book.BookSubjects.Add(subject);
                        }
                    }
                }
                while (reader.Read());

                return book;
            }
        }



        //public List<BookDTO> GetBooksForList() 
        //{
        //    using (SqlConnection connection = new SqlConnection(DBConnection.DBConnectionString))
        //    {
        //        connection.Open();

        //        List<BookDTO> booksdd = new List<BookDTO>();

        //        SqlCommand command = new SqlCommand("SELECT book.bookid, title, authorid FROM book", connection);
        //        SqlDataReader reader = command.ExecuteReader();
        //        while (reader.Read())
        //        {
        //            int currentId = reader.GetInt32(0);

        //            // 1. Check if the book is already in our list
        //            BookDTO book = booksdd.FirstOrDefault(a => a.Id == currentId);

        //            int authorid = reader.GetInt32(2);
        //            AuthorDTO authorDTO = _authorRepo.GetOneAuthorFromDB(authorid);

        //            AuthorDTO authorOnlyNameId = new AuthorDTO
        //            {
        //                Id = authorDTO.Id,
        //                Name = authorDTO.Name
        //            };


        //            // 2. If it doesn't exist, create it and add it to the list
        //            if (book == null)
        //            {
        //                book = new BookDTO
        //                {
        //                    Id = currentId,
        //                    Title = reader.GetString(1),
        //                    Author = authorOnlyNameId,
        //                };
        //                booksdd.Add(book);
        //            }
        //        }
        //        reader.Close();
        //        connection.Close();

        //        return booksdd;
        //    }
        //}

    }
}
