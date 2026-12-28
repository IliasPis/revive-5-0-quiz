# Code sample: one quiz, a language for each player

A small C# library for a quiz between two players who read the same question in different languages, with its tests and a demo. One side is the host and owns the match. The guest receives complete snapshots of the state, so the next message corrects whatever was lost before it.

> [!NOTE]
> This code was written for this repository in December 2026. It is not part of REVIVE 5.0 and contains no code and no questions from the game. It is a general solution for problems that the game also has: several languages in one match, and two screens that have to agree.

## What it shows

| Topic | Code | Tests |
|---|---|---|
| Texts in the closest language, for example `fr-BE`, then `fr`, then `en` | [`QuestionBank`](src/PolyglotQuiz/Content/QuestionBank.cs) | [`LanguageTests`](tests/PolyglotQuiz.Tests/LanguageTests.cs) |
| A check that finds missing translations and impossible answers | [`ContentCheck`](src/PolyglotQuiz/Content/ContentCheck.cs) | [`ContentTests`](tests/PolyglotQuiz.Tests/ContentTests.cs) |
| Snapshots of the whole state, with a version | [`Host`](src/PolyglotQuiz/Replication/Host.cs), [`Guest`](src/PolyglotQuiz/Replication/Guest.cs) | [`HostTests`](tests/PolyglotQuiz.Tests/HostTests.cs), [`GuestTests`](tests/PolyglotQuiz.Tests/GuestTests.cs) |
| A report for each topic, worked out on both sides | [`Report`](src/PolyglotQuiz/Results/Report.cs) | [`ReportTests`](tests/PolyglotQuiz.Tests/ReportTests.cs) |
| 1,500 matches in which up to 80% of the messages are lost | [`Simulation`](src/PolyglotQuiz/Simulation) | [`UnreliableConnectionTests`](tests/PolyglotQuiz.Tests/UnreliableConnectionTests.cs) |

## How it works

```mermaid
sequenceDiagram
    participant H as Host, Greek
    participant G as Guest, French
    H->>G: Snapshot 1: question “river”, 20 seconds
    Note over H,G: Each side shows the question<br>in its own language
    G-xH: Answer for this round (lost)
    G->>H: Answer for this round, again
    H->>G: Snapshot 2: the answer has arrived
    H-xG: Snapshot 3: both have answered (lost)
    H->>G: Snapshot 4: both have answered, next question
```

1. **The question has an id, and the texts belong to it.** Only the id travels. The number of the right choice is the same in every language, so the answers can be compared.
2. **A snapshot needs no history.** It contains the rounds so far, the open question and the remaining time. The host sends one after every change and one per second. The guest adopts the newest version and ignores older ones that arrive late.
3. **An answer names its round.** The guest repeats it until a snapshot confirms it. The host recognises an answer that arrives twice or after the end of the round.
4. **Everything else is worked out.** Points and reports follow from the rounds, so both sides show the same result without sending it.

## Decisions

- **States instead of moves.** A snapshot is larger than a single move, but the host does not have to remember what has arrived, and a guest who was away for a moment needs only one message. The sample in [praise-online-quiz](https://github.com/IliasPis/praise-online-quiz/tree/main/code-sample) shows the opposite approach, in which only moves travel.
- **A clock with tolerance.** The guest counts down on its own and corrects its clock only if the difference is larger than 250 milliseconds. Smaller differences come from the network, and correcting them would make the clock jump.
- **Content is tested like code.** The questions of a real project come from several authors and translators. The check runs as a test, so a missing translation stops the build and not a match.
- **Limits.** The host has an advantage, because its own answers need no network. It also knows the right answers, as does the guest. A competition would need a neutral server.

## Run it

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

You need the .NET SDK, version 10 or newer. The library has no dependencies and no reference to an engine. It targets .NET Standard 2.1 and C# 9, which are the versions that Unity 2022.3 supports.

<details>
<summary>Output of the demo</summary>

```text
1. One question, two languages
   Host (el)      Ποιος ποταμός διασχίζει τη Βιέννη, τη Βουδαπέστη και το Βελιγράδι;
                  A. Ο Ρήνος   B. Ο Έλβας   C. Ο Δούναβης
   Guest (fr-BE)  Quel fleuve traverse Vienne, Budapest et Belgrade ?
                  A. Le Rhin   B. L’Elbe   C. Le Danube

2. A match in which half of the messages are lost
   question   right   host   guest
   sunlight       B      B       B
   river          C      C       C
   water          A      A       A
   planet         A      C       A
   island         B      C       C
   metal          C      A       A
   To the guest: 54 snapshots, 27 lost.
   To the host:  26 answers, 15 lost.
   The rounds are the same on both sides: True

3. The report, worked out from the rounds on each side
   Host   3 points   Astronomy 1/2   Chemistry 1/2   Geography 1/2
   Guest  4 points   Chemistry 1/2   Geography 1/2   Astronomy 2/2

4. The content check with an incomplete question
   bridge (el): the right choice does not exist
   bridge (fr): no translation
   bridge: the languages have different numbers of choices
```

</details>
