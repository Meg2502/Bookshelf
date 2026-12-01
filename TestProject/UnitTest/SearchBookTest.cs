using BookshelfBL;
using BookshelfBL.Models;
using BookshelfBL.Services;
using BookshelfDAL.Author;
using BookshelfDAL.Book;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Text;
using TestProject.FakeRepos;

namespace TestProject.UnitTest
{
    [TestClass]
    public class SearchBookTest
    {
        [DataTestMethod]
        [DataRow("The alchemist", 1, 0)]
        [DataRow("Alchemist", 1, 0)]
        [DataRow("Paulo", 0, 1)]
        [DataRow("Coehlo", 0, 1)]
        public void EnterNameorTitle_Search_ShowResults(string searchString, int expectedBooks, int expectedAuthors)
        {
            //Arrange
            FakeSearchRepository repo = new FakeSearchRepository();
            SearchService service = new SearchService(repo);

            repo.Books.Add(new BookDTO
            {
                Id = 1,
                Title = "The Alchemist",
                AuthorName = "Paulo Coehlo"
            });

            repo.Authors.Add(new AuthorDTO
            {
                Id = 1,
                Name = "Paulo Coehlo",
                Birthdate = new DateOnly(1959, 11, 1)
            });

            //act
            SearchResult result = service.GetSearchResults(searchString);


            //Assert
            Assert.AreEqual(expectedBooks, result.Books.Count);
            Assert.AreEqual(expectedAuthors, result.Authors.Count);
        }

        [TestMethod]
        [DataRow("The alchemist", 0, 0)]
        [DataRow("Alchemist", 0, 0)]
        [DataRow("Paulo", 0, 0)]
        [DataRow("Coehlo", 0, 0)]
        public void EnterNameorTitle_Search_NoResultsFound(string searchString, int expectedBooks, int expectedAuthors)
        {
            //Arrange
            FakeSearchRepository repo = new FakeSearchRepository();
            SearchService service = new SearchService(repo);

            //act
            SearchResult result = service.GetSearchResults(searchString);


            //Assert
            Assert.AreEqual(expectedBooks, result.Books.Count);
            Assert.AreEqual(expectedAuthors, result.Authors.Count);

        }

        [TestMethod]
        public void NoSearchEntered_Search_NoResultsFound()
        {
            //Arrange
            FakeSearchRepository repo = new FakeSearchRepository();
            FakeAuthorRepository authorRepository = new FakeAuthorRepository();
            FakeBookRepository bookRepository = new FakeBookRepository();
            SearchService service = new SearchService(repo);

            bookRepository.Books.Add(new BookDTO
            {
                Id = 1,
                Title = "The Alchemist",
                AuthorName = "Paulo Coehlo"
            });

            authorRepository.Authors.Add(new AuthorDTO
            {
                Id = 1,
                Name = "Paulo Coehlo",
                Birthdate = new DateOnly(1959, 11, 1)
            });


            int expectedBooks = 0;
            int expectedAuthors = 0;
            string searchString = "";

            //act
            SearchResult result = service.GetSearchResults(searchString);


            //Assert
            Assert.AreEqual(expectedBooks, result.Books.Count);
            Assert.AreEqual(expectedAuthors, result.Authors.Count);
        }
    }


}


//[TestMethod]
//public void EnterBookInfo_AddBook_SavesBook()
//{
//    //Arrange
//    FakeBookRepository repository = new FakeBookRepository();
//    BookService service = new BookService(repository);

//    List<Genre> bookgenre = new List<Genre>() { Genre.Fiction };


//    BookModel book = new BookModel("The Alchemist", 1, bookgenre, "Test", new DateOnly(1988, 1, 1), "HarperTorch");


//    //Act - Subject of test
//    BookDTO result = service.CreateBook(book);

//    //Assert
//    Assert.IsTrue(repository.AddWasCalled);

//    Assert.AreEqual(1, repository.Books.Count);
//    BookDTO savedBook = repository.Books.Single();

//    Assert.AreSame(result, savedBook);
//    Assert.AreEqual(book.Title, savedBook.Title);
//    Assert.AreEqual(book.AuthorID, savedBook.AuthorId);
//    Assert.AreEqual(book.Description, savedBook.Description);
//    Assert.AreEqual(book.ReleaseDate, savedBook.ReleaseDate);
//    Assert.AreEqual(book.Publisher, savedBook.Publisher);
//    CollectionAssert.AreEqual(
//        new[] { (int)Genre.Fiction },
//        savedBook.BookGenre.ToArray());
//}