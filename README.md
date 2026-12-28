# Revive 5.0

**An online quiz on people skills in which each player has their own language, built with Unity and C#.** Two players take turns, each reading the questions in their own language, or one player plays against the computer. Every answer is followed by an explanation, and each of 23 skills has its own score. I designed and developed the game for Innovation Hive, as part of a European training project for human resources.

<p align="center">
  <picture>
    <source media="(prefers-reduced-motion: reduce)" srcset="docs/images/question.webp">
    <img src="docs/images/recording.webp" width="100%" alt="A question about fair access to mentoring. The selected answer turns green, an explanation follows and the next question opens">
  </picture>
</p>
<p align="center"><sub>One question, its answer and the explanation, recorded from the published game</sub></p>

**[Play the game on revive5-0game.eu](https://revive5-0game.eu/)**

[My contribution](#my-programming-contribution) · [Architecture](#architecture-the-language-belongs-to-the-player) · [Code sample in C#](#code-sample)

<table>
  <tr><th align="left" scope="row">Role</th><td>Game Developer, for Innovation Hive</td></tr>
  <tr><th align="left" scope="row">Period</th><td>November 2024 to March 2025</td></tr>
  <tr><th align="left" scope="row">Built with</th><td>Unity 2022.3, C#, Photon PUN, WebGL</td></tr>
  <tr><th align="left" scope="row">Languages</th><td>Dutch, English, French, Greek, Italian, Turkish</td></tr>
  <tr><th align="left" scope="row">Status</th><td>Completed, available in the browser</td></tr>
</table>

> [!NOTE]
> This repository is a case study with a separate [code sample in C#](code-sample). The source code of the game is not included, because the game was developed for Innovation Hive and the Unity project contains commercial packs that may not be passed on. The code in `code-sample` was written for this repository, is not part of the game and contains no code from it.

## The game

The questions describe practical situations at work: welcoming a new colleague, a conflict between two people, training, diversity in a team, motivation and the distribution of work. The player has one minute for each question, answers two in a row and then waits for the other side. A match between two people has twelve questions for each player, two from each situation. A game against the computer has up to twenty.

<p align="center">
  <img src="docs/images/turn.webp" width="49%" alt="Score screen: the player leads two to zero and it is the computer’s turn">
  <img src="docs/images/modes.webp" width="49%" alt="Mode selection with quick play, create lobby, join lobby and play against the computer">
</p>

## My programming contribution

| Part of the game | What I developed | Technical implementation |
|---|---|---|
| Online match | The two-player mode, with a code for each room and a quick match | Remote procedure calls (RPCs) of Photon PUN for the change of turn, the score and the end of the match. The state of the turn is repeated every five seconds |
| Languages in a match | A separate language for each player in the same game | The language is a custom property of the Photon player. The questions are organised by language and by situation |
| Computer as opponent | The single-player mode against the computer | A random pause of five to ten seconds before each answer |
| Results | The score for each skill and the results screen at the end | A dictionary with the points for each skill, which is sent together with the score |
| Languages and browser | The game in six languages and the version for the browser | Localised interface texts and a WebGL build |

The questions belong to the educational partners of REVIVE 5.0. Most of the interface graphics come from commercial packs.

## Architecture: the language belongs to the player

```mermaid
flowchart LR
    subgraph room["Photon room"]
        direction TB
        p1["Player 1<br>language: Greek"]
        p2["Player 2<br>language: French"]
    end
    p1 --> b1[("Questions<br>in Greek")]
    p2 --> b2[("Questions<br>in French")]
    b1 --> rules["The same rules:<br>six situations,<br>two questions from each,<br>points for 23 skills"]
    b2 --> rules
```

The partners of the project come from different countries, and two people who meet in a quick match may not share a language. For this reason I made the language a property of the player and not of the room.

Photon shares the properties of each player with the whole room, so both browsers know who reads which language. The questions are organised by language and then by situation. Each question carries its answers, the right answer, an explanation and the skill that it trains. When a turn begins, the browser of the current player opens the question in the language of that player.

The rules, the points and the timer do not depend on the language, so **both players play the same game**.

## Turns that correct themselves

```mermaid
sequenceDiagram
    participant A as Player 1 (Greek)
    participant P as Photon room
    participant B as Player 2 (French)
    A->>A: Open the question in Greek
    A->>P: Remaining time
    P->>B: Remaining time
    A->>A: Answer and explanation
    A->>P: Score, points for each skill
    P->>B: Score, points for each skill
    Note over A: Second question,<br>same steps
    A->>P: Change of turn
    P->>B: Change of turn
    B->>B: Open the question in French
    loop Every five seconds
        A->>P: Whose turn it is
        P->>B: Whose turn it is
    end
```

A change of turn is a single message. The state of the turn is also sent again every five seconds, so a browser with a different state corrects itself without any action by the player.

The timer follows the same idea. When a question opens, the remaining time is sent to the other browser. The browser of the second player compares it with its own countdown and adopts it if the two differ by more than 0.05 seconds. Smaller differences are ignored.

## Playing against the computer

The computer answers after a random pause of five to ten seconds. The single-player game therefore has a rhythm similar to a game between two people.

## A result for each skill

Every question belongs to one of 23 skills. The points for each skill travel together with the score, so at the end both players see their result for each skill next to the final score. It also shows which skills they can improve.

<p align="center">
  <img src="docs/images/explanation.webp" width="49%" alt="Panel that explains why the answer is correct">
  <img src="docs/images/languages.webp" width="49%" alt="Main menu with the language panel open: English, Greek, Turkish, Dutch, Italian and French">
</p>

## A decision and its cost

All the questions, in all six languages, are part of the game itself. A match needs no separate content server, and in return a corrected question needs a new version of the game.

## Code sample

[![Code sample](https://github.com/IliasPis/revive-5-0-quiz/actions/workflows/code-sample.yml/badge.svg)](https://github.com/IliasPis/revive-5-0-quiz/actions/workflows/code-sample.yml)

The folder [`code-sample`](code-sample) contains a small C# library for a quiz in which **two players read the same question in different languages**. One side owns the match and sends its complete state, so the next message corrects whatever was lost before it. The library has 26 tests, and three of them play 500 complete matches each, with up to 80% of the messages lost.

| Topic | Code | Tests |
|---|---|---|
| Texts in the closest language that is available | [`QuestionBank`](code-sample/src/PolyglotQuiz/Content/QuestionBank.cs) | [`LanguageTests`](code-sample/tests/PolyglotQuiz.Tests/LanguageTests.cs) |
| A check for missing translations and impossible answers | [`ContentCheck`](code-sample/src/PolyglotQuiz/Content/ContentCheck.cs) | [`ContentTests`](code-sample/tests/PolyglotQuiz.Tests/ContentTests.cs) |
| Snapshots of the whole state | [`Host`](code-sample/src/PolyglotQuiz/Replication/Host.cs), [`Guest`](code-sample/src/PolyglotQuiz/Replication/Guest.cs) | [`HostTests`](code-sample/tests/PolyglotQuiz.Tests/HostTests.cs), [`GuestTests`](code-sample/tests/PolyglotQuiz.Tests/GuestTests.cs) |
| A report for each topic | [`Report`](code-sample/src/PolyglotQuiz/Results/Report.cs) | [`ReportTests`](code-sample/tests/PolyglotQuiz.Tests/ReportTests.cs) |

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

The [documentation of the sample](code-sample/README.md) explains the structure, the decisions and the limits. The sample of [PRAISE](https://github.com/IliasPis/praise-online-quiz#code-sample) follows the opposite approach, in which only the moves travel.

## Credits and funding

- **Development of the game:** [Innovation Hive](https://innovationhive.eu/innohive-projects/revive-5-0/), as a partner in REVIVE 5.0
- **Educational content:** the partners of REVIVE 5.0, which are Work in SCOP (France), Innovation Hive (Greece), STANDO (Cyprus), NEFINIA (Netherlands) and ASES (Türkiye)
- **Interface graphics:** GUI Pro by Layer Lab
- **Localisation tool:** I2 Localization by Inter Illusion

REVIVE 5.0: Revolutionizing SMEs through Emotional Intelligence in the 5th Industrial Era, co-funded by the European Union (Erasmus+ 2023-1-FR01-KA220-VET-000152549).

Funded by the European Union. Views and opinions expressed are however those of the author(s) only and do not necessarily reflect those of the European Union or the European Education and Culture Executive Agency (EACEA). Neither the European Union nor EACEA can be held responsible for them.

Text © 2026 Ilias Pisanos. The game, its content, its graphics and the logos belong to their respective owners. The code sample has [its own licence](code-sample/LICENSE).
