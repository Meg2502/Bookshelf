using BookshelfBL;
using BookshelfBL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using TestProject.FakeRepos;
using BookshelfBL.Services;
using BookshelfDAL.DTO;

namespace TestProject.UnitTest
{
    [TestClass]
    public class AddBookTest
    {
        [TestMethod]
        public void EnterBookInfo_AddBook_SavesBook()
        {
            //Arrange
            FakeBookRepository repository = new FakeBookRepository();
            BookService service = new BookService(repository);

            List<Genre> bookgenre = new List<Genre>() { Genre.Fiction };
            List<int> bookgenrebyint = new List<int>() { 2 };

            CreateBookModel book = new CreateBookModel("The Alchemist", 1, bookgenre, "Test", new DateOnly(1988, 1, 1), "HarperTorch");
            
            //Act - Subject of test
            BookDTO result = service.CreateBook(book);

            //Assert
            Assert.IsTrue(repository.AddWasCalled);

            Assert.AreEquivalent(1, repository.Books.Count);
            BookDTO savedBook = repository.Books.Single();

            Assert.AreSame(result, savedBook);
            Assert.AreEquivalent(book.Title, savedBook.Title);
            Assert.AreEquivalent(book.AuthorId, savedBook.AuthorId);
            Assert.AreSequenceEqual(bookgenrebyint, savedBook.BookGenre);
            Assert.AreEquivalent(book.Description, savedBook.Description);
            Assert.AreEquivalent(book.ReleaseDate, savedBook.ReleaseDate);
            Assert.AreEquivalent(book.Publisher, savedBook.Publisher);
        }

        [TestMethod]
        public void EnterBookInfo_EmptyTitle_ShowsErrorMessage()
        {
            // Arrange
            FakeBookRepository repository = new FakeBookRepository();
            BookService service = new BookService(repository);

            List<Genre> bookgenre = new List<Genre>() { Genre.Fiction };

            // Act
            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => service.CreateBook(new CreateBookModel(
                    "", 1, bookgenre, "Test",
                    new DateOnly(1988, 1, 1), "HarperTorch")));

            // Assert
            Assert.AreEqual("Please fill in book title", exception.Message);
            Assert.IsFalse(repository.AddWasCalled);
            Assert.AreEqual(0, repository.Books.Count); //niet toegevoegd aan systeem check
        }

        [TestMethod]
        public void EnterBookInfo_EmptyAuthor_ShowsErrorMessage()
        {
            // Arrange
            FakeBookRepository repository = new FakeBookRepository();
            BookService service = new BookService(repository);

            List<Genre> bookgenre = new List<Genre>() { Genre.Fiction };

            // Act
            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => service.CreateBook(new CreateBookModel(
                    "The Alchemist", 0, bookgenre, "Test",
                    new DateOnly(1988, 1, 1), "HarperTorch")));

            // Assert
            Assert.AreEqual("Please select an author", exception.Message);
            Assert.IsFalse(repository.AddWasCalled);
            Assert.AreEqual(0, repository.Books.Count);
        }

        //TODO Once role based access is implemented admin check

        [TestMethod]
        public void EnterBookInfo_DuplicateTitleAndAuthor_ShowsAlreadyExistsMessage()
        {
            // Arrange
            FakeBookRepository repository = new FakeBookRepository();
            BookService service = new BookService(repository);

            List<Genre> bookgenre = new List<Genre>() { Genre.Fiction };

            CreateBookModel book = new CreateBookModel(
                "The Alchemist", 1, bookgenre, "Test",
                new DateOnly(1988, 1, 1), "HarperTorch");

            service.CreateBook(book); 

            // Act
            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => service.CreateBook(book));

            // Assert
            Assert.AreEqual(1, repository.Books.Count);
        }

        //[Fact]
        //public void GivenAMovieWithTwoRatings_GetAverageRating_ReturnsAverage()
        //{
        //    //Arrange
        //    Movie movie = new MovieAfter2000("test", 2010);
        //    movie.AddRating(new Rating(2, DateTime.Now, new Rater("test@test.nl", 0)));
        //    movie.AddRating(new Rating(4, DateTime.Now, new Rater("test@test.nl", 0)));
        //    double expected = 3;

        //    //Act - Subject of Test
        //    double result = movie.GetAverageRating();

        //    //Assert
        //    Assert.Equal(expected, result);
        //}

        //[Fact]
        //public void GivenAMovieWithoutRatings_GetAverageRating_ReturnsZero()
        //{
        //    //Arrange
        //    Movie movie = new MovieAfter2000("test", 2010);
        //    double expected = 0;

        //    //Act - Subject of Test
        //    double result = movie.GetAverageRating();

        //    //Assert
        //    Assert.Equal(expected, result);
        //}
    }
}
