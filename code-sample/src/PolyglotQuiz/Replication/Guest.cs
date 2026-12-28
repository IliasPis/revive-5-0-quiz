using System;
using System.Collections.Generic;

namespace PolyglotQuiz.Replication
{
    /// <summary>
    /// Follows the host. The guest adopts every snapshot that is newer than its own and counts down by itself in
    /// between, so the clock on the screen runs smoothly.
    /// </summary>
    public sealed class Guest
    {
        /// <summary>A smaller difference between the two clocks is normal and is not corrected.</summary>
        public static readonly TimeSpan Tolerance = TimeSpan.FromMilliseconds(250);

        private readonly TimeSpan _interval;
        private readonly Action<Answer> _send;
        private Answer? _unconfirmed;
        private TimeSpan _sinceAnswer;
        private int _version;

        public Guest(TimeSpan interval, Action<Answer> send)
        {
            _interval = interval;
            _send = send;
        }

        public IReadOnlyList<Round> Rounds { get; private set; } = Array.Empty<Round>();

        /// <summary>Null before the first snapshot and after the last round.</summary>
        public string? QuestionId { get; private set; }

        public TimeSpan TimeLeft { get; private set; }

        public bool HasAnswered { get; private set; }

        public void Choose(int choice)
        {
            if (QuestionId is null || HasAnswered)
            {
                return;
            }

            HasAnswered = true;
            _unconfirmed = new Answer(Rounds.Count, choice);
            SendAnswer();
        }

        public void Receive(Snapshot snapshot)
        {
            // A snapshot that was overtaken by a newer one would turn the match back.
            if (snapshot.Version <= _version)
            {
                return;
            }

            bool isNewRound = snapshot.Rounds.Count > Rounds.Count || _version == 0;
            _version = snapshot.Version;
            Rounds = snapshot.Rounds;
            QuestionId = snapshot.QuestionId;

            if (isNewRound)
            {
                HasAnswered = false;
            }

            if (isNewRound || snapshot.HasGuestAnswered)
            {
                _unconfirmed = null;
            }

            if (isNewRound || (TimeLeft - snapshot.TimeLeft).Duration() > Tolerance)
            {
                TimeLeft = snapshot.TimeLeft;
            }
        }

        public void Tick(TimeSpan elapsed)
        {
            // At zero the guest waits. Only the host decides that the time is over.
            TimeLeft = TimeLeft > elapsed ? TimeLeft - elapsed : TimeSpan.Zero;
            _sinceAnswer += elapsed;

            if (_unconfirmed.HasValue && _sinceAnswer >= _interval)
            {
                SendAnswer();
            }
        }

        private void SendAnswer()
        {
            _sinceAnswer = TimeSpan.Zero;
            _send(_unconfirmed!.Value);
        }
    }
}
