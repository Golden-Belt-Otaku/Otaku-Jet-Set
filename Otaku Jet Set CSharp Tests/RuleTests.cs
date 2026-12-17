using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OtakuJetSet.Game;

namespace OtakuJetSet.Tests
{
    internal static class RuleTests
    {
        // ---- Helpers ----

        private static void True(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static void Same<T>(T expected, T actual, string message)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new Exception(message + ": expected " + expected + ", got " + actual);
        }

        private static Question Q(int correct = 0, int choices = 4)
        {
            return new Question("Topic", "Question", Enumerable.Range(0, choices).Select(i => "Choice " + i).ToList(), correct, "Clue");
        }

        private static IList<Question> Many(int count, int choices = 4)
        {
            return Enumerable.Range(0, count).Select(i => Q(0, choices)).ToList();
        }

        private static List<Contestant> Five(int champion = -1)
        {
            return Enumerable.Range(0, 5).Select(i => new Contestant("P" + (i + 1), i + 1, 0, i == champion)).ToList();
        }

        private static InTheRedRound Round(FakeTime time, List<Contestant> people, int number = 1, bool lockValue = true)
        {
            return new InTheRedRound(number, people, Many(15), null, time, lockValue);
        }

        private static void Ask(InTheRedRound round, bool correct, Contestant passTo = null)
        {
            True(round.Announce(), "announce");
            True(passTo == null ? round.PlayQuestion() : round.PassTo(passTo), "decide");
            True(round.Answer(correct ? 0 : 1), "answer");
        }

        private static GrandFinal Final(FakeTime time, int minutes, out Contestant upper, out Contestant lower)
        {
            upper = new Contestant("Upper", 1);
            lower = new Contestant("Lower", 2);
            var topics = Enumerable.Range(1, 9).Select(n => new FinalTopic(n, Many(3))).ToList();
            var final = new GrandFinal(upper, lower, topics, new[] { 4, 2, 1, 8, 6, 5, 7, 3, 9 },
                new[] { Language.Japanese, Language.Third, Language.English }, minutes, time);
            True(final.ChooseFirst(upper), "choose first");
            return final;
        }

        private static void FinalTurn(GrandFinal final, bool correct, bool goodGuess = true)
        {
            True(final.NextClue(TimeSpan.FromMinutes(12)), "clue");
            int wrong = Enumerable.Range(1, 9).First(n => n != final.Topic.Number && !final.IsOpened(n));
            True(final.Guess(goodGuess || final.TopicsPlayed == 9 ? final.Topic.Number : wrong), "guess");
            True(final.ChooseLanguage(QuestionSet.AllLanguages.First(final.CanChoose)), "language");
            True(final.Answer(correct ? 0 : 1), "answer");
        }

        private static string TempFolder()
        {
            string folder = Path.Combine(Path.GetTempPath(), "OtakuJetSetTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            return folder;
        }

        private static QuestionSet LoadedQuestions()
        {
            string folder = TempFolder();
            try
            {
                Samples.Write(folder);
                var set = new QuestionSet();
                ImportReport report = set.Import(Directory.GetFiles(folder));
                Same(0, report.Problems.Count, "sample problems: " + string.Join("; ", report.Problems));
                return set;
            }
            finally { Directory.Delete(folder, true); }
        }

        // ---- In the Red ----

        public static void Values_match_the_rules_and_change_every_30_seconds()
        {
            int[][] expected = { new[] { 250, 500, 750 }, new[] { 500, 1000, 1500 }, new[] { 1000, 2000, 3000 } };
            for (int round = 1; round <= 3; round++)
                for (int step = 0; step < 3; step++)
                {
                    Same(expected[round - 1][step], Rules.QuestionValue(round, TimeSpan.FromSeconds(step * 30)), "start of step");
                    Same(expected[round - 1][step], Rules.QuestionValue(round, TimeSpan.FromSeconds(step * 30 + 29.9)), "end of step");
                }
            Same(750, Rules.QuestionValue(1, TimeSpan.FromSeconds(90)), "at zero");
        }

        public static void Red_correct_play_earns_money_and_nobody_goes_red()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            Ask(round, true);
            Same(250, p[0].Money, "money");
            Same(null, round.InTheRed, "red");
            Same(p[1], round.NextController, "next");
        }

        public static void Red_incorrect_play_puts_the_contestant_in_the_red_and_they_are_skipped()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            Ask(round, false);
            Same(p[0], round.InTheRed, "red");
            for (int i = 1; i < 5; i++) Ask(round, true);
            Same(p[1], round.NextController, "podium 1 is skipped");
        }

