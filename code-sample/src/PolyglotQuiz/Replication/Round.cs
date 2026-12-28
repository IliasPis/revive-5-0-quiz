namespace PolyglotQuiz.Replication
{
    /// <summary>A question that both players have answered. Without an answer in time, the choice is null.</summary>
    public readonly struct Round
    {
        private readonly int? _host;
        private readonly int? _guest;

        public Round(string questionId, int? host, int? guest)
        {
            QuestionId = questionId;
            _host = host;
            _guest = guest;
        }

        public string QuestionId { get; }

        public int? ChoiceOf(Side side)
        {
            return side == Side.Host ? _host : _guest;
        }
    }
}
