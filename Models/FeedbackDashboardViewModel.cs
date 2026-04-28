using System.Collections.Generic;

namespace Feedback_System.Models;

public class FeedbackDashboardViewModel
{
    public IEnumerable<Feedback> Feedbacks { get; set; } = Enumerable.Empty<Feedback>();
    public int? RatingFilter { get; set; }
    public string SortBy { get; set; } = "date_desc";
    public int TotalFeedback { get; set; }
    public double AverageRating { get; set; }
    public int PositiveFeedbackCount { get; set; }
    public int NegativeFeedbackCount { get; set; }
    public Dictionary<int, int> RatingCounts { get; set; } = new();
}
