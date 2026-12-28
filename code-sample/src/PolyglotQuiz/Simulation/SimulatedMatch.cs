using System;
using System.Linq;
using PolyglotQuiz.Content;
using PolyglotQuiz.Replication;

namespace PolyglotQuiz.Simulation
{
    /// <summary>A complete match between a host and a guest with random players and an unreliable connection.</summary>
    public sealed class SimulatedMatch
    {
        private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(50);
        private static readonly TimeSpan Interval = TimeSpan.FromSeconds(1);

        private readonly Random _random;
        private readonly QuestionBank _bank;

        public SimulatedMatch(int seed, QuestionBank bank, TimeSpan timePerQuestion, double loss)
        {
            _random = new Random(seed);
            _bank = bank;

            Guest = new Guest(Interval, answer => ToHost!.Send(answer));
            ToGuest = new UnreliableLine<Snapshot>(_random, loss, TimeSpan.FromSeconds(0.8), Guest.Receive);
            Host = new Host(bank.Questions.Select(question => question.Id).ToArray(), timePerQuestion, Interval, ToGuest.Send);
            ToHost = new UnreliableLine<Answer>(_random, loss, TimeSpan.FromSeconds(0.8), Host.Receive);
        }

        public Host Host { get; }

        public Guest Guest { get; }

        public UnreliableLine<Snapshot> ToGuest { get; }

        public UnreliableLine<Answer> ToHost { get; }

        /// <summary>Returns true when both sides know the end of the match, and false when the limit comes first.</summary>
        public bool Play(TimeSpan limit)
        {
            for (TimeSpan time = TimeSpan.Zero; time < limit; time += Frame)
            {
                if (Host.QuestionId is null && Guest.Rounds.Count == Host.Rounds.Count)
                {
                    return true;
                }

                Host.Tick(Frame);
                Guest.Tick(Frame);
                ToGuest.Tick(Frame);
                ToHost.Tick(Frame);
                Think(Host.QuestionId, Host.Choose);
                Think(Guest.QuestionId, Guest.Choose);
            }

            return false;
        }

        /// <summary>A player answers after five seconds on average, and correctly in about two of three cases.</summary>
        private void Think(string? questionId, Action<int> choose)
        {
            if (questionId is null || _random.NextDouble() > Frame / TimeSpan.FromSeconds(5))
            {
                return;
            }

            int right = _bank[questionId].RightChoice;
            choose(_random.NextDouble() < 0.5 ? right : _random.Next(3));
        }
    }
}
