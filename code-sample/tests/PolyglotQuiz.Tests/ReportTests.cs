using System.Linq;
using NUnit.Framework;
using PolyglotQuiz.Content;
using PolyglotQuiz.Replication;
using PolyglotQuiz.Results;

namespace PolyglotQuiz.Tests
{
    public class ReportTests
    {
        private static readonly QuestionBank Bank = new QuestionBank(SampleQuestions.All, fallbackLanguage: "en");

        [Test]
        public void The_weakest_topic_comes_first_and_a_missing_answer_counts_as_wrong()
        {
            var rounds = new[]
            {
                new Round("sunlight", host: 1, guest: null),
                new Round("planet", host: 0, guest: 0),
                new Round("river", host: null, guest: 2),
            };

            Report host = Report.For(Side.Host, rounds, Bank);
            Assert.That(host.Points, Is.EqualTo(2));
            Assert.That(host.Topics.Select(topic => topic.Topic), Is.EqualTo(new[] { "Geography", "Astronomy" }));

            Report guest = Report.For(Side.Guest, rounds, Bank);
            Assert.That(guest.Points, Is.EqualTo(2));
            Assert.That(guest.Topics[0].Share, Is.EqualTo(0.5));
        }
    }
}
