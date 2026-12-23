using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Bookshelf.ViewModels;
using BookshelfBL.Models;
using BookshelfBL.Services;
using BookshelfDAL.Interfaces;

namespace Bookshelf.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ReviewService _reviewservice;
        private readonly BookService _bookService;
        //private readonly UserService _userService;

        public ReviewController(ReviewService reviewservice, BookService bookService)//, UserService userService)
        {
            _reviewservice = reviewservice;
            _bookService = bookService;
            //_userService = userService;
        }

        // GET: ReviewController
        //TODO: List of reviews for one user
        public ActionResult Index()
        {
            return View();
        }


        // GET: ReviewController/Create
        public ActionResult AddReview(int bookId, int userId)
        {
            BookModel? book=_bookService.GetBookById(bookId);

            UserModel user = new UserModel(1);

            //UserModel? user=_userService.GetUserById(userId);

            if (book == null || user == null)
            {
                return NotFound();
            }

            CreateReviewViewModel viewModel = new CreateReviewViewModel();

            viewModel.Book = book;
            viewModel.UserId = user.Id;

            //todo get userid
            return View(viewModel);
        }

        // POST: ReviewController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddReview(CreateReviewViewModel review)
        {
            
            if (!ModelState.IsValid)
            {
                return View(review);
            }

            

            ReviewModel newreview = new ReviewModel(review.UserId, review.Book, review.StoryRating, review.CharacterRating,
                review.WritingRating, review.OriginalityRating, review.Spoiler, review.Visibility, review.WrittenReview);
            try
            {
                _reviewservice.CreateReview(newreview);
                return RedirectToAction(nameof(newreview));
            }
            catch (InvalidOperationException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                return View(review);
            }
        }

        // GET: ReviewController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ReviewController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ReviewController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ReviewController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
