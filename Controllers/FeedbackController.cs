using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Feedback_System.Data;
using Feedback_System.Models;

namespace Feedback_System.Controllers;

public class FeedbackController : Controller
{
    private readonly ApplicationDbContext _context;

    public FeedbackController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? ratingFilter, string sortBy = "date_desc")
    {
        var feedbackQuery = _context.Feedbacks.AsQueryable();

        if (ratingFilter.HasValue)
        {
            feedbackQuery = feedbackQuery.Where(f => f.Rating == ratingFilter.Value);
        }

        feedbackQuery = sortBy switch
        {
            "date_asc" => feedbackQuery.OrderBy(f => f.CreatedAt),
            "rating_desc" => feedbackQuery.OrderByDescending(f => f.Rating).ThenByDescending(f => f.CreatedAt),
            "rating_asc" => feedbackQuery.OrderBy(f => f.Rating).ThenByDescending(f => f.CreatedAt),
            _ => feedbackQuery.OrderByDescending(f => f.CreatedAt),
        };

        var feedbackList = await feedbackQuery.ToListAsync();
        var allFeedback = await _context.Feedbacks.ToListAsync();

        var model = new FeedbackDashboardViewModel
        {
            Feedbacks = feedbackList,
            RatingFilter = ratingFilter,
            SortBy = sortBy,
            TotalFeedback = allFeedback.Count,
            AverageRating = allFeedback.Any() ? allFeedback.Average(f => f.Rating) : 0,
            PositiveFeedbackCount = allFeedback.Count(f => f.Rating >= 4),
            NegativeFeedbackCount = allFeedback.Count(f => f.Rating <= 2),
            RatingCounts = Enumerable.Range(1, 5).ToDictionary(
                rating => rating,
                rating => allFeedback.Count(f => f.Rating == rating))
        };

        return View(model);
    }

    public async Task<IActionResult> Summary()
    {
        var feedbackData = await _context.Feedbacks
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        var model = new FeedbackDashboardViewModel
        {
            Feedbacks = feedbackData,
            TotalFeedback = feedbackData.Count,
            AverageRating = feedbackData.Any() ? feedbackData.Average(f => f.Rating) : 0,
            PositiveFeedbackCount = feedbackData.Count(f => f.Rating >= 4),
            NegativeFeedbackCount = feedbackData.Count(f => f.Rating <= 2),
            RatingCounts = Enumerable.Range(1, 5).ToDictionary(
                rating => rating,
                rating => feedbackData.Count(f => f.Rating == rating))
        };

        return View(model);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Feedback feedback)
    {
        if (!ModelState.IsValid)
        {
            return View(feedback);
        }

        feedback.CreatedAt = DateTime.UtcNow;
        _context.Feedbacks.Add(feedback);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Thanks));
    }

    public IActionResult Thanks()
    {
        return View();
    }
}
