using System;
using System.Collections.Generic;

namespace PolyglotQuiz.Content
{
    /// <summary>
    /// A question without a language of its own. The number of the right choice is the same in every translation, so
    /// two players can answer the same question in different languages.
    /// </summary>
    public sealed class Question
    {
        private readonly Dictionary<string, QuestionText> _texts =
            new Dictionary<string, QuestionText>(StringComparer.OrdinalIgnoreCase);

        public Question(string id, string topic, int rightChoice)
        {
            Id = id;
            Topic = topic;
            RightChoice = rightChoice;
        }

        public string Id { get; }

        public string Topic { get; }

        public int RightChoice { get; }

        /// <summary>The texts by language code, such as "el" or "fr-BE".</summary>
        public IReadOnlyDictionary<string, QuestionText> Texts => _texts;

        public Question In(string language, string prompt, string explanation, params string[] choices)
        {
            _texts.Add(language, new QuestionText(prompt, choices, explanation));
            return this;
        }
    }
}
