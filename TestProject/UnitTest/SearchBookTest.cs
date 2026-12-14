using BookshelfBL;
using BookshelfBL.Models;
using BookshelfBL.Services;
using BookshelfDAL.DTO;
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
        [DataRow("The alchemist")]
        [DataRow("Alchemist")]
        [DataRow("Paulo")]
        [DataRow("Coehlo")]
        public void EnterNameorTitle_Search_ShowResults(string searchString)    
        {
            //Arrange
            FakeSearchRepository repo = new FakeSearchRepository();
            SearchService service = new SearchService(repo);

            repo.Authors.Add(new AuthorDTO
            {
                Id = 1,
                Name = "Paulo Coehlo",
                Birthdate = new DateOnly(1959, 11, 1)
            });

            repo.Books.Add(new BookDTO
            {
                Id = 1,
                Title = "The Alchemist",
                Author = new AuthorDTO
                {
                    Id = 1,
                    Name = "Paulo Coehlo",
                    Birthdate = new DateOnly(1959, 11, 1)
                }
            });

            //act
            SearchResult result = service.GetSearchResults(searchString);


            //Assert
            foreach (BookModel book in result.Books)
            { 
                StringAssert.Contains(book.Title.ToUpper(), searchString.ToUpper());
            }

            foreach (AuthorModel author in result.Authors)
            {
                StringAssert.Contains(author.Name.ToUpper(), searchString.ToUpper());
            }
            
        }

        [DataTestMethod]
        [DataRow("The alchemist")]
        [DataRow("Alchemist")]
        [DataRow("Paulo")]
        [DataRow("Coehlo")]
        public void EnterNameorTitle_Search_NoResultsFound(string searchString)
        {
            //Arrange
            FakeSearchRepository repo = new FakeSearchRepository();
            SearchService service = new SearchService(repo);

            //act
            SearchResult result = service.GetSearchResults(searchString);


            //Assert
            foreach (BookModel book in result.Books)
            {
                StringAssert.Contains(book.Title.ToUpper(), searchString.ToUpper());
            }

            foreach (AuthorModel author in result.Authors)
            {
                StringAssert.Contains(author.Name.ToUpper(), searchString.ToUpper());
            }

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
                Author = new AuthorDTO
                {
                    Id = 1,
                    Name = "Paulo Coehlo",
                    Birthdate = new DateOnly(1959, 11, 1)
                }
            });

            authorRepository.Authors.Add(new AuthorDTO
            {
                Id = 1,
                Name = "Paulo Coehlo",
                Birthdate = new DateOnly(1959, 11, 1)
            });


            string searchString = "";

            //act
            SearchResult result = service.GetSearchResults(searchString);


            //Assert
            foreach (BookModel book in result.Books)
            {
                StringAssert.Contains(book.Title.ToUpper(), searchString.ToUpper());
            }

            foreach (AuthorModel author in result.Authors)
            {
                StringAssert.Contains(author.Name.ToUpper(), searchString.ToUpper());
            }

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