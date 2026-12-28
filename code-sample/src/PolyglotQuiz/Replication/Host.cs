using System;
using System.Collections.Generic;

namespace PolyglotQuiz.Replication
{
    /// <summary>
    /// Owns the match. After every change, and once per interval, the host sends the whole state. It never repeats a
    /// lost message, because the next one contains the same information.
    /// </summary>
    public sealed class Host
    {
        private readonly IReadOnlyList<string> _questionIds;
        private readonly TimeSpan _timePerQuestion;
        private readonly TimeSpan _interval;
        private readonly Action<Snapshot> _send;
        private readonly List<Round> _rounds = new List<Round>();
        private int? _hostChoice;
        private int? _guestChoice;
        private int _version;
        private TimeSpan _sinceSnapshot;

        public Host(
            IReadOnlyList<string> questionIds, TimeSpan timePerQuestion, TimeSpan interval, Action<Snapshot> send)
        {
            _questionIds = questionIds;
            _timePerQuestion = timePerQuestion;
            _interval = interval;
            _sinceSnapshot = interval;
            _send = send;
            TimeLeft = timePerQuestion;
        }

        public IReadOnlyList<Round> Rounds => _rounds;

        public string? QuestionId => _rounds.Count < _questionIds.Count ? _questionIds[_rounds.Count] : null;

        public TimeSpan TimeLeft { get; private set; }

        public void Choose(int choice)
        {
            if (QuestionId is null || _hostChoice.HasValue)
            {
                return;
            }

            _hostChoice = choice;
            CloseRoundIfComplete();
        }

        public void Receive(Answer answer)
        {
            // The guest repeats its answer, so the same one can arrive again during the round or after it.
            if (QuestionId is null || answer.Round != _rounds.Count || _guestChoice.HasValue)
            {
                return;
            }

            _guestChoice = answer.Choice;

            // Either way the guest receives a snapshot, which confirms the answer.
            if (!CloseRoundIfComplete())
            {
                SendSnapshot();
            }
        }

        public void Tick(TimeSpan elapsed)
        {
            _sinceSnapshot += elapsed;

            if (QuestionId is not null)
            {
                TimeLeft -= elapsed;

                if (TimeLeft <= TimeSpan.Zero)
                {
                    CloseRound();
                }
            }

            if (_sinceSnapshot >= _interval)
            {
                SendSnapshot();
            }
        }

        private bool CloseRoundIfComplete()
        {
            if (!_hostChoice.HasValue || !_guestChoice.HasValue)
            {
                return false;
            }

            CloseRound();
            return true;
        }

        private void CloseRound()
        {
            _rounds.Add(new Round(QuestionId!, _hostChoice, _guestChoice));
            _hostChoice = null;
            _guestChoice = null;
            TimeLeft = QuestionId is null ? TimeSpan.Zero : _timePerQuestion;
            SendSnapshot();
        }

        private void SendSnapshot()
        {
            _sinceSnapshot = TimeSpan.Zero;
            _version++;
            _send(new Snapshot(_version, _rounds.ToArray(), QuestionId, TimeLeft, _guestChoice.HasValue));
        }
    }
}
