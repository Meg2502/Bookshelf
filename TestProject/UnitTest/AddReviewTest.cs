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
    public class AddReviewTest
    {
        
        //review already exists
        //currently reading is true
 
        [TestMethod]
        public void CreateReview_Save_ReviewWasCreated()
        {
            //Arrange
            List<Genre> bookgenre = new List<Genre>() { Genre.Fiction };
            var user = new UserModel(1);
            var author = new AuthorModel("Paulho Coelho", 1, new DateOnly(1994, 1, 1));
            var book = new BookModel(1, "The Alchemist", author, bookgenre, "Test", new DateOnly(1988, 1, 1), "HarperTorch");
            var review = new ReviewModel(
                user, book, 1, 3, 4, 5, true, 1, "I enjoyed the story.");

            FakeReviewRepository repo = new FakeReviewRepository();
            ReviewService service = new ReviewService(repo);


            //act
            service.CreateReview(review);

            //assert
            Assert.AreEquivalent(1, repo.Reviews.Count);
            ReviewDTO savedReview = repo.Reviews.Single();

            Assert.AreEquivalent(review.User.Id, savedReview.User.Id);
            Assert.AreEquivalent(review.Book.Id, savedReview.Book.Id);
            Assert.AreEquivalent(review.StoryRating, savedReview.StoryRating);
            Assert.AreEquivalent(review.CharacterRating, savedReview.CharacterRating);
            Assert.AreEquivalent(review.WritingRating, savedReview.WritingRating);
            Assert.AreEquivalent(review.OverallRating, savedReview.OverallRating);
            Assert.AreEquivalent(review.Spoiler, savedReview.Spoiler);
            Assert.AreEquivalent(review.Visibility, savedReview.Visibility);
            Assert.AreEquivalent(review.WrittenReview, savedReview.WrittenReview);
            
        }

        [DataTestMethod]
        // Story
        [DataRow(0, 3, 3, 3, false)]
        [DataRow(1, 3, 3, 3, true)]
        [DataRow(5, 3, 3, 3, true)]
        [DataRow(6, 3, 3, 3, false)]
        // Character
        [DataRow(3, 0, 3, 3, false)]
        [DataRow(3, 1, 3, 3, true)]
        [DataRow(3, 5, 3, 3, true)]
        [DataRow(3, 6, 3, 3, false)]
        // Writing
        [DataRow(3, 3, 0, 3, false)]
        [DataRow(3, 3, 1, 3, true)]
        [DataRow(3, 3, 5, 3, true)]
        [DataRow(3, 3, 6, 3, false)]
        // Originality
        [DataRow(3, 3, 3, 0, false)]
        [DataRow(3, 3, 3, 1, true)]
        [DataRow(3, 3, 3, 5, true)]
        [DataRow(3, 3, 3, 6, false)]
        public void CreateReviewWithInvalidRating_TryToSave_DoesNotSaveReview(int storyRating, int characterRating, int writingRating, int originalityRating, bool shouldSave)
        {
            var bookgenre = new List<Genre> { Genre.Fiction };
            var user = new UserModel(1);
            var author = new AuthorModel("Paulho Coelho", 1, new DateOnly(1994, 1, 1));
            var book = new BookModel(1, "The Alchemist", author, bookgenre, "Test", new DateOnly(1988, 1, 1), "HarperTorch");

            var repo = new FakeReviewRepository();
            var service = new ReviewService(repo);

            if (!shouldSave)
            {
                //act
                InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => service.CreateReview(new ReviewModel(
                user, book, storyRating, characterRating, writingRating,
                originalityRating, true, 1, "I enjoyed the story.")));

                // Assert
                Assert.IsFalse(repo.AddWasCalled);
                Assert.AreEqual(0, repo.Reviews.Count); //niet toegevoegd aan systeem check
            }

            ReviewModel CreateModel() => new ReviewModel(user, book, storyRating, characterRating, writingRating, originalityRating, true, 1, "I enjoyed the story.");

            //act
            service.CreateReview(CreateModel());

            //assert
            Assert.AreEqual(1, repo.Reviews.Count, "Expected exactly one saved review.");
            ReviewDTO savedReview = repo.Reviews.Single();

            Assert.AreEqual(storyRating, savedReview.StoryRating, "Story rating differs.");
            Assert.AreEqual(characterRating, savedReview.CharacterRating, "Character rating differs.");
            Assert.AreEqual(writingRating, savedReview.WritingRating, "Writing rating differs.");
            Assert.AreEqual(originalityRating, savedReview.OriginalityRating, "Fourth rating differs.");
        }


        [TestMethod]
        public void CreateReview_Save_ReviewAlreadyExists()
        {
            //Arrange
            List<Genre> bookgenre = new List<Genre>() { Genre.Fiction };
            var user = new UserModel(1);
            var author = new AuthorModel("Paulho Coelho", 1, new DateOnly(1994, 1, 1));
            var book = new BookModel(1, "The Alchemist", author, bookgenre, "Test", new DateOnly(1988, 1, 1), "HarperTorch");
            var review = new ReviewModel(
                user, book, 1, 3, 4, 5, true, 1, "I enjoyed the story.");

            FakeReviewRepository repo = new FakeReviewRepository();
            ReviewService service = new ReviewService(repo);

            UserDTO userdto = new UserDTO { Id = 1 };
            BookDTO bookdto = new BookDTO { Title = "The Alchemist", Id = 1, Author = new AuthorDTO { Name = "Paulho Coelho", Id = 1, Birthdate = new DateOnly(1994, 1, 1) }, BookGenre = new List<int> { 1 }, Description = "Test", ReleaseDate = new DateOnly(1988, 1, 1), Publisher = "HarperTorch" };

            ReviewDTO reviewdto = new ReviewDTO
            {
                User = userdto,
                Book = bookdto,
                StoryRating = 1,
                CharacterRating = 3,
                WritingRating = 4,
                OriginalityRating = 5,
                Spoiler = true,
                Visibility = 1,
                WrittenReview = "I enjoyed the story."
            };

            repo.Reviews.Add(reviewdto);

            //act
            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => service.CreateReview(review));

            //Assert
            Assert.AreEqual(1, repo.Reviews.Count);

        }
    }
}
