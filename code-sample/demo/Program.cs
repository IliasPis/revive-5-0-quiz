using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using PolyglotQuiz.Content;
using PolyglotQuiz.Replication;
using PolyglotQuiz.Results;
using PolyglotQuiz.Simulation;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;

var bank = new QuestionBank(SampleQuestions.All, fallbackLanguage: "en");

Console.WriteLine("1. One question, two languages");
Show("Host (el)", bank.TextFor("river", "el"));
Show("Guest (fr-BE)", bank.TextFor("river", "fr-BE"));

Console.WriteLine();
Console.WriteLine("2. A match in which half of the messages are lost");
var match = new SimulatedMatch(seed: 4, bank, TimeSpan.FromSeconds(20), loss: 0.5);
match.Play(limit: TimeSpan.FromMinutes(10));
Console.WriteLine("   question   right   host   guest");

foreach (Round round in match.Guest.Rounds)
{
    Console.WriteLine($"   {round.QuestionId,-9}  {Name(bank[round.QuestionId].RightChoice),5}"
        + $"  {Name(round.ChoiceOf(Side.Host)),5}  {Name(round.ChoiceOf(Side.Guest)),6}");
}

Console.WriteLine($"   To the guest: {match.ToGuest.Sent} snapshots, {match.ToGuest.Lost} lost.");
Console.WriteLine($"   To the host:  {match.ToHost.Sent} answers, {match.ToHost.Lost} lost.");
Console.WriteLine($"   The rounds are the same on both sides: {match.Guest.Rounds.SequenceEqual(match.Host.Rounds)}");

Console.WriteLine();
Console.WriteLine("3. The report, worked out from the rounds on each side");
Print("Host", Report.For(Side.Host, match.Host.Rounds, bank));
Print("Guest", Report.For(Side.Guest, match.Guest.Rounds, bank));

Console.WriteLine();
Console.WriteLine("4. The content check with an incomplete question");
Question incomplete = new Question("bridge", "Buildings", rightChoice: 2)
    .In("en", "Which bridge is longer?", "The first one is longer.", "The first", "The second", "Both are equal")
    .In("el", "Ποια γέφυρα είναι μακρύτερη;", "Η πρώτη είναι μακρύτερη.", "Η πρώτη", "Η δεύτερη");

foreach (string problem in ContentCheck.FindProblems(new[] { incomplete }, "en", "el", "fr"))
{
    Console.WriteLine($"   {problem}");
}

static void Show(string player, QuestionText text)
{
    Console.WriteLine($"   {player,-13}  {text.Prompt}");
    IEnumerable<string> choices = text.Choices.Select((choice, index) => $"{Name(index)}. {choice}");
    Console.WriteLine($"   {string.Empty,-13}  {string.Join("   ", choices)}");
}

static void Print(string player, Report report)
{
    IEnumerable<string> topics = report.Topics.Select(topic => $"{topic.Topic} {topic.Right}/{topic.Asked}");
    Console.WriteLine($"   {player,-5}  {report.Points} points   {string.Join("   ", topics)}");
}

static string Name(int? choice)
{
    return choice is null ? "-" : ((char)('A' + choice.Value)).ToString();
}
