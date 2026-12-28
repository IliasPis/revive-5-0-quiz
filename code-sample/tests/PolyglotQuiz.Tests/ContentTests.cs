using System.Collections.Generic;
using NUnit.Framework;
using PolyglotQuiz.Content;

namespace PolyglotQuiz.Tests
{
    public class ContentTests
    {
        [Test]
        public void The_questions_are_complete_in_every_language()
        {
            Assert.That(ContentCheck.FindProblems(SampleQuestions.All, "en", "el", "fr"), Is.Empty);
        }

        [Test]
        public void A_missing_translation_is_found()
        {
            Question question = new Question("bridge", "Buildings", 0).In("en", "Prompt", "Explanation", "A", "B");

            Assert.That(Problems(question), Is.EqualTo(new[] { "bridge (el): no translation" }));
        }

        [Test]
        public void A_translation_with_a_missing_choice_is_found()
        {
            Question question = new Question("bridge", "Buildings", 0)
                .In("en", "Prompt", "Explanation", "A", "B", "C")
                .In("el", "Ερώτηση", "Εξήγηση", "Α", "Β");

            Assert.That(Problems(question), Is.EqualTo(new[]
            {
                "bridge: the languages have different numbers of choices",
            }));
        }

        [Test]
        public void Empty_and_repeated_texts_are_found()
        {
            Question question = new Question("bridge", "Buildings", 0)
                .In("en", "Prompt", " ", "A", "A")
                .In("el", "Ερώτηση", "Εξήγηση", "Α", "");

            Assert.That(Problems(question), Is.EqualTo(new[]
            {
                "bridge (en): the prompt or the explanation is empty",
                "bridge (en): two choices are the same",
                "bridge (el): a choice is empty",
            }));
        }

        [Test]
        public void A_right_choice_that_does_not_exist_is_found()
        {
            Question question = new Question("bridge", "Buildings", 2)
                .In("en", "Prompt", "Explanation", "A", "B")
                .In("el", "Ερώτηση", "Εξήγηση", "Α", "Β");

            Assert.That(Problems(question), Has.Count.EqualTo(2));
        }

        [Test]
        public void An_id_that_is_used_twice_is_found()
        {
            Question first = new Question("bridge", "Buildings", 0).In("en", "Prompt", "Explanation", "A", "B");
            Question second = new Question("bridge", "Buildings", 0).In("en", "Prompt", "Explanation", "A", "B");

            Assert.That(
                ContentCheck.FindProblems(new[] { first, second }, "en"),
                Is.EqualTo(new[] { "bridge: the id is used twice" }));
        }

        private static IReadOnlyList<string> Problems(Question question)
        {
            return ContentCheck.FindProblems(new[] { question }, "en", "el");
        }
    }
}
