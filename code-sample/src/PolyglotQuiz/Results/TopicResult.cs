namespace PolyglotQuiz.Results
{
    /// <summary>How well a player knows one topic.</summary>
    public readonly struct TopicResult
    {
        public TopicResult(string topic, int right, int asked)
        {
            Topic = topic;
            Right = right;
            Asked = asked;
        }

        public string Topic { get; }

        public int Right { get; }

        public int Asked { get; }

        public double Share => (double)Right / Asked;
    }
}
