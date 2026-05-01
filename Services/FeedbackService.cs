class FeedbackService
{
    private readonly List<Feedback> _feedbacks = new List<Feedback>()
    {
        new Feedback {Name = "Alice", Email = "alice@example.com", Comment = "Great product! Highly recommend." },
        new Feedback { Name = "Bob", Email = "bob@example.com", Comment = "Good value for the price." },
        new Feedback { Name = "Charlie", Email = "charlie@example.com", Comment = "Not satisfied with the quality." }
    };

    public void AddFeedback(Feedback feedback)
    {
        _feedbacks.Add(feedback);
    }

    public List<Feedback> GetFeedbacks()
    {
        return _feedbacks;
    }
}