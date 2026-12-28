namespace PolyglotQuiz.Replication
{
    /// <summary>
    /// The only message of the guest. It names the round, so the host can recognise an answer that arrives twice or
    /// too late.
    /// </summary>
    public readonly struct Answer
    {
        public Answer(int round, int choice)
        {
            Round = round;
            Choice = choice;
        }

        public int Round { get; }

        public int Choice { get; }
    }
}
