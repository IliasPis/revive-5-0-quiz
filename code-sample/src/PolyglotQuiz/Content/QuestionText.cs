using System.Collections.Generic;

namespace PolyglotQuiz.Content
{
    /// <summary>Everything that a player reads for one question, in one language.</summary>
    public sealed class QuestionText
    {
        public QuestionText(string prompt, IReadOnlyList<string> choices, string explanation)
        {
            Prompt = prompt;
            Choices = choices;
            Explanation = explanation;
        }

        public string Prompt { get; }

        public IReadOnlyList<string> Choices { get; }

        public string Explanation { get; }
    }
}
