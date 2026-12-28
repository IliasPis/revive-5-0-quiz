using System;
using System.Linq;
using NUnit.Framework;
using PolyglotQuiz.Content;
using PolyglotQuiz.Replication;
using PolyglotQuiz.Results;
using PolyglotQuiz.Simulation;

namespace PolyglotQuiz.Tests
{
    public class UnreliableConnectionTests
    {
        private const int Matches = 500;

        private static readonly QuestionBank Bank = new QuestionBank(SampleQuestions.All, fallbackLanguage: "en");

        [TestCase(0.0)]
        [TestCase(0.5)]
        [TestCase(0.8)]
        public void Both_sides_finish_with_the_same_rounds_and_reports(double loss)
        {
            for (int seed = 0; seed < Matches; seed++)
            {
                var match = new SimulatedMatch(seed, Bank, TimeSpan.FromSeconds(20), loss);

                Assert.That(match.Play(limit: TimeSpan.FromHours(1)), Is.True, $"Match {seed} does not end");
                Assert.That(match.Guest.Rounds, Is.EqualTo(match.Host.Rounds), $"Match {seed} differs");
                Assert.That(Points(match.Guest.Rounds), Is.EqualTo(Points(match.Host.Rounds)));
            }
        }

        private static int[] Points(System.Collections.Generic.IReadOnlyList<Round> rounds)
        {
            return new[] { Side.Host, Side.Guest }.Select(side => Report.For(side, rounds, Bank).Points).ToArray();
        }
    }
}
