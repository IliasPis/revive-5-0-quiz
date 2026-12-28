using System.Collections.Generic;
using System.Linq;
using PolyglotQuiz.Content;
using PolyglotQuiz.Replication;

namespace PolyglotQuiz.Results
{
    /// <summary>
    /// The result of a player, worked out from the rounds. Because both sides have the same rounds, both show the same
    /// report without sending it.
    /// </summary>
    public sealed class Report
    {
        private Report(IReadOnlyList<TopicResult> topics)
        {
            Topics = topics;
        }

        /// <summary>The topics of the match, with the weakest one first.</summary>
        public IReadOnlyList<TopicResult> Topics { get; }

        public int Points => Topics.Sum(topic => topic.Right);

        public static Report For(Side side, IEnumerable<Round> rounds, QuestionBank bank)
        {
            return new Report(rounds
                .Select(round => (Question: bank[round.QuestionId], Choice: round.ChoiceOf(side)))
                .GroupBy(item => item.Question.Topic)
                .Select(topic => new TopicResult(
                    topic.Key, topic.Count(item => item.Choice == item.Question.RightChoice), topic.Count()))
                .OrderBy(topic => topic.Share)
                .ThenBy(topic => topic.Topic)
                .ToArray());
        }
    }
}
