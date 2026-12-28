using System.Collections.Generic;
using System.Linq;

namespace PolyglotQuiz.Content
{
    /// <summary>All questions of the game, found by their id.</summary>
    public sealed class QuestionBank
    {
        private readonly Dictionary<string, Question> _questions;
        private readonly string _fallbackLanguage;

        public QuestionBank(IEnumerable<Question> questions, string fallbackLanguage)
        {
            _questions = questions.ToDictionary(question => question.Id);
            _fallbackLanguage = fallbackLanguage;
        }

        public IReadOnlyCollection<Question> Questions => _questions.Values;

        public Question this[string id] => _questions[id];

        /// <summary>
        /// The text in the language of the player. If there is none, the search goes from the exact language to the
        /// general one and then to the fallback: "fr-BE", "fr", "en".
        /// </summary>
        public QuestionText TextFor(string id, string language)
        {
            Question question = _questions[id];

            foreach (string candidate in Candidates(language))
            {
                if (question.Texts.TryGetValue(candidate, out QuestionText? text))
                {
                    return text;
                }
            }

            throw new KeyNotFoundException($"Question {id} has no text in {language} or {_fallbackLanguage}.");
        }

        private IEnumerable<string> Candidates(string language)
        {
            yield return language;

            for (int end = language.LastIndexOf('-'); end > 0; end = language.LastIndexOf('-', end - 1))
            {
                yield return language.Substring(0, end);
            }

            yield return _fallbackLanguage;
        }
    }
}
