using System.Collections.Generic;
using System.Linq;

namespace PolyglotQuiz.Content
{
    /// <summary>
    /// Finds mistakes in the questions before a player does. It runs in a test, so a translation with a missing answer
    /// stops the build and not a match.
    /// </summary>
    public static class ContentCheck
    {
        public static IReadOnlyList<string> FindProblems(IEnumerable<Question> questions, params string[] languages)
        {
            var problems = new List<string>();
            var ids = new HashSet<string>();

            foreach (Question question in questions)
            {
                if (!ids.Add(question.Id))
                {
                    problems.Add($"{question.Id}: the id is used twice");
                }

                foreach (string language in languages)
                {
                    problems.AddRange(question.Texts.TryGetValue(language, out QuestionText? text)
                        ? ProblemsOf(question, text).Select(problem => $"{question.Id} ({language}): {problem}")
                        : new[] { $"{question.Id} ({language}): no translation" });
                }

                if (question.Texts.Values.Select(text => text.Choices.Count).Distinct().Count() > 1)
                {
                    problems.Add($"{question.Id}: the languages have different numbers of choices");
                }
            }

            return problems;
        }

        private static IEnumerable<string> ProblemsOf(Question question, QuestionText text)
        {
            if (string.IsNullOrWhiteSpace(text.Prompt) || string.IsNullOrWhiteSpace(text.Explanation))
            {
                yield return "the prompt or the explanation is empty";
            }

            if (text.Choices.Any(string.IsNullOrWhiteSpace))
            {
                yield return "a choice is empty";
            }

            if (text.Choices.Distinct().Count() < text.Choices.Count)
            {
                yield return "two choices are the same";
            }

            if (question.RightChoice < 0 || question.RightChoice >= text.Choices.Count)
            {
                yield return "the right choice does not exist";
            }
        }
    }
}