        public static void Red_pass_to_a_correct_opponent_puts_the_passer_in_the_red()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            Ask(round, true, p[3]);
            Same(p[0], round.InTheRed, "passer is red");
            Same(250, p[3].Money, "opponent is paid");
            Same(0, p[0].Money, "passer is not");
            Same(p[1], round.NextController, "order follows the passer, not the answerer");
        }

        public static void Red_pass_to_an_incorrect_opponent_puts_the_opponent_in_the_red()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            Ask(round, false, p[3]);
            Same(p[3], round.InTheRed, "red");
        }

        public static void Red_contestant_can_be_passed_to_and_escapes_when_correct()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            Ask(round, false);
            Ask(round, true, p[0]);
            Same(p[1], round.InTheRed, "only the passer is red now");
            Same(250, p[0].Money, "paid");
            False(round.PassTo(p[2]), "no pass between questions");
        }

        private static void False(bool condition, string message) { True(!condition, message); }

        public static void Red_no_decision_in_5_seconds_means_play()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            round.Announce();
            time.Add(4.9); round.Update();
            Same(RedState.Deciding, round.State, "still deciding");
            time.Add(0.2);
            False(round.PassTo(p[1]), "late pass");
            Same(RedState.Reading, round.State, "reading");
            True(round.ForcedToPlay && round.Answerer == p[0], "forced");
        }

        public static void Red_answer_time_starts_after_reading_and_is_5_seconds()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            round.Announce(); round.PlayQuestion();
            time.Add(20); round.Update();
            Same(RedState.Reading, round.State, "reading is not timed");
            round.FinishedReading();
            time.Add(4.9); round.Update();
            Same(RedState.Answering, round.State, "not yet");
            time.Add(0.2);
            False(round.Answer(0), "late answer");
            True(round.TimedOut && round.InTheRed == p[0] && p[0].Money == 0, "timed out");
        }

        public static void Red_started_question_is_finished_after_time_runs_out()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            Ask(round, true);
            time.Add(89.5);
            True(round.Announce(), "announced just in time");
            time.Add(3);
            True(round.PlayQuestion(), "decision after the bell");
            True(round.Answer(0), "answer after the bell");
            Same(750, p[1].Money, "money");
            Same(RedState.Over, round.State, "over");
        }

        public static void Red_no_new_question_after_time_runs_out()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            Ask(round, true);
            time.Add(90);
            False(round.Announce(), "too late");
            Same(RedState.Over, round.State, "over");
            Same(1, round.QuestionsAsked, "asked");
        }

        public static void Red_ends_after_15_questions()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            for (int i = 0; i < 15; i++) { Same(RedState.Ready == round.State || RedState.Revealed == round.State, true, "open"); Ask(round, true); }
            Same(RedState.Over, round.State, "over");
        }

        public static void Red_value_locks_when_announced_unless_the_host_chooses_otherwise()
        {
            foreach (bool locked in new[] { true, false })
            {
                var time = new FakeTime(); var p = Five(); var round = Round(time, p, 1, locked);
                Ask(round, true);
                time.Add(28); round.Announce(); round.PlayQuestion();
                time.Add(4); round.Answer(0);
                Same(locked ? 250 : 500, p[1].Money, "locked " + locked);
            }
        }

        public static void Red_undo_restores_money_red_and_the_pass()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            Ask(round, false);
            Ask(round, true, p[2]);
            True(round.Undo(), "undo ruling");
            Same(0, p[2].Money, "money back"); Same(p[0], round.InTheRed, "red back"); Same(RedState.Reading, round.State, "reading");
            True(round.Undo(), "undo pass");
            time.Add(60); round.Update();
            Same(RedState.Deciding, round.State, "no clock runs after an undo");
            True(round.PassTo(p[3]), "new pass"); True(round.Answer(1), "new answer");
            Same(p[3], round.InTheRed, "new red");
        }

        public static void Red_undo_can_accept_an_answer_that_was_clicked_late()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p);
            round.Announce(); round.PlayQuestion(); round.FinishedReading();
            time.Add(6); round.Update();
            True(round.TimedOut, "timed out");
            round.Undo(); True(round.Answer(0), "accepted");
            True(p[0].Money == 250 && round.InTheRed == null, "corrected");
        }

        // ---- Whole show ----

        private static GameSession NewSession(FakeTime time, int minutes = 60, int champion = -1, QuestionSet questions = null)
        {
            return new GameSession(new ShowSetup
            {
                Contestants = Five(champion), Questions = questions ?? LoadedQuestions(), ShowMinutes = minutes
            }, time);
        }

        private static void PlayRound(GameSession session, Contestant loser)
        {
            InTheRedRound round = session.Red;
            round.Announce(); round.PlayQuestion(); round.Answer(round.Question.CorrectIndex);
            round.OverrideInTheRed(loser);
            // Let the round clock run out between questions.
            Clock.Add(91);
            session.Update();
            Same(RedState.Over, round.State, "round over");
            True(session.FinishRound(), "finish round");
        }

        private static FakeTime Clock;

        private static GameSession ToUpperOrder(int champion, int out1, int out2, int red3, int minutes = 60)
        {
            Clock = new FakeTime();
            GameSession session = NewSession(Clock, minutes, champion);
            session.StartFirstRound();
            PlayRound(session, session.Contestants[out1]);
            PlayRound(session, session.Contestants[out2]);
            PlayRound(session, session.Contestants[red3]);
            Same(ShowPhase.UpperBracketOrder, session.Phase, "phase");
            return session;
        }

        private static void WinBracket(GameSession session, Contestant winner)
        {
            BracketFinal match = session.Bracket;
            while (match.Winner == null)
            {
                True(match.NextQuestion(), "next question");
                match.PlayQuestion();
                bool correct = match.Controller == winner;
                match.Answer(correct ? match.Question.CorrectIndex : 1 - match.Question.CorrectIndex);
            }
            Same(winner, match.Winner, "bracket winner");
            True(session.FinishBracket(), "finish bracket");
        }

        public static void Rounds_1_and_2_eliminate_and_round_3_sends_to_the_lower_bracket()
        {
            GameSession s = ToUpperOrder(-1, 0, 1, 2);
            Same(1, s.Contestants[0].EliminatedInRound, "out 1");
            Same(2, s.Contestants[1].EliminatedInRound, "out 2");
            Same(s.Contestants[2], s.RedInRoundThree, "red 3");
            True(s.Contestants[2].IsActive, "round 3 is safe");
            True(s.UpperBracketPlayers.SequenceEqual(new[] { s.Contestants[3], s.Contestants[4] }), "upper players");
        }

        public static void Round_cannot_finish_while_nobody_is_in_the_red()
        {
            Clock = new FakeTime();
            GameSession s = NewSession(Clock);
            s.StartFirstRound();
            s.Red.Announce(); s.Red.PlayQuestion(); s.Red.Answer(s.Red.Question.CorrectIndex);
            Clock.Add(91); s.Update();
            False(s.FinishRound(), "nobody in the red");
            Same(5, new ShowDirector(s).CurrentStep().Options.Count, "host is asked to choose");
            s.Red.OverrideInTheRed(s.Contestants[4]);
            True(s.FinishRound(), "finish");
        }

        public static void Upper_bracket_order_follows_money_then_challenger_then_coin_toss()
        {
            GameSession s = ToUpperOrder(3, 0, 1, 2);
            Contestant champion = s.Contestants[3], challenger = s.Contestants[4];
            s.OverrideMoney(champion, 500); s.OverrideMoney(challenger, 10000);
            Same(challenger, s.UpperBracketFirst, "most money, compared as numbers");
            s.OverrideMoney(champion, 10000);
            Same(challenger, s.UpperBracketFirst, "tie: challenger before champion");

            s = ToUpperOrder(-1, 0, 1, 2);
            s.OverrideMoney(s.Contestants[3], 100); s.OverrideMoney(s.Contestants[4], 100);
            Same(null, s.UpperBracketFirst, "tie: coin toss");
            False(s.StartUpperBracket(), "needs the toss");
            False(s.StartUpperBracket(s.Contestants[2]), "only a player in the match");
            True(s.StartUpperBracket(s.Contestants[4]), "toss winner starts");
            Same(s.Contestants[4], s.Bracket.NextController, "goes first");
        }

        public static void Bracket_scoring_passing_alternating_and_10_seconds()
        {
            var time = new FakeTime(); var p = Five();
            var match = new BracketFinal(true, p[0], p[1], Many(7, 2), time);
            match.NextQuestion(); match.PlayQuestion(); match.Answer(0);
            Same(1, match.ScoreOf(p[0]), "correct play scores");
            match.NextQuestion(); Same(p[1], match.Controller, "alternates");
            match.PassQuestion(); Same(p[0], match.Answerer, "passed"); match.Answer(1);
            Same(1, match.ScoreOf(p[1]), "a miss gives the opponent the point");
            match.NextQuestion(); Same(p[0], match.Controller, "alternates after a pass");
            time.Add(100); match.Update(); Same(BracketState.Deciding, match.State, "no limit on play or pass");
            match.PlayQuestion(); match.FinishedReading();
            time.Add(9.9); match.Update(); Same(BracketState.Answering, match.State, "still time");
            time.Add(0.2); match.Update(); Same(2, match.ScoreOf(p[1]), "timeout counts as a miss");
        }

        public static void Bracket_first_to_4_wins_and_override_can_reopen()
        {
            var p = Five(); var match = new BracketFinal(false, p[0], p[1], Many(7, 2), new FakeTime());
            for (int i = 0; i < 7 && match.Winner == null; i++)
            {
                match.NextQuestion(); match.PlayQuestion(); match.Answer(match.Controller == p[0] ? 0 : 1);
            }
            Same(p[0], match.Winner, "winner"); Same(4, match.QuestionsAsked, "asked");
            True(match.Undo(), "undo the winning point"); Same(null, match.Winner, "reopened"); Same(3, match.ScoreOf(p[0]), "score");
            match.Answer(1); Same(p[0], match.Winner, "won again");
            True(match.OverrideScores(2, 2), "override"); Same(null, match.Winner, "override reopens"); True(match.NextQuestion(), "goes on");
            True(match.OverrideScores(2, 4), "override"); Same(p[1], match.Winner, "override ends");
            False(match.OverrideScores(4, 4), "two winners"); False(match.OverrideScores(5, 0), "too high");
        }

        public static void Upper_loser_goes_first_in_the_lower_bracket_final()
        {
            GameSession s = ToUpperOrder(-1, 0, 1, 2);
            s.StartUpperBracket(s.Contestants[3]);
            WinBracket(s, s.Contestants[4]);
            Same(ShowPhase.LowerBracket, s.Phase, "phase");
            Same(s.Contestants[3], s.Bracket.NextController, "upper loser first");
            Same(s.Contestants[2], s.Bracket.Players[1], "against the red of round 3");
        }

        public static void Order_is_chosen_by_an_early_eliminated_champion_else_by_the_lower_loser()
        {
            foreach (int champion in new[] { 1, 2, -1 })
            {
                GameSession s = ToUpperOrder(champion, 0, 1, 2);
                s.StartUpperBracket(s.Contestants[3]);
                WinBracket(s, s.Contestants[4]);
                WinBracket(s, s.Contestants[3]);
                Same(champion == 1 ? s.Contestants[1] : s.Contestants[2], s.OrderChooser, "chooser with champion " + champion);
            }
        }

        // ---- Grand Final ----

        public static void Final_guess_decides_who_chooses_the_language()
        {
            Contestant upper, lower; var time = new FakeTime(); GrandFinal final = Final(time, 60, out upper, out lower);
            final.NextClue(TimeSpan.FromMinutes(12));
            Same(4, final.Topic.Number, "first number in the order");
            final.Guess(4); Same(upper, final.LanguageChooser, "correct guess"); Same(upper, final.Controller, "answers");
            final.ChooseLanguage(Language.English); final.Answer(0);
            final.NextClue(TimeSpan.Zero); Same(lower, final.Controller, "alternates");
            False(final.Guess(4), "an opened number cannot be picked");
            final.Guess(9); Same(upper, final.LanguageChooser, "missed guess"); Same(lower, final.Controller, "still answers");
            True(final.IsOpened(2) && !final.IsOpened(9), "the right box opens");
            final.ChooseLanguage(Language.Third); final.Answer(1);
            Same(2, final.ScoreOf(upper), "miss scores for the opponent");
        }

        public static void Final_guess_has_5_seconds_and_answer_15()
        {
            Contestant upper, lower; var time = new FakeTime(); GrandFinal final = Final(time, 60, out upper, out lower);
            final.NextClue(TimeSpan.FromMinutes(12)); time.Add(30); final.Update();
            Same(FinalState.ReadingClue, final.State, "reading is not timed");
            final.FinishedReading(); time.Add(5); False(final.Guess(4), "late");
            Same(lower, final.LanguageChooser, "timeout is a miss");
            final.ChooseLanguage(Language.English); final.FinishedReading();
            time.Add(14.9); final.Update(); Same(FinalState.Answering, final.State, "still time");
            time.Add(0.2); final.Update(); Same(1, final.ScoreOf(lower), "timeout gives a point");
        }

        public static void Final_each_language_at_most_three_times()
        {
            Contestant upper, lower; GrandFinal final = Final(new FakeTime(), 60, out upper, out lower);
            for (int i = 0; i < 4; i++) FinalTurn(final, true);
            Same(3, final.UsesOf(Language.English), "english"); Same(1, final.UsesOf(Language.Japanese), "japanese");
            final.NextClue(TimeSpan.Zero); final.Guess(final.Topic.Number);
            False(final.ChooseLanguage(Language.English), "used up");
        }

        public static void Final_first_to_five_and_first_to_three()
        {
            foreach (int m in new[] { 55, 59, 60 }) Same(5, Rules.FinalPointsToWin(m), m.ToString());
            foreach (int m in new[] { 45, 54 }) Same(3, Rules.FinalPointsToWin(m), m.ToString());
            foreach (int minutes in new[] { 60, 55, 54, 50 })
            {
                Contestant upper, lower; GrandFinal final = Final(new FakeTime(), minutes, out upper, out lower);
                while (final.Winner == null) FinalTurn(final, final.TopicsPlayed % 2 == 0);
                Same(upper, final.Winner, "winner"); Same(final.PointsToWin, final.ScoreOf(upper), "points");
                Same(final.PointsToWin, final.TopicsPlayed, "topics");
            }
        }

        public static void Final_4_4_is_sudden_death_in_the_last_language()
        {
            Contestant upper, lower; GrandFinal final = Final(new FakeTime(), 60, out upper, out lower);
            for (int i = 0; i < 8; i++) FinalTurn(final, true);
            Same(FinalState.ChoosingSuddenDeathPlayer, final.State, "sudden death");
            Same(Language.Third, final.SuddenDeathLanguage, "the only language with a use left");
            False(final.NextClue(TimeSpan.Zero), "no normal question");
            True(final.ChooseSuddenDeathPlayer(lower), "choose"); Same(9, final.Topic.Number, "ninth topic");
            final.Answer(1); Same(upper, final.Winner, "a miss wins it for the opponent");
            True(final.Undo() && final.Undo(), "both can be taken back");
            True(final.ChooseSuddenDeathPlayer(upper), "other player"); final.Answer(0); Same(upper, final.Winner, "correct wins");
        }

        public static void Final_whistle_leader_wins_and_question_in_play_is_finished()
        {
            Contestant upper, lower; var time = new FakeTime(); GrandFinal final = Final(time, 60, out upper, out lower);
            int whistles = 0; final.Cue += c => { if (c == SoundCue.SteamWhistle) whistles++; };
            FinalTurn(final, true);
            final.NextClue(TimeSpan.Zero);
            time.Add(12 * 60); final.Update(); final.Update();
            Same(1, whistles, "one whistle"); Same(FinalState.ReadingClue, final.State, "question in play goes on");
            final.Guess(final.Topic.Number); final.ChooseLanguage(Language.Japanese); final.Answer(1);
            Same(upper, final.Winner, "leader wins 2-0");

            time = new FakeTime(); final = Final(time, 60, out upper, out lower);
            FinalTurn(final, true); time.Add(12 * 60); final.Update();
            Same(upper, final.Winner, "between questions the leader wins at once");
        }

        public static void Final_tie_at_the_whistle_uses_the_language_priority()
        {
            Contestant upper, lower; var time = new FakeTime(); GrandFinal final = Final(time, 60, out upper, out lower);
            FinalTurn(final, true); FinalTurn(final, true);
            time.Add(12 * 60); False(final.NextClue(TimeSpan.Zero), "no more questions");
            Same(FinalState.ChoosingSuddenDeathPlayer, final.State, "sudden death");
            final.ChooseSuddenDeathPlayer(lower);
            Same(Language.Japanese, final.QuestionLanguage.Value, "first in the priority");
            final.Answer(0); Same(lower, final.Winner, "winner 2-1");
        }

        public static void Short_final_needs_all_languages_first_unless_a_guess_is_missed()
        {
            Contestant upper, lower; GrandFinal final = Final(new FakeTime(), 50, out upper, out lower);
            FinalTurn(final, true);
            final.NextClue(TimeSpan.Zero); final.Guess(final.Topic.Number);
            False(final.CanChoose(Language.English), "already used");
            final.Undo(); final.Guess(9);
            True(final.CanChoose(Language.English), "a missed guess lifts the limit");
            final.Undo(); final.Guess(final.Topic.Number);
            False(final.CanChoose(Language.English), "undo restores the limit");
            final.ChooseLanguage(Language.Japanese); final.Answer(0);
            FinalTurn(final, true); Same(1, final.UsesOf(Language.Third), "third language");
            final.NextClue(TimeSpan.Zero); final.Guess(final.Topic.Number);
            True(final.CanChoose(Language.English), "free from the fourth question");
        }

        public static void Final_override_ends_reopens_and_settles()
        {
            Contestant upper, lower; GrandFinal final = Final(new FakeTime(), 60, out upper, out lower);
            FinalTurn(final, true);
            True(final.OverrideScores(5, 0), "end"); Same(upper, final.Winner, "winner");
            True(final.OverrideScores(1, 1), "reopen"); Same(null, final.Winner, "open"); Same(FinalState.Revealed, final.State, "state");
            True(final.OverrideScores(4, 4), "tie"); Same(FinalState.ChoosingSuddenDeathPlayer, final.State, "sudden death");
            True(final.OverrideScores(4, 3), "untie"); Same(FinalState.Revealed, final.State, "normal play again");
            True(final.NextClue(TimeSpan.Zero), "goes on");
            True(final.DeclareWinner(lower), "declare"); Same(lower, final.Winner, "declared");
        }

        public static void Override_slips_during_a_live_question_can_be_corrected()
        {
            var p = Five(); var match = new BracketFinal(true, p[0], p[1], Many(7, 2), new FakeTime());
            match.NextQuestion(); match.PlayQuestion(); match.FinishedReading();
            match.OverrideScores(4, 0); Same(p[0], match.Winner, "typo ends the match");
            match.OverrideScores(1, 0); Same(BracketState.Reading, match.State, "the same question is live again");
            True(match.Answer(0), "and can be answered");

            Contestant upper, lower; GrandFinal final = Final(new FakeTime(), 60, out upper, out lower);
            final.NextClue(TimeSpan.FromMinutes(12)); final.FinishedReading();
            final.OverrideScores(5, 0); final.OverrideScores(1, 0);
            Same(FinalState.ReadingClue, final.State, "clue is live again");
            final.DeclareWinner(lower); True(final.Undo(), "a declared winner can be taken back");
            True(final.State == FinalState.ReadingClue && final.Winner == null, "back to the clue");
        }

        public static void Score_correction_cancels_a_sudden_death_that_no_longer_applies()
        {
            Contestant upper, lower; GrandFinal final = Final(new FakeTime(), 50, out upper, out lower);
            for (int i = 0; i < 4; i++) FinalTurn(final, true);
            True(final.ChooseSuddenDeathPlayer(upper), "2-2 is sudden death");
            final.OverrideScores(1, 1); final.Answer(0);
            Same(null, final.Winner, "2-1 does not win"); Same(FinalState.Revealed, final.State, "normal play");
        }

        public static void Time_given_back_after_the_whistle_lets_the_final_go_on()
        {
            Contestant upper, lower; var time = new FakeTime(); GrandFinal final = Final(time, 60, out upper, out lower);
            FinalTurn(final, true); time.Add(12 * 60); final.Update(); Same(upper, final.Winner, "whistle");
            final.OverrideClock(TimeSpan.FromMinutes(5));
            True(final.Winner == null && !final.WhistleBlown && final.NextClue(TimeSpan.Zero), "goes on");
            time.Add(5 * 60); final.Update(); True(final.WhistleBlown, "blows again");
        }

        public static void Corrected_ruling_pays_the_value_at_the_first_ruling()
        {
            var time = new FakeTime(); var p = Five(); var round = Round(time, p, 1, false);
            round.Announce(); round.PlayQuestion(); time.Add(20); round.Answer(1);
            time.Add(15); round.Undo(); round.Answer(0);
            Same(250, p[0].Money, "money");
        }

        private static GameSession ToFinal(int minutes = 60)
        {
            GameSession s = ToUpperOrder(-1, 0, 1, 2, minutes);
            s.Do("start-upper", 3); WinBracket(s, s.Contestants[3]); WinBracket(s, s.Contestants[2]);
            s.Do("finish-convention"); s.Do("order", 0); s.Do("languages", 0, 1, 2);
            Same(ShowPhase.GrandFinal, s.Phase, "final");
            return s;
        }

        public static void Final_clock_starts_by_itself_when_the_show_has_less_time_left()
        {
            foreach (int minutes in new[] { 60, 55, 54 })
            {
                double set = minutes >= 55 ? 12 : 8;
                GameSession s = ToFinal(minutes); var director = new ShowDirector(s);
                s.Do("set-show-clock", (int)set * 60); s.Tick();
                False(s.Final.ClockStarted, "exactly the set time is not less");
                Clock.Add(1); s.Tick();
                True(s.Final.ClockStarted && s.Final.State == FinalState.ChoosingFirst, "starts before anyone has chosen");
                Same(set * 60 - 301, s.Final.FinalClock.Remaining.TotalSeconds, "whistle with five minutes left");
                True(director.CurrentStep().Prompt.Contains("already running"), "the host is told");
                Clock.Add(10); s.Tick(); s.Do("first-player", 3);
                True(director.CurrentStep().Prompt.Contains("already running"), "and still told");
                Clock.Add(10); True(s.Do("clue"), "clue");
                Same(set * 60 - 321, s.Final.FinalClock.Remaining.TotalSeconds, "the clue does not restart it");
            }
        }

        public static void Final_clock_start_follows_the_override_and_waits_for_a_pause()
        {
            GameSession s = ToFinal();
            s.Do("first-player", 3); s.Do("set-main-clock", 360); s.Do("set-show-clock", 420); s.Tick();
            False(s.Final.ClockStarted, "seven minutes are enough for a clock set to six");
            s.Do("pause"); Clock.Add(90); s.Tick();
            False(s.Final.ClockStarted, "not while paused");
            s.Do("resume"); s.Tick();
            True(s.Final.ClockStarted, "after the pause"); Same(360.0, s.Final.FinalClock.Remaining.TotalSeconds, "the time that was set");
            True(s.Do("undo") && s.Do("undo") && s.Phase == ShowPhase.ChoosingLanguages, "choices can still be taken back");
            s.Do("languages", 0, 1, 2); s.Tick();
            Same(60.0, s.Final.FinalClock.Remaining.TotalSeconds, "a replayed final gets its time from the show clock");
        }

        public static void Whistle_before_the_first_clue_leads_to_sudden_death()
        {
            GameSession s = ToFinal();
            s.Do("set-show-clock", 120); s.Tick();
            Same(60.0, s.Final.FinalClock.Remaining.TotalSeconds, "at least a minute");
            Clock.Add(61); s.Tick(); True(s.Final.WhistleBlown, "whistle");
            True(new ShowDirector(s).CurrentStep().Prompt.Contains("whistle has blown"), "the host is told");
            s.Do("first-player", 3); s.Tick();
            Same(FinalState.ChoosingSuddenDeathPlayer, s.Final.State, "0-0 is a tie");
            s.Do("undo"); True(s.Final.State == FinalState.ChoosingFirst && !s.Final.IsSuddenDeath, "taken back");
            s.Do("first-player", 3); s.Tick(); s.Do("set-main-clock", 120);
            True(s.Final.State == FinalState.Ready && s.Do("clue"), "time given back allows a first clue");

            s = ToFinal(); s.Do("set-show-clock", 120); s.Tick(); s.Do("set-scores", 1, 0);
            Clock.Add(61); s.Tick(); s.Do("first-player", 3); s.Tick();
            Same(FinalState.Won, s.Final.State, "a corrected score decides it");
            s.Do("undo"); True(s.Final.Winner == null && !s.Do("crown"), "no winner is left behind");
        }

        public static void Final_clock_that_started_by_itself_is_rebuilt()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "show.txt");
                var time = new FakeTime(); GameSession s = NewSession(time, 55);
                using (ShowJournal journal = ShowJournal.Start(path, s.Setup))
                {
                    journal.Follow(s);
                    var director = new ShowDirector(s); var random = new Random(1);
                    while (s.Final == null) { RandomStep(s, director, random, time); time.Add(1); }
                    s.Do("set-show-clock", 600); s.Tick(); time.Add(20); s.Do("pause");
                    True(s.Final.ClockStarted, "started");
                }
                ShowJournal continued;
                GameSession again = ShowJournal.Read(path).Resume(DateTime.UtcNow, out continued);
                using (continued)
                {
                    True(again.Final.ClockStarted, "started again");
                    Same(280.0, again.Final.FinalClock.Remaining.TotalSeconds, "with the same time left");
                }
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Final_clock_is_8_or_12_minutes_and_shrinks_when_late()
        {
            foreach (int m in new[] { 55, 59, 60 }) Same(12.0, Rules.StandardFinalTime(m).TotalMinutes, m.ToString());
            foreach (int m in new[] { 45, 50, 54 }) Same(8.0, Rules.StandardFinalTime(m).TotalMinutes, m.ToString());
            Same(12.0, Rules.FinalTime(60, TimeSpan.FromMinutes(25)).TotalMinutes, "early");
            Same(12.0, Rules.FinalTime(60, TimeSpan.FromMinutes(17)).TotalMinutes, "exactly on time");
            Same(6.0, Rules.FinalTime(50, TimeSpan.FromMinutes(11)).TotalMinutes, "late");
            Same(1.0, Rules.FinalTime(50, TimeSpan.FromMinutes(2)).TotalMinutes, "very late");
        }

        public static void Pause_stops_game_clocks_but_not_the_show_clock()
        {
            Clock = new FakeTime(); GameSession s = NewSession(Clock);
            s.StartFirstRound(); s.Red.Announce();
            Clock.Add(2); s.Pause(); Clock.Add(100); s.Update();
            Same(RedState.Deciding, s.Red.State, "waiting"); Same(88.0, s.Red.RoundClock.Remaining.TotalSeconds, "round clock");
            Same(60 * 60 - 102.0, s.ShowClock.Remaining.TotalSeconds, "show clock");
            s.Resume(); Clock.Add(2.9); s.Update(); Same(RedState.Deciding, s.Red.State, "time left");
            Clock.Add(0.2); s.Update(); Same(RedState.Reading, s.Red.State, "then forced");
        }

        public static void Show_length_must_be_45_to_60()
        {
            QuestionSet questions = LoadedQuestions();
            foreach (int bad in new[] { 44, 61 })
            {
                bool refused = false;
                try { NewSession(new FakeTime(), bad, -1, questions); } catch (ArgumentException) { refused = true; }
                True(refused, bad + " refused");
            }
            NewSession(new FakeTime(), 45, -1, questions); NewSession(new FakeTime(), 60, -1, questions);
        }

        public static void Results_decide_prizes_and_who_can_return()
        {
            Func<int, bool, int, bool, ContestantResult> result = (past, champion, outIn, won) =>
                new ContestantResult(new Contestant("X", 1, past, champion) { EliminatedInRound = outIn }, won);
            True(result(0, false, 1, false).CanReturn, "first appearance"); True(result(1, false, 2, false).CanReturn, "second");
            False(result(2, false, 1, false).CanReturn, "third"); True(result(2, false, 1, false).WinsBluRay, "third wins a Blu-ray");
            False(result(0, false, 1, false).WinsBluRay, "no prize yet");
            False(result(1, true, 1, false).CanReturn, "defeated champion");
            False(result(0, false, 0, false).CanReturn, "bracket finalist"); True(result(0, false, 0, false).WinsBluRay, "bracket finalist prize");
            True(result(2, false, 0, true).CanReturn, "the winner returns as champion");
        }

        public static void History_round_trips()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "sub", "contestants.txt");
                ContestantHistory.Load(path).Record(new[]
                {
                    new ContestantResult(new Contestant("さくら", 1, 1), true),
                    new ContestantResult(new Contestant("Bob", 2, 2) { EliminatedInRound = 1 }, false)
                });
                ContestantHistory history = ContestantHistory.Load(path);
                True(history.Find("さくら").IsChampion && history.Find("さくら").Appearances == 2, "champion");
                True(!history.Find("bob").CanReturn && history.Find("bob").Appearances == 3, "third appearance, any case");
                Same(null, history.Find("Eve"), "unknown");
            }
            finally { Directory.Delete(folder, true); }
        }

        private static ContestantResult Played(string name, int past, int outIn = 1, bool won = false, bool last = false)
        {
            return new ContestantResult(new Contestant(name, 1, past, false, last) { EliminatedInRound = won ? 0 : outIn }, won);
        }

        public static void History_keeps_damaged_lines_and_the_previous_file()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                File.WriteAllText(path, "Ann\t1\tyes\tno\r\nBob\ttwo\tyes\tno\r\nCy\t2\tno\tno\r\n");
                string before = File.ReadAllText(path);
                ContestantHistory history = ContestantHistory.Load(path);
                Same(1, history.DamagedLines.Count, "reported");
                history.Record(new[] { Played("Dee", 0) });
                True(File.ReadAllText(path).Contains("Bob\ttwo\tyes\tno"), "damaged line kept");
                Same(before, File.ReadAllText(path + ".bak"), "previous version");
                history = ContestantHistory.Load(path);
                True(history.Find(" ann ") != null && history.Find("Dee").Appearances == 1 && !history.Find("Cy").CanReturn, "everybody is there");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void History_sees_changes_made_during_the_show()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                ContestantHistory first = ContestantHistory.Load(path), second = ContestantHistory.Load(path);
                first.Record(new[] { Played("Ann", 0) });
                second.Record(new[] { Played("Bob", 0) });
                True(ContestantHistory.Load(path).Find("Ann") != null, "not overwritten");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void History_that_could_not_be_saved_is_added_later_once()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                ContestantHistory.Load(path).Record(new[] { Played("Ann", 1), Played("Old champion", 0, 0, true) });
                ContestantHistory history = ContestantHistory.Load(path);
                using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    bool refused = false;
                    try { history.Record(new[] { Played("Ann", 2) }); } catch (IOException) { refused = true; }
                    True(refused, "a locked file is reported");
                    history.RecordAside(new[] { Played("Ann", 2), Played("New champion", 0, 0, true) });
                }
                File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddMinutes(5)); // Saved again by the program that had it open.
                for (int i = 0; i < 2; i++)
                {
                    history = ContestantHistory.Load(path);
                    Same(3, history.Find("Ann").Appearances, "counted once");
                    False(history.Find("Ann").CanReturn, "third appearance");
                    True(history.Find("New champion").IsChampion && !history.Find("Old champion").IsChampion, "champion");
                }
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void History_counts_entered_blind_never_lower_the_record()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                ContestantHistory.Load(path).Record(new[] { Played("Ann", 1) });
                ContestantHistory.Load(path).Record(new[] { Played("Ann", 0) }, true);
                Same(3, ContestantHistory.Load(path).Find("Ann").Appearances, "one more than on record");
                File.AppendAllText(path, "Ann\t2\tyes\tno\r\n");
                Same(3, ContestantHistory.Load(path).Find("Ann").Appearances, "an old repaired line does not win");
                File.WriteAllBytes(path, Encoding.Default.GetBytes("José\t2\tyes\tno\r\n"));
                Same(2, ContestantHistory.Load(path).Find("José").Appearances, "saved by a spreadsheet");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void History_repaired_line_does_not_lift_a_last_appearance()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                File.WriteAllText(path, "Ann\t1\tno\tno\r\nBob\t1\tyes\tyes\r\nAnn\t2\tyes\tyes\r\nBob\t1\tno\tno\r\n");
                ContestantHistory history = ContestantHistory.Load(path);
                HistoryEntry ann = history.Find("Ann"), bob = history.Find("Bob");
                True(ann.Appearances == 2 && !ann.CanReturn && !ann.IsChampion, "last appearance stays");
                True(bob.IsChampion && bob.CanReturn, "champion stays");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void History_failed_save_does_not_count_twice()
        {
            foreach (bool blind in new[] { false, true })
            {
                string folder = TempFolder();
                try
                {
                    string path = Path.Combine(folder, "contestants.txt");
                    ContestantHistory.Load(path).Record(new[] { Played("Ann", 1) }); // On record: 2.
                    ContestantHistory history = ContestantHistory.Load(path);
                    using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read)) // Readable, but cannot be replaced.
                    {
                        bool refused = false;
                        try { history.Record(new[] { Played("Ann", 0) }, blind); } catch (IOException) { refused = true; }
                        True(refused, "refused");
                        Same(2, history.Find("Ann").Appearances, "unchanged");
                        history.RecordAside(new[] { Played("Ann", 0) }, blind);
                    }
                    // A count that was lowered on purpose stays; a blind count is one more than on record.
                    Same(blind ? 3 : 1, history.Find("Ann").Appearances, "in memory");
                    Same(blind ? 3 : 1, ContestantHistory.Load(path).Find("Ann").Appearances, "in the file");
                }
                finally { Directory.Delete(folder, true); }
            }
        }

        public static void Last_appearance_stays_the_last_unless_they_win()
        {
            False(Played("X", 1, 1, false, true).CanReturn, "still not allowed to return");
            False(Played("X", 1, 1, false, true).WinsBluRay && Played("X", 0, 1).WinsBluRay, "a first appearance has no prize");
            True(Played("X", 1, 0, true, true).CanReturn, "the champion returns");
        }

        public static void Play_or_pass_finalists_cannot_play_again_unless_they_win()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                GameSession s = ToUpperOrder(-1, 0, 1, 2);
                s.StartUpperBracket(s.UpperBracketPlayers[0]);
                WinBracket(s, s.Contestants[3]); WinBracket(s, s.Contestants[4]);
                s.FinishNextConvention(); s.ChooseOrder(0); s.ChooseLanguagePriority(QuestionSet.AllLanguages);
                s.Final.ChooseFirst(s.Contestants[3]); s.Final.OverrideScores(0, 5);
                True(s.FinishFinal(), "crowned");
                Same(s.Contestants[4], s.Winner, "winner");
                ContestantHistory.Load(path).Record(s.Results());
                ContestantHistory history = ContestantHistory.Load(path);
                True(history.MayPlay("Somebody new"), "new");
                for (int i = 0; i < 5; i++)
                    Same(i != 2 && i != 3, history.MayPlay(s.Contestants[i].Name), "contestant " + (i + 1));
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Starting_the_show_runs_the_clock_once_and_the_end_can_be_requested()
        {
            var time = new FakeTime(); GameSession s = NewSession(time); var director = new ShowDirector(s);
            int themes = 0, ends = 0;
            director.OpeningStarted += () => themes++; director.EndRequested += () => ends++;
            director.StartShow(); time.Add(60); director.StartShow();
            Same(1, themes, "one theme"); Same(59.0, s.ShowClock.Remaining.TotalMinutes, "not restarted");
            var random = new Random(1);
            while (s.Phase != ShowPhase.Finished) { RandomStep(s, director, random, time); time.Add(1); }
            Same("End Show", director.CurrentStep().Main.Text, "button"); director.CurrentStep().Main.Run();
            Same(1, ends, "end requested");
        }

        public static void Results_file_lists_every_prize()
        {
            string folder = TempFolder();
            try
            {
                var time = new FakeTime(); var random = new Random(1);
                GameSession s = NewSession(time); var director = new ShowDirector(s);
                while (s.Phase != ShowPhase.Finished) { RandomStep(s, director, random, time); time.Add(1); }
                string text = File.ReadAllText(ResultsFile.Write(folder, s, new DateTime(2026, 1, 2, 3, 4, 5), new[] { "a message" }));
                True(text.Contains("Champion: " + s.Winner.Name) && text.Contains("a message"), "champion and log");
                foreach (ContestantResult result in s.Results()) True(text.Contains(result.Contestant.Name + ": " + result.Describe()), result.Contestant.Name);
            }
            finally { Directory.Delete(folder, true); }
        }

        // ---- Corrections that reach past the end of a part ----

        public static void Undo_takes_back_an_elimination()
        {
            Clock = new FakeTime();
            GameSession s = NewSession(Clock);
            s.StartFirstRound();
            PlayRound(s, s.Contestants[2]);
            int money = s.Contestants[0].Money;
            Same(2, s.Red.Number, "round 2");
            s.Do("set-money", 4, 777);
            True(s.Do("undo"), "undo");
            True(s.Red.Number == 1 && s.Red.State == RedState.Over && s.Contestants[2].IsActive, "round 1 is back");
            True(s.Contestants[0].Money == money && s.Contestants[4].Money == 777, "money is kept, corrected or not");
            True(s.Do("set-red", 3), "somebody else"); True(s.Do("finish-round"), "finish again");
            True(!s.Contestants[3].IsActive && s.Contestants[2].IsActive, "the right person is out");
        }

        public static void Going_back_after_the_next_round_started_restores_the_money()
        {
            Clock = new FakeTime();
            GameSession s = NewSession(Clock);
            s.StartFirstRound();
            PlayRound(s, s.Contestants[2]);
            int money = s.Contestants[0].Money;
            s.Do("announce"); s.Do("play"); s.Do("answer", s.Red.Question.CorrectIndex);
            s.Do("announce");
            False(s.CanUndo, "undo never throws away a started round");
            True(s.PartHasStarted && s.Do("go-back"), "but going back is possible");
            True(s.Red.Number == 1 && s.Contestants.Sum(c => c.Money) == money, "as at the end of round 1");
            False(s.Do("go-back"), "nothing before round 1");

            s.Do("finish-round"); s.Do("set-money", 4, 777); s.Do("announce"); s.Do("go-back");
            Same(777, s.Contestants[4].Money, "a correction made before round 2 started");
        }

        public static void Going_back_from_a_final_keeps_money_and_forgets_the_final_time()
        {
            GameSession s = ToUpperOrder(-1, 0, 1, 2);
            s.Do("start-upper", 3); WinBracket(s, s.Contestants[3]); WinBracket(s, s.Contestants[2]);
            s.Do("finish-convention"); s.Do("order", 0); s.Do("languages", 0, 1, 2);
            s.Do("first-player", s.IndexOf(s.Final.Players[0])); s.Do("set-main-clock", 720); s.Do("clue"); s.Do("set-money", 4, 777);
            s.Do("go-back"); s.Do("languages", 0, 1, 2); s.Do("set-show-clock", 600);
            Same(777, s.Contestants[4].Money, "money"); Same(Rules.FinalTime(60, TimeSpan.FromMinutes(10)), s.FinalTime, "shortened again");
        }

        public static void Time_given_back_during_sudden_death_cannot_be_undone_into_it()
        {
            Contestant upper, lower; var time = new FakeTime(); GrandFinal final = Final(time, 12, out upper, out lower);
            FinalTurn(final, false, true); final.OverrideScores(1, 1);
            time.Add(13 * 60); final.Update();
            True(final.ChooseSuddenDeathPlayer(upper), "sudden death");
            final.OverrideClock(TimeSpan.FromMinutes(2));
            False(final.IsSuddenDeath || final.CanUndo, "no way back into it");
        }

        public static void Undo_reaches_back_through_the_brackets_and_choices()
        {
            GameSession s = ToUpperOrder(-1, 0, 1, 2);
            s.Do("start-upper", 3); Same(ShowPhase.UpperBracket, s.Phase, "coin toss"); s.Do("undo");
            Same(ShowPhase.UpperBracketOrder, s.Phase, "coin toss taken back"); s.Do("start-upper", 3);
            WinBracket(s, s.Contestants[3]); Same(ShowPhase.LowerBracket, s.Phase, "lower"); s.Do("undo");
            True(s.Phase == ShowPhase.UpperBracket && s.Bracket.Winner == s.Contestants[3] && s.UpperWinner == null, "upper result is open again");
            s.Do("finish-bracket");
            WinBracket(s, s.Contestants[2]); s.Do("finish-convention"); s.Do("order", 0); s.Do("languages", 0, 1, 2);
            Same(ShowPhase.GrandFinal, s.Phase, "final");
            s.Do("undo"); Same(ShowPhase.ChoosingLanguages, s.Phase, "languages");
            s.Do("undo"); Same(ShowPhase.ChoosingOrder, s.Phase, "order");
            s.Do("undo"); s.Do("undo"); Same(ShowPhase.LowerBracket, s.Phase, "lower result");
        }

        public static void Undo_keeps_a_corrected_amount()
        {
            var time = new FakeTime(); GameSession s = NewSession(time);
            s.Do("first-round"); s.Do("announce"); s.Do("play"); s.Do("answer", s.Red.Question.CorrectIndex);
            Contestant paid = s.Contestants.First(c => c.Money > 0);
            s.Do("set-money", s.IndexOf(paid), 1000); s.Do("undo");
            Same(1000, paid.Money, "the typed amount");
            s.Do("answer", s.Red.Question.CorrectIndex); Same(1250, paid.Money, "paid again"); s.Do("undo");
            Same(1000, paid.Money, "an ordinary undo");
        }

        public static void Choosing_who_is_in_the_red_can_be_undone()
        {
            var time = new FakeTime(); GameSession s = NewSession(time);
            s.Do("first-round"); s.Do("announce"); s.Do("play"); s.Do("answer", s.Red.Question.CorrectIndex);
            int money = s.Contestants.Sum(c => c.Money);
            False(s.Do("choose-red", 1), "not during the round");
            time.Add(91); s.Tick();
            True(s.Do("choose-red", 1) && s.Red.InTheRed == s.Contestants[1], "chosen");
            s.Do("undo");
            True(s.Red.InTheRed == null && s.Contestants.Sum(c => c.Money) == money, "only the choice is taken back");
        }

        public static void Declared_winner_after_an_earlier_override_is_undone_to_the_right_state()
        {
            Contestant upper, lower; var time = new FakeTime(); GrandFinal final = Final(time, 12, out upper, out lower);
            final.NextClue(TimeSpan.FromMinutes(12));
            final.DeclareWinner(upper); final.DeclareWinner(lower); True(final.Undo(), "undo");
            Same(upper, final.Winner, "the first winner is back"); Same(FinalState.Won, final.State, "and still the winner");
        }

        public static void Answer_keys_wait_for_the_answer_clock()
        {
            GameSession s = NewSession(new FakeTime()); var director = new ShowDirector(s);
            s.Do("first-round"); s.Do("announce"); s.Do("play");
            HostStep step = director.CurrentStep();
            True(step.CanAnswer && !step.AnswerKeysWork, "only clicks while reading");
            s.Do("finished-reading");
            True(director.CurrentStep().AnswerKeysWork, "keys while answering");
        }

        // ---- Question files ----

        public static void Importing_a_folder_leaves_no_old_question_behind()
        {
            string folder = TempFolder();
            try
            {
                Samples.Write(folder);
                var set = new QuestionSet(); set.Import(Directory.GetFiles(folder));
                File.Delete(Directory.GetFiles(folder)[0]);
                set.Import(Directory.GetFiles(folder).Take(1)); Same(86, set.Slots.Count(q => q.IsReady), "single files only replace their own");
                set.Import(Directory.GetFiles(folder), "", true); Same(85, set.Slots.Count(q => q.IsReady), "the missing one is empty");
                set.Import(new[] { Path.Combine(folder, "notes.txt") }, "", true); Same(85, set.Slots.Count(q => q.IsReady), "a wrong folder clears nothing");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void There_are_86_files_in_the_right_groups()
        {
            IList<QuestionSlot> slots = new QuestionSet().Slots;
            Same(86, slots.Count, "total"); Same(86, slots.Select(s => s.FileName).Distinct().Count(), "names");
            Same(45, slots.Count(s => s.Kind == QuestionKind.InTheRed), "red");
            Same(7, slots.Count(s => s.Kind == QuestionKind.UpperBracket), "upper"); Same(7, slots.Count(s => s.Kind == QuestionKind.LowerBracket), "lower");
            foreach (Language l in QuestionSet.AllLanguages) Same(9, slots.Count(s => s.Kind == QuestionKind.GrandFinal && s.Language == l), l.ToString());
        }

        public static void File_names_are_matched_with_variations()
        {
            var set = new QuestionSet();
            foreach (QuestionSlot slot in set.Slots) Same(slot, set.Match(Path.GetFileNameWithoutExtension(slot.FileName)), slot.FileName);
            Action<string, string> check = (name, file) =>
            {
                QuestionSlot slot = set.Match(name, "Spanish");
                Same(file, slot == null ? null : slot.FileName, name);
            };
            check("Round 1 Question 5", "R1-Q05.txt"); check("r3q15", "R3-Q15.txt"); check("R1-10", "R1-Q10.txt"); check("R1-Q16", null);
            check("Upper Bracket Final 3", "Upper-Q3.txt"); check("LB7", "Lower-Q7.txt"); check("Upper-Q8", null);
            check("GF3 Japanese", "Final-T3-Japanese.txt"); check("Final Topic 9 Spanish", "Final-T9-Third.txt"); check("Final-T1-Klingon", null);
            check("notes", null);
            check("R1-Q01 (1)", null); check("R1-Q01 2", null); check("Upper-Q1 (1)", null); check("Round 1-05", "R1-Q05.txt"); check("R1 Q#5", "R1-Q05.txt");
        }

        public static void Unrecognised_names_fall_back_to_file_order_only_for_86_files()
        {
            string folder = TempFolder();
            try
            {
                Samples.Write(folder);
                int i = 0;
                foreach (QuestionSlot slot in new QuestionSet().Slots)
                    File.Move(Path.Combine(folder, slot.FileName), Path.Combine(folder, "file" + ++i + ".txt"));
                var set = new QuestionSet(); ImportReport report = set.Import(Directory.GetFiles(folder));
                True(report.UsedFileOrder && report.Loaded == 86 && set.Problems().Count == 0, "order: " + string.Join("; ", report.Problems));
                Same("file10.txt", Path.GetFileName(set.Slots[9].Path), "file10 is tenth, not second");
                report = new QuestionSet().Import(Directory.GetFiles(folder).Take(85));
                True(report.Loaded == 0 && report.Problems.Count == 85, "85 files are refused");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Bad_files_are_explained()
        {
            Action<string, QuestionKind, string> bad = (text, kind, expected) =>
            {
                try { QuestionFile.Parse(text, kind); }
                catch (FormatException error) { True(error.Message.Contains(expected), error.Message + " / " + expected); return; }
                throw new Exception("accepted: " + expected);
            };
            bad("T\nQ", QuestionKind.InTheRed, "at least 9 lines");
            bad("\nQ\n\n\nA\nB\nC\nD\nA", QuestionKind.InTheRed, "topic");
            bad("T\n\n\n\nA\nB\nC\nD\nA", QuestionKind.InTheRed, "question");
            bad("T\nQ\n\n\nA\nB\n\nD\nA", QuestionKind.InTheRed, "choice C");
            bad("T\nQ\n\n\nA\nB\nB\nD\nA", QuestionKind.InTheRed, "twice");
            bad("T\nQ\n\n\nOne\nTwo\nThree\nFour\nFive", QuestionKind.InTheRed, "does not match");
            bad("T\nQ\n\n\n1999\n2000\n1999", QuestionKind.UpperBracket, "Before and After");
            Same(1, QuestionFile.Parse("T\r\nQ\r\n\r\n\r\nOne\r\nTwo\r\nThree\r\nFour\r\nb\r\n", QuestionKind.InTheRed).CorrectIndex, "a letter works");
            Same(1, QuestionFile.Parse("T\nQ\n\n\nBefore\nAfter\nafter", QuestionKind.UpperBracket).CorrectIndex, "any case");
        }

        public static void Blank_files_must_be_filled_in_and_are_never_overwritten()
        {
            string folder = TempFolder();
            try
            {
                var set = new QuestionSet();
                File.WriteAllText(Path.Combine(folder, "R1-Q01.txt"), "mine");
                Same(85, set.WriteBlankFiles(folder), "written"); Same("mine", File.ReadAllText(Path.Combine(folder, "R1-Q01.txt")), "kept");
                Same(0, set.Import(Directory.GetFiles(folder)).Loaded, "unfinished files are not accepted");
                Samples.Write(folder);
                File.WriteAllText(Path.Combine(folder, "._R1-Q01.txt"), "macOS companion");
                ImportReport report = new QuestionSet().Import(Directory.GetFiles(folder));
                True(report.Loaded == 86 && report.Problems.Count == 0, "companion files are ignored");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Text_encodings_are_recognised()
        {
            const string text = "日本語";
            foreach (Encoding encoding in new[] { new UTF8Encoding(false), new UTF8Encoding(true), Encoding.Unicode, Encoding.BigEndianUnicode, Encoding.GetEncoding(932) })
                Same(text, QuestionFile.Decode(encoding.GetPreamble().Concat(encoding.GetBytes(text)).ToArray(), Language.Japanese), encoding.WebName);
            Same("Pokémon", QuestionFile.Decode(Encoding.Default.GetBytes("Pokémon"), Language.English), "Windows code page");
        }

        public static void Missing_clue_blocks_the_show()
        {
            string folder = TempFolder();
            try
            {
                Samples.Write(folder);
                string path = Path.Combine(folder, "Final-T3-English.txt");
                File.WriteAllLines(path, File.ReadAllLines(path).Take(9));
                var set = new QuestionSet(); set.Import(Directory.GetFiles(folder));
                True(set.Problems().Single().Contains("topic 3: no clue"), "explained");
            }
            finally { Directory.Delete(folder, true); }
        }

        // ---- Complete shows through the host's buttons ----

        public static void Two_thousand_random_shows_finish_within_the_rules()
        {
            QuestionSet questions = LoadedQuestions();
            for (int seed = 0; seed < 2000; seed++)
            {
                var random = new Random(seed); var time = new FakeTime();
                GameSession s = NewSession(time, random.Next(45, 61), random.Next(-1, 5), questions);
                var director = new ShowDirector(s);
                int steps = 0;
                try
                {
                    while (s.Phase != ShowPhase.Finished)
                    {
                        if (++steps > 3000) throw new Exception("the show never ends");
                        RandomStep(s, director, random, time);
                        Check(s);
                        time.Add(random.NextDouble() * 2);
                    }
                    Same(1, s.Results().Count(r => r.IsWinner), "one winner");
                    Same(3, s.Results().Count(r => r.ReachedBracketFinal), "three bracket finalists");
                }
                catch (Exception error) { throw new Exception("seed " + seed + ": " + error.Message, error); }
            }
        }

        /// <summary>One thing that a host, or a clock, could do next.</summary>
        private static void RandomStep(GameSession s, ShowDirector director, Random random, FakeTime time)
        {
            s.Tick();
            HostStep step = director.CurrentStep();
            int roll = random.Next(100);
            if (roll < 4 && s.CanUndo) True(s.Do("undo"), "undo");
            else if (roll == 4 && random.Next(4) == 0 && s.CanGoBack) True(s.Do("go-back"), "go back");
            else if (roll < 12) time.Add(random.NextDouble() * 8);
            else if (step.CanAnswer && roll < 70)
                director.Answer(random.Next(3) == 0 ? random.Next(s.Stage.Question.Choices.Count) : s.Stage.Question.CorrectIndex);
            else if (step.Main != null) step.Main.Run();
            else if (step.Options.Any(o => o.Enabled)) { var enabled = step.Options.Where(o => o.Enabled).ToList(); enabled[random.Next(enabled.Count)].Run(); }
            else if (step.CanAnswer) time.Add(0.5);
            else throw new Exception("the host has nothing to press in " + step.Title + " / " + step.Prompt);
        }

        // ---- A show that was cut off ----

        /// <summary>Everything that matters about a show, as text.</summary>
        private static string Picture(GameSession s)
        {
            var text = new StringBuilder(s.Phase + " paused " + s.IsPaused + " undo " + s.CanUndo + " back " + s.PreviousPart);
            foreach (Contestant c in s.Contestants) text.Append("|" + c.Name + " " + c.Money + " " + c.EliminatedInRound);
            Func<TimeSpan, string> time = t => " " + Math.Round(t.TotalSeconds, 3);
            if (s.Red != null)
                text.Append("|red " + s.Red.Number + s.Red.State + s.Red.QuestionsAsked + (s.Red.InTheRed == null ? "-" : s.Red.InTheRed.Name) + time(s.Red.RoundClock.Remaining));
            if (s.Bracket != null)
                text.Append("|bracket " + s.Bracket.QuestionsAsked + string.Join(":", s.Bracket.Players.Select(p => p.Name + s.Bracket.ScoreOf(p))));
            if (s.Final != null)
                text.Append("|final " + s.Final.State + s.Final.TopicsPlayed + (s.Final.Winner == null ? "-" : s.Final.Winner.Name) + time(s.FinalTime) +
                    string.Join(":", s.Final.Players.Select(p => p.Name + s.Final.ScoreOf(p))));
            if (s.Stage != null) text.Append("|turn" + time(s.Stage.TurnClock.Remaining));
            HostStep step = new ShowDirector(s).CurrentStep();
            text.Append("|" + step.Title + "/" + step.Prompt + "/" + string.Join(",", step.Options.Select(o => o.Text)));
            return text.ToString();
        }

        public static void Cut_off_shows_are_rebuilt_exactly()
        {
            string folder = TempFolder();
            try
            {
                QuestionSet questions = LoadedQuestions();
                string path = Path.Combine(folder, "show.txt");
                for (int seed = 0; seed < 80; seed++)
                {
                    var random = new Random(seed); var time = new FakeTime();
                    GameSession s = NewSession(time, random.Next(45, 61), random.Next(-1, 5), questions);
                    var log = new List<string>(); var replayed = new List<string>();
                    s.Logged += log.Add;
                    using (ShowJournal journal = ShowJournal.Start(path, s.Setup))
                    {
                        journal.Follow(s);
                        var director = new ShowDirector(s);
                        for (int steps = random.Next(1, 400); steps > 0 && s.Phase != ShowPhase.Finished; steps--)
                        {
                            RandomStep(s, director, random, time);
                            if (random.Next(40) == 0) True(s.Do("set-money", random.Next(5), random.Next(5000)), "money");
                            if (random.Next(60) == 0) s.Do("set-main-clock", random.Next(1, 200));
                            if (random.Next(60) == 0) s.Do("set-show-clock", random.Next(1, 1500));
                            if (s.Final != null && random.Next(60) == 0) s.Do("set-scores", random.Next(3), random.Next(3));
                            if (random.Next(40) == 0 && s.Do("pause")) { time.Add(random.Next(20)); True(s.Do("resume"), "resume"); }
                            time.Add(random.NextDouble() * 2);
                        }
                        s.Do("set-show-clock", 2000);
                        if (s.Stage != null) s.Do("pause");
                    }
                    if (seed % 2 == 0) File.AppendAllText(path, "12345\t63"); // A line that was being written.
                    ShowJournal continued;
                    GameSession again = ShowJournal.Read(path).Resume(DateTime.UtcNow, out continued, (message, left) => replayed.Add(message));
                    using (continued)
                    {
                        Same(Picture(s), Picture(again), "seed " + seed);
                        Same(string.Join("\n", log), string.Join("\n", replayed), "log of seed " + seed);
                    }
                }
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Resumed_show_is_paused_and_the_show_clock_has_moved_on()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "show.txt");
                var time = new FakeTime();
                GameSession s = NewSession(time);
                using (ShowJournal journal = ShowJournal.Start(path, s.Setup))
                {
                    journal.Follow(s);
                    False(ShowJournal.Read(path).HasStarted, "nothing to resume yet");
                    s.Do("start-show"); s.Do("first-round"); s.Do("announce");
                    bool refused = false;
                    try { ShowJournal.Start(path, s.Setup); } catch (IOException) { refused = true; }
                    True(refused, "a second window cannot take over the file");
                }
                SavedShow saved = ShowJournal.Read(path);
                ShowJournal continued;
                GameSession again = saved.Resume(saved.LastSavedUtc.AddMinutes(10), out continued);
                True(again.IsPaused, "paused");
                True(Math.Abs(again.ShowClock.Remaining.TotalMinutes - 50) < 0.1, "ten minutes have passed");
                True(again.Red.RoundClock.Remaining.TotalSeconds > 89, "the round has not moved on");
                continued.Dispose();
                again = ShowJournal.Read(path).Resume(saved.LastSavedUtc.AddMinutes(15), out continued);
                True(Math.Abs(again.ShowClock.Remaining.TotalMinutes - 45) < 0.1, "both interruptions count");
                again.Do("resume"); again.Do("play"); continued.Dispose();

                // Resumed a second time.
                string kept = File.ReadAllText(path);
                False(saved.Setup.CountedBlind, "read from the file");
                File.WriteAllText(path, kept.Replace("blind\tno", "blind\tyes"));
                True(ShowJournal.Read(path).Setup.CountedBlind, "kept in the file");
                again = ShowJournal.Read(path).Resume(DateTime.UtcNow, out continued);
                Same(RedState.Reading, again.Red.State, "the second part is kept too");
                continued.Delete();
                Same(null, ShowJournal.Read(path), "deleted");
                File.WriteAllText(path, "something else");
                bool explained = false;
                try { ShowJournal.Read(path); } catch (FormatException) { explained = true; }
                True(explained, "a damaged file is refused");
            }
            finally { Directory.Delete(folder, true); }
        }

        private static void Check(GameSession s)
        {
            True(s.Contestants.All(c => c.Money >= 0), "money below zero");
            if (s.Red != null) Same(6 - s.Red.Number, s.Contestants.Count(c => c.IsActive), "contestants in the round");
            GrandFinal final = s.Final;
            if (final == null) return;
            True(QuestionSet.AllLanguages.All(l => final.UsesOf(l) >= 0 && final.UsesOf(l) <= 3), "language uses");
            True(final.Players.All(c => final.ScoreOf(c) >= 0 && final.ScoreOf(c) <= final.PointsToWin), "final score");
            if (final.Winner != null) True(final.ScoreOf(final.Winner) > final.ScoreOf(final.OpponentOf(final.Winner)), "the winner leads");
        }
    }
}
