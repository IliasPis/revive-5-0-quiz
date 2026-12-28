using System.Collections.Generic;
using NUnit.Framework;
using PolyglotQuiz.Content;

namespace PolyglotQuiz.Tests
{
    public class LanguageTests
    {
        [TestCase("el", "Ποιο μέταλλο είναι υγρό σε θερμοκρασία δωματίου;")]
        [TestCase("EL", "Ποιο μέταλλο είναι υγρό σε θερμοκρασία δωματίου;", Description = "Upper and lower case are equal")]
        [TestCase("fr-BE", "Quel métal est liquide à température ambiante ?", Description = "Belgian French reads French")]
        [TestCase("tr", "Which metal is liquid at room temperature?", Description = "English is the fallback")]
        public void Every_player_reads_the_closest_language(string language, string prompt)
        {
            var bank = new QuestionBank(SampleQuestions.All, fallbackLanguage: "en");

            Assert.That(bank.TextFor("metal", language).Prompt, Is.EqualTo(prompt));
        }

        [Test]
        public void The_exact_language_wins_over_the_general_one()
        {
            Question question = new Question("phone", "Everyday life", 0)
                .In("fr", "Combien coûtent soixante-dix cartes ?", "Explication", "A", "B")
                .In("fr-BE", "Combien coûtent septante cartes ?", "Explication", "A", "B");
            var bank = new QuestionBank(new[] { question }, fallbackLanguage: "fr");

            Assert.That(bank.TextFor("phone", "fr-BE").Prompt, Does.Contain("septante"));
            Assert.That(bank.TextFor("phone", "fr-CA").Prompt, Does.Contain("soixante-dix"));
        }

        [Test]
        public void Without_any_text_the_message_names_the_question()
        {
            Question question = new Question("phone", "Everyday life", 0).In("fr", "Prompt", "Explication", "A", "B");
            var bank = new QuestionBank(new[] { question }, fallbackLanguage: "en");

            KeyNotFoundException? error = Assert.Throws<KeyNotFoundException>(() => bank.TextFor("phone", "el"));
            Assert.That(error!.Message, Does.Contain("phone"));
        }
    }
}
