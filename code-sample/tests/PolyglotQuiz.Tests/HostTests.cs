using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PolyglotQuiz.Replication;

namespace PolyglotQuiz.Tests
{
    public class HostTests
    {
        private static readonly TimeSpan TimePerQuestion = TimeSpan.FromSeconds(20);
        private static readonly TimeSpan Interval = TimeSpan.FromSeconds(1);

        private readonly List<Snapshot> _sent = new List<Snapshot>();
        private Host _host = null!;

        [SetUp]
        public void Open_a_match_with_two_questions()
        {
            _sent.Clear();
            _host = new Host(new[] { "first", "second" }, TimePerQuestion, Interval, _sent.Add);
        }

        [Test]
        public void The_round_closes_as_soon_as_both_have_answered()
        {
            _host.Choose(1);
            Assert.That(_host.Rounds, Is.Empty);

            _host.Receive(new Answer(round: 0, choice: 2));

            Assert.That(_host.Rounds.Single().ChoiceOf(Side.Host), Is.EqualTo(1));
            Assert.That(_host.Rounds.Single().ChoiceOf(Side.Guest), Is.EqualTo(2));
            Assert.That(_host.QuestionId, Is.EqualTo("second"));
        }

        [Test]
        public void An_answer_that_arrives_twice_or_too_late_changes_nothing()
        {
            _host.Receive(new Answer(round: 0, choice: 2));
            _host.Receive(new Answer(round: 0, choice: 0));
            _host.Choose(1);
            _host.Receive(new Answer(round: 0, choice: 0));

            Assert.That(_host.Rounds.Single().ChoiceOf(Side.Guest), Is.EqualTo(2));
            Assert.That(_sent[^1].HasGuestAnswered, Is.False);
        }

        [Test]
        public void When_the_time_is_over_the_missing_answer_stays_empty()
        {
            _host.Choose(1);
            _host.Tick(TimePerQuestion);

            Assert.That(_host.Rounds.Single().ChoiceOf(Side.Host), Is.EqualTo(1));
            Assert.That(_host.Rounds.Single().ChoiceOf(Side.Guest), Is.Null);
            Assert.That(_host.TimeLeft, Is.EqualTo(TimePerQuestion));
        }

        [Test]
        public void The_whole_state_is_sent_again_in_every_interval()
        {
            _host.Tick(Interval);
            _host.Tick(Interval);
            _host.Tick(Interval);

            Assert.That(_sent.Select(snapshot => snapshot.Version), Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(_sent.Select(snapshot => snapshot.QuestionId), Is.All.EqualTo("first"));
        }

        [Test]
        public void After_the_last_round_there_is_no_question_and_no_further_answer()
        {
            _host.Tick(TimePerQuestion);
            _host.Tick(TimePerQuestion);

            _host.Choose(1);
            _host.Receive(new Answer(round: 2, choice: 1));

            Assert.That(_host.QuestionId, Is.Null);
            Assert.That(_host.Rounds, Has.Count.EqualTo(2));
        }
    }
}
