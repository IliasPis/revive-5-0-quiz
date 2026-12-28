using System;
using System.Collections.Generic;

namespace PolyglotQuiz.Replication
{
    /// <summary>
    /// The whole match at one moment. A snapshot needs no other snapshot to be understood, so it does not matter how
    /// many before it were lost. Scores are not included, because they follow from the rounds.
    /// </summary>
    public sealed class Snapshot
    {
        public Snapshot(
            int version, IReadOnlyList<Round> rounds, string? questionId, TimeSpan timeLeft, bool hasGuestAnswered)
        {
            Version = version;
            Rounds = rounds;
            QuestionId = questionId;
            TimeLeft = timeLeft;
            HasGuestAnswered = hasGuestAnswered;
        }

        /// <summary>Grows with every snapshot that the host sends.</summary>
        public int Version { get; }

        public IReadOnlyList<Round> Rounds { get; }

        /// <summary>The open question, or null after the last round.</summary>
        public string? QuestionId { get; }

        public TimeSpan TimeLeft { get; }

        public bool HasGuestAnswered { get; }
    }
}
