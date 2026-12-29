using LearnSystem.Data;
using LearnSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnSystem.Services
{

    public class HomeStats
    {
        public int Total { get; set; }
        public int Viewed { get; set; }
        public int Learned { get; set; }
        public int Correct { get; set; }
        public int Wrong { get; set; }
        public int Skipped { get; set; }
        public double ReadinessPercent { get; set; }
    }

    public class ExamSummary
    {
        public int IdExam { get; set; }
        public DateTime ExamDate { get; set; }
        public int Total { get; set; }
        public int Correct { get; set; }
        public int Percent { get; set; }
        public bool IsPassed { get; set; }
    }
    public class BoardCell
    {
        public int IdQuestion { get; set; }
        public int IdTopic { get; set; }
        public string TopicName { get; set; } = "";
        public string TextQuestion { get; set; } = "";
        public string Status { get; set; } = "new";
    }

    public class TopicTile
    {
        public int IdTopic { get; set; }
        public string NameTopic { get; set; } = "";
        public int Total { get; set; }
        public int Green { get; set; }
        public int Yellow { get; set; }
        public int Red { get; set; }
        public int New { get; set; }
    }

    public class TopicRow
    {
        public int IdTopic { get; set; }
        public string NameTopic { get; set; } = "";
        public List<BoardCell> Cells { get; set; } = new();
    }

    public class ProgressService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public ProgressService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task UpdateProgressAsync(int userId, int questionId, bool isCorrect)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var progress = await context.UserProgresses
                .FirstOrDefaultAsync(p => p.IdUserSystem == userId && p.IdQuestion == questionId);

            if (progress == null)
            {
                progress = new UserProgress
                {
                    IdUserSystem = userId,
                    IdQuestion = questionId,
                    QuestionStatus = "new",
                    LastUpdated = DateTime.Now
                };
                context.UserProgresses.Add(progress);
            }

            if (!isCorrect)
            {
                progress.QuestionStatus = "red";
            }
            else
            {
                if (progress.QuestionStatus == "new" || progress.QuestionStatus == "red")
                    progress.QuestionStatus = "yellow";
                else if (progress.QuestionStatus == "yellow")
                    progress.QuestionStatus = "green";
            }

            progress.LastUpdated = DateTime.Now;
            await context.SaveChangesAsync();
        }

        public async Task<List<BoardCell>> GetBoardAsync(int userId, int disciplineId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var questions = await context.Questions
                .Include(q => q.IdTopicNavigation)
                .Where(q => q.IdTopicNavigation.IdDiscipline == disciplineId)
                .OrderBy(q => q.IdTopic)
                .ThenBy(q => q.IdQuestion)
                .ToListAsync();

            var progress = await context.UserProgresses
                .Where(p => p.IdUserSystem == userId)
                .ToDictionaryAsync(p => p.IdQuestion, p => p.QuestionStatus);

            return questions.Select(q => new BoardCell
            {
                IdQuestion = q.IdQuestion,
                IdTopic = q.IdTopic,
                TopicName = q.IdTopicNavigation?.NameTopic ?? "",
                TextQuestion = q.TextQuestion,
                Status = progress.TryGetValue(q.IdQuestion, out var s) ? s : "new"
            }).ToList();
        }

        public async Task<List<TopicTile>> GetTopicTilesAsync(int userId, int disciplineId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var topics = await context.Topics
                .Where(t => t.IdDiscipline == disciplineId)
                .OrderBy(t => t.IdTopic)
                .ToListAsync();

            var questionIds = await context.Questions
                .Where(q => q.IdTopicNavigation.IdDiscipline == disciplineId)
                .Select(q => new { q.IdQuestion, q.IdTopic })
                .ToListAsync();

            var progress = await context.UserProgresses
                .Where(p => p.IdUserSystem == userId)
                .ToDictionaryAsync(p => p.IdQuestion, p => p.QuestionStatus);

            return topics.Select(t =>
            {
                var qs = questionIds.Where(x => x.IdTopic == t.IdTopic).ToList();
                var statuses = qs.Select(x => progress.TryGetValue(x.IdQuestion, out var s) ? s : "new").ToList();
                return new TopicTile
                {
                    IdTopic = t.IdTopic,
                    NameTopic = t.NameTopic,
                    Total = qs.Count,
                    Green = statuses.Count(s => s == "green"),
                    Yellow = statuses.Count(s => s == "yellow"),
                    Red = statuses.Count(s => s == "red"),
                    New = statuses.Count(s => s == "new")
                };
            }).ToList();
        }

        public async Task<List<BoardCell>> GetTopicQuestionsAsync(int userId, int topicId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var questions = await context.Questions
                .Where(q => q.IdTopic == topicId)
                .OrderBy(q => q.IdQuestion)
                .ToListAsync();

            var progress = await context.UserProgresses
                .Where(p => p.IdUserSystem == userId)
                .ToDictionaryAsync(p => p.IdQuestion, p => p.QuestionStatus);

            return questions.Select(q => new BoardCell
            {
                IdQuestion = q.IdQuestion,
                IdTopic = q.IdTopic,
                TopicName = "",
                TextQuestion = q.TextQuestion,
                Status = progress.TryGetValue(q.IdQuestion, out var s) ? s : "new"
            }).ToList();
        }
        public async Task<List<TopicRow>> GetTopicRowsAsync(int userId, int disciplineId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var topics = await context.Topics
                .Where(t => t.IdDiscipline == disciplineId)
                .OrderBy(t => t.IdTopic)
                .ToListAsync();

            var questions = await context.Questions
                .Where(q => q.IdTopicNavigation.IdDiscipline == disciplineId)
                .OrderBy(q => q.IdQuestion)
                .Select(q => new { q.IdQuestion, q.IdTopic, q.TextQuestion })
                .ToListAsync();

            var progress = await context.UserProgresses
                .Where(p => p.IdUserSystem == userId)
                .ToDictionaryAsync(p => p.IdQuestion, p => p.QuestionStatus);

            return topics.Select(t => new TopicRow
            {
                IdTopic = t.IdTopic,
                NameTopic = t.NameTopic,
                Cells = questions
                    .Where(q => q.IdTopic == t.IdTopic)
                    .Select(q => new BoardCell
                    {
                        IdQuestion = q.IdQuestion,
                        IdTopic = q.IdTopic,
                        TopicName = t.NameTopic,
                        TextQuestion = q.TextQuestion,
                        Status = progress.TryGetValue(q.IdQuestion, out var s) ? s : "new"
                    }).ToList()
            }).ToList();
        }

        public async Task<HomeStats> GetHomeStatsAsync(int userId, int disciplineId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var questionIds = await context.Questions
                .Where(q => q.IdTopicNavigation.IdDiscipline == disciplineId)
                .Select(q => q.IdQuestion)
                .ToListAsync();

            var total = questionIds.Count;
            var progress = await context.UserProgresses
                .Where(p => p.IdUserSystem == userId && questionIds.Contains(p.IdQuestion))
                .ToListAsync();

            int green = progress.Count(p => p.QuestionStatus == "green");
            int yellow = progress.Count(p => p.QuestionStatus == "yellow");
            int red = progress.Count(p => p.QuestionStatus == "red");
            int viewed = progress.Count(p => p.QuestionStatus != "new");
            int newCount = total - viewed;

            double readiness = total == 0 ? 0 : (green * 1.0 + yellow * 0.5) / total * 100.0;

            return new HomeStats
            {
                Total = total,
                Viewed = viewed,
                Learned = green,
                Correct = green + yellow,
                Wrong = red,
                Skipped = newCount,
                ReadinessPercent = Math.Round(readiness, 1)
            };
        }

        public async Task<List<ExamSummary>> GetExamSummariesAsync(int userId, int take = 5)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            var exams = await context.Exams
                .Where(e => e.IdUserSystem == userId)
                .OrderByDescending(e => e.ExamDate)
                .Take(take)
                .Select(e => new
                {
                    e.IdExam,
                    e.ExamDate,
                    Total = e.ExamQuestions.Count,
                    Correct = e.ExamQuestions.Count(q => q.IsCorrect)
                })
                .ToListAsync();

            return exams.Select(e => new ExamSummary
            {
                IdExam = e.IdExam,
                ExamDate = e.ExamDate,
                Total = e.Total,
                Correct = e.Correct,
                Percent = e.Total == 0 ? 0 : (int)Math.Round(100.0 * e.Correct / e.Total),
                IsPassed = e.Total > 0 && (100.0 * e.Correct / e.Total) >= 70
            }).ToList();
        }
    }
}