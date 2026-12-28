using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PolyglotQuiz.Replication;

namespace PolyglotQuiz.Tests
{
    public class GuestTests
    {
        private static readonly TimeSpan Interval = TimeSpan.FromSeconds(1);

        private readonly List<Answer> _sent = new List<Answer>();
        private Guest _guest = null!;

        [SetUp]
        public void Join_a_match_in_the_first_round()
        {
            _sent.Clear();
            _guest = new Guest(Interval, _sent.Add);
            _guest.Receive(NewSnapshot(version: 5, rounds: 0, secondsLeft: 20));
        }

        [Test]
        public void An_older_snapshot_does_not_turn_the_match_back()
        {
            _guest.Receive(NewSnapshot(version: 7, rounds: 1, secondsLeft: 20));
            _guest.Receive(NewSnapshot(version: 6, rounds: 0, secondsLeft: 3));

            Assert.That(_guest.Rounds, Has.Count.EqualTo(1));
            Assert.That(_guest.TimeLeft, Is.EqualTo(TimeSpan.FromSeconds(20)));
        }

        [Test]
        public void One_snapshot_is_enough_after_any_number_of_lost_ones()
        {
            _guest.Receive(NewSnapshot(version: 90, rounds: 4, secondsLeft: 12));

            Assert.That(_guest.Rounds, Has.Count.EqualTo(4));
            Assert.That(_guest.TimeLeft, Is.EqualTo(TimeSpan.FromSeconds(12)));
        }

        [Test]
        public void Only_a_large_difference_moves_the_clock()
        {
            _guest.Tick(TimeSpan.FromSeconds(5));

            _guest.Receive(NewSnapshot(version: 6, rounds: 0, secondsLeft: 15.2));
            Assert.That(_guest.TimeLeft, Is.EqualTo(TimeSpan.FromSeconds(15)));

            _guest.Receive(NewSnapshot(version: 7, rounds: 0, secondsLeft: 13));
            Assert.That(_guest.TimeLeft, Is.EqualTo(TimeSpan.FromSeconds(13)));
        }

        [Test]
        public void The_answer_is_repeated_until_a_snapshot_confirms_it()
        {
            _guest.Choose(2);
            _guest.Tick(Interval);
            _guest.Tick(Interval);
            Assert.That(_sent, Has.Count.EqualTo(3));
            Assert.That(_sent.Select(answer => answer.Choice), Is.All.EqualTo(2));

            _guest.Receive(NewSnapshot(version: 6, rounds: 0, secondsLeft: 18, hasGuestAnswered: true));
            _guest.Tick(Interval);
            Assert.That(_sent, Has.Count.EqualTo(3));
        }

        [Test]
        public void There_is_one_answer_for_each_round()
        {
            _guest.Choose(2);
            _guest.Choose(1);
            Assert.That(_sent, Has.Count.EqualTo(1));

            _guest.Receive(NewSnapshot(version: 6, rounds: 1, secondsLeft: 20));
            _guest.Choose(1);
            Assert.That(_sent[^1].Round, Is.EqualTo(1));
        }

        private static Snapshot NewSnapshot(int version, int rounds, double secondsLeft, bool hasGuestAnswered = false)
        {
            Round[] closed = Enumerable.Repeat(new Round("question", host: 0, guest: 0), rounds).ToArray();
            return new Snapshot(version, closed, "open", TimeSpan.FromSeconds(secondsLeft), hasGuestAnswered);
        }
    }
}
