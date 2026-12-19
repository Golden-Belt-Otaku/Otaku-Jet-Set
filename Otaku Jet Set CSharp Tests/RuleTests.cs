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
            Same(5, Rules.FinalPointsToWin(60), "60");
            foreach (int m in new[] { 45, 54, 55, 59 }) Same(3, Rules.FinalPointsToWin(m), m.ToString());
            foreach (int m in new[] { 45, 54, 55, 59 }) True(Rules.IsShortShow(m), m + " is short");
            False(Rules.IsShortShow(60), "60 is not short");
            foreach (int minutes in new[] { 60, 59, 55, 54, 50 })
            {
                Contestant upper, lower; GrandFinal final = Final(new FakeTime(), minutes, out upper, out lower);
                while (final.Winner == null) FinalTurn(final, final.TopicsPlayed % 2 == 0);
                int expected = minutes == 60 ? 5 : 3;
                Same(upper, final.Winner, "winner"); Same(expected, final.ScoreOf(upper), "points");
                Same(expected, final.TopicsPlayed, "topics");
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

        public static void Panel_of_55_to_59_minutes_plays_the_short_final_on_the_long_clock()
        {
            foreach (int minutes in new[] { 55, 59 })
            {
                Contestant upper, lower; GrandFinal final = Final(new FakeTime(), minutes, out upper, out lower);
                Same(12.0, final.FinalClock.Remaining.TotalMinutes, "clock");
                Same(3, final.PointsToWin, "points");
                FinalTurn(final, true);
                final.NextClue(TimeSpan.Zero); final.Guess(final.Topic.Number);
                False(final.CanChoose(Language.English), "three different languages first");
            }
            Contestant first, second; GrandFinal full = Final(new FakeTime(), 60, out first, out second);
            FinalTurn(full, true);
            full.NextClue(TimeSpan.Zero); full.Guess(full.Topic.Number);
            True(full.CanChoose(Language.English), "no such limit in an hour");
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

        public static void Blind_count_adds_the_win_to_the_record()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                File.WriteAllText(path, "Aiko\t3\tyes\tyes\t3\t30000\r\nBen\t4\tyes\tyes\t4\t9000\r\n");
                var aiko = new Contestant("Aiko", 1, 0, true) { Money = 4000 }; // Entered as one win and no cash.
                ContestantHistory.Load(path).Record(new[] { new ContestantResult(aiko, true) }, true);
                HistoryEntry entry = ContestantHistory.Load(path).Find("Aiko");
                Same(4, entry.Wins, "wins"); Same(34000, entry.Winnings, "winnings"); True(entry.IsChampion && entry.CanReturn, "still champion");
                var ben = new Contestant("Ben", 1, 0, true) { Money = 1000 };
                ContestantHistory.Load(path).Record(new[] { new ContestantResult(ben, true) }, true);
                entry = ContestantHistory.Load(path).Find("Ben");
                Same(5, entry.Wins, "fifth win"); Same(10000, entry.Winnings, "winnings"); False(entry.IsChampion || entry.CanReturn, "retired");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Season_file_with_a_missing_line_is_refused()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "season.txt");
                File.WriteAllText(path, "jackpot\t83500\r\n");
                bool refused = false;
                try { Season.Load(path); } catch (FormatException) { refused = true; }
                True(refused, "refused"); Same("jackpot\t83500\r\n", File.ReadAllText(path), "kept");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Results_decide_prizes_and_who_can_return()
        {
            Func<int, bool, int, bool, ContestantResult> result = (past, champion, outIn, won) =>
                new ContestantResult(new Contestant("X", 1, past, champion) { EliminatedInRound = outIn }, won);
            True(result(0, false, 1, false).CanReturn, "first appearance"); True(result(1, false, 2, false).CanReturn, "second");
            False(result(2, false, 1, false).CanReturn, "third"); Same(1000, result(2, false, 1, false).Prize, "third wins 1,000 yen");
            Same(0, result(0, false, 1, false).Prize, "no prize yet");
            False(result(1, true, 1, false).CanReturn, "defeated champion");
            False(result(0, false, 0, false).CanReturn, "bracket finalist"); Same(2000, result(0, false, 0, false).Prize, "bracket finalist prize");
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
            Same(0, Played("X", 1, 1, false, true).Prize + Played("X", 0, 1).Prize, "a first appearance has no prize");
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
                    Same(2, s.Results().Count(r => r.Prize == Rules.BracketFinalistPrize), "two finalists win 2,000 yen");
                    ContestantResult won = s.Results().Single(r => r.IsWinner);
                    True(won.Prize == 0 && won.ScoreCash == s.Winner.Money && won.Winnings == s.Winner.PreviousWinnings + s.Winner.Money, "the winner wins the money");
                    Same(Rules.StartingJackpot + s.FinalLoser.Money, s.JackpotAfter, "the loser's money goes into the jackpot");
                    Same(s.Winner.IsChampion ? 0 : 1, s.ChampionsAfter, "champions crowned");
                    Same(1, s.Results().Count(r => r.Finish == Finish.LostGrandFinal && r.Contestant == s.FinalLoser), "one Grand Final loser");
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
        // ---- Cash prizes, champions, the jackpot and the tournament ----

        private static QuestionSet sharedQuestions;

        private static GameSession Show(FakeTime time, ShowKind kind = ShowKind.Regular, int jackpot = Rules.StartingJackpot, int crowned = 0,
            int champion = -1, int wins = 0, int winnings = 0, int minutes = 60)
        {
            var people = Enumerable.Range(0, 5).Select(i => new Contestant("P" + (i + 1), i + 1, 0, i == champion, false, wins, winnings)).ToList();
            return new GameSession(new ShowSetup
            {
                Contestants = people, Questions = sharedQuestions ?? (sharedQuestions = LoadedQuestions()), ShowMinutes = minutes,
                Kind = kind, Jackpot = jackpot, ChampionsCrowned = crowned
            }, time);
        }

        /// <summary>
        /// A finished show: P1 and P2 go out in rounds 1 and 2, P5 loses the Lower Bracket Final, and P4 (the Upper
        /// Bracket winner) plays P3 in the Grand Final. Without money, P1, P2 and P3 have earned 250, 500 and 1,000 yen.
        /// </summary>
        private static GameSession Ended(ShowKind kind = ShowKind.Regular, int jackpot = Rules.StartingJackpot, int crowned = 0,
            int champion = -1, int wins = 0, int winnings = 0, int winner = 3, int[] money = null)
        {
            Clock = new FakeTime();
            GameSession s = Show(Clock, kind, jackpot, crowned, champion, wins, winnings);
            s.StartFirstRound();
            for (int i = 0; i < 3; i++) PlayRound(s, s.Contestants[i]);
            for (int i = 0; money != null && i < 5; i++) True(s.Do("set-money", i, money[i]), "money");
            True(s.Do("start-upper", 3), "upper");
            WinBracket(s, s.Contestants[3]); WinBracket(s, s.Contestants[2]);
            True(s.Do("finish-convention") && s.Do("order", 0) && s.Do("languages", 0, 1, 2), "choices");
            True(s.Do("set-winner", winner) && s.Do("crown"), "crown");
            return s;
        }

        private static ContestantResult Result(Finish finish, int money = 0, int past = 0, int wins = 0, int winnings = 0,
            ShowKind kind = ShowKind.Regular, int jackpot = 0, int outIn = 1, string name = "X")
        {
            return new ContestantResult(new Contestant(name, 1, past, wins > 0, false, wins, winnings)
            {
                Money = money, EliminatedInRound = finish == Finish.OutInTheRed ? outIn : 0
            }, finish, kind, jackpot);
        }

        private static void Has(string text, params string[] parts)
        {
            foreach (string part in parts) True(text.Contains(part), "\"" + part + "\" is missing in: " + text);
        }

        public static void Bracket_finalists_who_lose_win_2000_yen_and_the_winner_wins_the_money()
        {
            foreach (Finish finish in new[] { Finish.LostLowerBracket, Finish.LostGrandFinal })
            {
                ContestantResult lost = Result(finish, 3000);
                True(lost.Prize == 2000 && lost.Cash == 2000 && lost.ScoreCash == 0 && lost.Donation == 0, finish + " pays 2,000 yen only");
                False(lost.CanReturn || lost.StaysChampion || lost.LeavesAsChampion, finish + " is a last appearance");
                Has(lost.Describe(), "¥2,000", "last appearance");
            }
            ContestantResult won = Result(Finish.Won, 3000);
            True(won.Prize == 0 && won.ScoreCash == 3000 && won.Cash == 3000, "the winner wins the money and nothing extra");
            Has(won.Describe(), "¥3,000"); False(won.Describe().Contains("¥2,000"), "no finalist prize for the winner");
        }

        public static void Third_show_pays_1000_yen_to_a_challenger_out_in_round_1_or_2()
        {
            foreach (int round in new[] { 1, 2 })
            {
                ContestantResult third = Result(Finish.OutInTheRed, 750, 2, outIn: round);
                True(third.Prize == 1000 && third.Cash == 1000 && !third.CanReturn, "round " + round);
                Has(third.Describe(), "¥1,000", "three times");
                ContestantResult second = Result(Finish.OutInTheRed, 750, 1, outIn: round);
                True(second.Prize == 0 && second.Cash == 0 && second.CanReturn, "nothing before the third show");
                False(second.Describe().Contains("¥"), "no amount: " + second.Describe());
            }
            foreach (Finish finish in new[] { Finish.LostLowerBracket, Finish.LostGrandFinal })
            {
                ContestantResult finalist = Result(finish, 750, 2);
                Same(2000, finalist.Cash, "a third-show bracket finalist wins the 2,000 yen only");
                False(finalist.Describe().Contains("¥1,000"), "not both prizes");
            }
        }

        public static void First_win_makes_a_champion_who_wins_the_money()
        {
            ContestantResult first = Result(Finish.Won, 2750, 2);
            True(first.Wins == 1 && first.Winnings == 2750 && first.Cash == 2750, "one win");
            True(first.StaysChampion && first.CanReturn && !first.Retires && !first.LeavesAsChampion && !first.RaisedToMinimum, "stays champion");
            Has(first.Describe(), "New champion", "¥2,750");
            ContestantResult second = Result(Finish.Won, 1000, 1, 1, 2750);
            True(second.Wins == 2 && second.Winnings == 3750 && second.ScoreCash == 1000 && second.StaysChampion, "second win");
            Has(second.Describe(), "Keeps the championship", "¥1,000", "¥3,750 in 2 wins");
            ContestantResult fourth = Result(Finish.Won, 0, 3, 3, 9000);
            True(fourth.Wins == 4 && fourth.StaysChampion && !fourth.Retires, "four wins are not the cap");
        }

        public static void Fifth_win_retires_the_champion_undefeated()
        {
            ContestantResult fifth = Result(Finish.Won, 4000, 4, 4, 20000);
            True(fifth.Wins == 5 && fifth.Winnings == 24000 && fifth.Cash == 24000 && fifth.ScoreCash == 4000, "five wins");
            True(fifth.Retires && fifth.LeavesAsChampion, "retires");
            False(fifth.StaysChampion || fifth.CanReturn || fifth.RaisedToMinimum, "not champion on record and cannot return");
            Has(fifth.Describe(), "Retires undefeated after 5 wins", "¥4,000", "Leaves with ¥24,000 from 5 wins");
            ContestantResult poor = Result(Finish.Won, 250, 4, 4, 1000);
            True(poor.Retires && poor.RaisedToMinimum && poor.Cash == 5000 && poor.Winnings == 1250, "the minimum is paid to a retiring champion too");
            Has(poor.Describe(), "¥5,000", "¥1,250 from 5 wins");
        }

        public static void Defeated_champion_keeps_the_winnings_with_a_minimum_of_5000_yen()
        {
            ContestantResult early = Result(Finish.OutInTheRed, 900, 2, 2, 12000);
            True(early.Prize == 0 && early.Cash == 12000 && early.Wins == 2 && early.Winnings == 12000, "keeps the winnings, without the 1,000 yen");
            True(early.LeavesAsChampion && !early.CanReturn && !early.StaysChampion && !early.Retires && !early.RaisedToMinimum, "leaves");
            Has(early.Describe(), "Defeated champion", "Keeps ¥12,000 from 2 wins"); False(early.Describe().Contains("¥900"), "this show's money is not kept");

            ContestantResult poor = Result(Finish.OutInTheRed, 0, 1, 1, 1500);
            True(poor.RaisedToMinimum && poor.Cash == 5000 && poor.Winnings == 1500, "the minimum");
            Has(poor.Describe(), "¥5,000", "¥1,500 from 1 win");
            ContestantResult exact = Result(Finish.OutInTheRed, 0, 1, 1, 5000);
            True(!exact.RaisedToMinimum && exact.Cash == 5000, "exactly the minimum");

            foreach (Finish finish in new[] { Finish.LostLowerBracket, Finish.LostGrandFinal })
            {
                ContestantResult finalist = Result(finish, 900, 1, 1, 8000);
                True(finalist.Prize == 2000 && finalist.Cash == 10000 && finalist.Winnings == 8000, "the 2,000 yen on top after " + finish);
                Has(finalist.Describe(), "reached the bracket finals", "¥8,000 from 1 win", "Wins ¥2,000");
                Same(7000, Result(finish, 0, 1, 1, 0).Cash, "on top of the minimum too");
            }
        }

        public static void Cash_over_50000_yen_is_named_as_a_donation()
        {
            ContestantResult over = Result(Finish.Won, 6000, 3, 3, 47000);
            True(over.Winnings == 53000 && over.Cash == 53000 && over.Donation == 3000, "3,000 yen over");
            Has(over.Describe(), "¥53,000", "¥3,000 over ¥50,000", "501(c)(3)");
            ContestantResult exact = Result(Finish.Won, 3000, 3, 3, 47000);
            Same(0, exact.Donation, "exactly the limit"); False(exact.Describe().Contains("501"), "no donation named");
            ContestantResult defeated = Result(Finish.LostLowerBracket, 0, 2, 2, 49500);
            True(defeated.Cash == 51500 && defeated.Donation == 1500, "the finalist prize counts as cash");
            Has(defeated.Describe(), "¥1,500 over ¥50,000");
            ContestantResult retired = Result(Finish.Won, 10000, 4, 4, 60000);
            True(retired.Retires && retired.Donation == 20000, "a retiring champion");
            Same(0, Result(Finish.Won, 9000, kind: ShowKind.Championship, jackpot: 90000).Donation, "not in the Tournament of Champions");
        }

        public static void Tournament_shows_pay_by_their_own_table()
        {
            foreach (int round in new[] { 1, 2 })
            {
                Same(1000, Result(Finish.OutInTheRed, kind: ShowKind.Semifinal, outIn: round).Cash, "semifinal round " + round);
                Same(2500, Result(Finish.OutInTheRed, 700, kind: ShowKind.Championship, outIn: round).Cash, "championship round " + round);
            }
            Same(1500, Result(Finish.LostLowerBracket, kind: ShowKind.Semifinal).Cash, "semifinal Lower Bracket loser");
            Same(2000, Result(Finish.LostGrandFinal, kind: ShowKind.Semifinal).Cash, "semifinal Grand Final loser");
            ContestantResult through = Result(Finish.Won, 0, 2, kind: ShowKind.Semifinal, jackpot: 80000);
            True(through.Cash == 0 && through.IsWinner && through.Wins == 0, "the semifinal winner wins a place in the championship");
            Has(through.Describe(), "goes to the championship"); False(through.Describe().Contains("¥"), "no cash named");
            Has(Result(Finish.OutInTheRed, kind: ShowKind.Semifinal, outIn: 2).Describe(), "round 2", "¥1,000");
            Has(Result(Finish.LostLowerBracket, kind: ShowKind.Semifinal).Describe(), "Lower Bracket Final", "¥1,500");
            Has(Result(Finish.LostGrandFinal, kind: ShowKind.Semifinal).Describe(), "Grand Final", "¥2,000");

            ContestantResult lower = Result(Finish.LostLowerBracket, 700, kind: ShowKind.Championship);
            True(lower.Cash == 5000 && lower.ScoreCash == 0, "championship Lower Bracket loser"); Has(lower.Describe(), "¥5,000");
            ContestantResult loser = Result(Finish.LostGrandFinal, 700, kind: ShowKind.Championship, jackpot: 61000);
            True(loser.Prize == 5000 && loser.ScoreCash == 700 && loser.Cash == 5700, "championship Grand Final loser");
            Has(loser.Describe(), "¥5,000", "¥700", "¥5,700");
            ContestantResult winner = Result(Finish.Won, 1200, kind: ShowKind.Championship, jackpot: 61000);
            True(winner.Prize == 61000 && winner.ScoreCash == 1200 && winner.Cash == 62200, "championship winner");
            Has(winner.Describe(), "Jet Set Jackpot of ¥61,000", "¥1,200", "¥62,200");

            foreach (ShowKind kind in new[] { ShowKind.Semifinal, ShowKind.Championship })
                foreach (Finish finish in new[] { Finish.OutInTheRed, Finish.LostLowerBracket, Finish.LostGrandFinal, Finish.Won })
                {
                    ContestantResult r = Result(finish, 500, 2, kind: kind, jackpot: 60000);
                    False(r.CanReturn || r.StaysChampion || r.Retires || r.LeavesAsChampion || r.Donation != 0, "nobody plays on after a " + kind);
                }
        }

        public static void Results_tell_the_Lower_Bracket_loser_from_the_Grand_Final_loser()
        {
            Same(null, ToFinal().FinalLoser, "nobody has lost the Grand Final before the winner is crowned");
            GameSession s = Ended(winner: 2, money: new[] { 250, 500, 1000, 3000, 700 });
            IList<ContestantResult> results = s.Results();
            Same("OutInTheRed OutInTheRed Won LostGrandFinal LostLowerBracket", string.Join(" ", results.Select(r => r.Finish)), "finishes");
            Same("0 0 1000 2000 2000", string.Join(" ", results.Select(r => r.Cash)), "cash");
            Same(s.Contestants[3], s.FinalLoser, "the Upper Bracket winner lost");
            True(s.LowerLoser == s.Contestants[4] && s.Winner == s.Contestants[2], "the others");
            Same("P3", Ended(winner: 3).FinalLoser.Name, "the Lower Bracket winner lost");
        }

        public static void Jackpot_takes_the_Grand_Final_losers_money_and_counts_new_champions()
        {
            GameSession s = Ended(jackpot: 52000, crowned: 7, money: new[] { 250, 500, 1000, 4000, 700 });
            True(s.JackpotAfter == 53000 && s.ChampionsAfter == 8 && !s.JackpotIsFrozen, "a new champion: only the loser's money is added");
            Has(string.Join("\n", s.JackpotNotes()), "¥1,000 from P3", "now ¥53,000", "8 of 25 champions");
            Same(2, s.JackpotNotes().Count, "not frozen yet");

            s = Ended(jackpot: 52000, crowned: 7, champion: 3, wins: 2, winnings: 5000);
            True(s.JackpotAfter == 53000 && s.ChampionsAfter == 7, "a champion who wins again is not counted again");
            s = Ended(jackpot: 52000, crowned: 7, champion: 3, wins: 2, winnings: 5000, winner: 2, money: new[] { 0, 0, 1000, 3000, 0 });
            True(s.JackpotAfter == 55000 && s.ChampionsAfter == 8, "a champion who loses the Grand Final");

            s = Ended(jackpot: 80000, crowned: 24);
            True(s.JackpotAfter == 81000 && s.ChampionsAfter == 25, "the show that crowns the 25th champion still adds");
            Has(s.JackpotNotes().Last(), "frozen", "semifinals"); Has(s.JackpotNotes()[1], "25 of 25");

            s = Ended(jackpot: 81000, crowned: 25);
            True(s.JackpotIsFrozen && s.JackpotAfter == 81000, "frozen from 25 champions");
            Has(s.JackpotNotes()[0], "frozen at ¥81,000");

            Same(0, ToFinal().JackpotNotes().Count, "nothing to say before the winner is crowned");
        }

        public static void Tournament_shows_leave_the_jackpot_and_the_champions_alone()
        {
            GameSession s = Ended(ShowKind.Semifinal, 81000, 25);
            True(s.JackpotAfter == 81000 && s.ChampionsAfter == 25 && s.JackpotIsFrozen && s.JackpotNotes().Count == 0, "semifinal");
            s = Ended(ShowKind.Championship, 81000, 25);
            True(s.JackpotAfter == 81000 && s.ChampionsAfter == 25, "championship");
            Has(s.JackpotNotes().Single(), "¥81,000", "P4");
        }

        // ---- season.txt ----

        public static void Season_starts_new_and_adds_each_show_once()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "sub", "season.txt");
                Season season = Season.Load(path);
                True(season.Jackpot == 50000 && season.Champions == 0 && !season.IsFrozen && !season.IsUnread, "a new season");
                False(File.Exists(path), "reading writes nothing");
                season.Record(ToFinal()); False(File.Exists(path), "an unfinished show is not recorded");

                GameSession first = Ended();
                season.Record(first);
                True(season.Jackpot == 51000 && season.Champions == 1, "first show");
                season.Record(first); Season.Load(path).Record(first);
                True(season.Jackpot == 51000 && season.Champions == 1, "not twice");
                Same("jackpot\t51000\r\nchampions\t1\r\n", File.ReadAllText(path), "the file");

                GameSession second = Ended(jackpot: 51000, crowned: 1, champion: 3, wins: 1);
                Season.Load(path).Record(second); Season.Load(path).Record(second);
                season = Season.Load(path);
                True(season.Jackpot == 52000 && season.Champions == 1, "read back after the second show");
                Has(season.Describe(), "¥52,000", "1 of 25");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Season_is_not_changed_by_a_tournament_show()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "season.txt");
                Season.Load(path).Record(Ended(ShowKind.Semifinal, 50000, 0));
                False(File.Exists(path), "no file for a semifinal");
                const string text = "champions\t25\r\njackpot\t75000\r\n";
                File.WriteAllText(path, text);
                Season season = Season.Load(path);
                True(season.Jackpot == 75000 && season.Champions == 25 && season.IsFrozen, "frozen");
                Has(season.Describe(), "¥75,000", "frozen");
                season.Record(Ended(ShowKind.Semifinal, 75000, 25)); season.Record(Ended(ShowKind.Championship, 75000, 25));
                Same(text, File.ReadAllText(path), "untouched");
                True(season.Jackpot == 75000 && season.Champions == 25, "unchanged");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Season_file_that_is_damaged_is_refused_and_kept()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "season.txt");
                GameSession show = Ended();
                foreach (string text in new[] { "jackpot\tlots\r\nchampions\t3\r\n", "jackpot\t-5\r\n", "jackpot 51000\r\n", "prize\t5\r\n" })
                {
                    File.WriteAllText(path, text);
                    bool refused = false;
                    try { Season.Load(path); } catch (FormatException) { refused = true; }
                    True(refused, "not read: " + text);
                    Season unread = Season.Unread(path);
                    True(unread.IsUnread && unread.Jackpot == 50000 && unread.Champions == 0, "the numbers of a new season");
                    refused = false;
                    try { unread.Record(show); } catch (FormatException) { refused = true; }
                    True(refused, "not recorded: " + text);
                    Same(text, File.ReadAllText(path), "not overwritten");
                }
            }
            finally { Directory.Delete(folder, true); }
        }

        // ---- contestants.txt with wins and winnings ----

        public static void History_keeps_wins_and_winnings_in_six_columns()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                ContestantHistory.Load(path).Record(new[] { Result(Finish.Won, 3000, name: "Ann"), Result(Finish.OutInTheRed, 500, name: "Bob") });
                Has(File.ReadAllText(path), "Ann\t1\tyes\tyes\t1\t3000\r\n", "Bob\t1\tyes\tno\t0\t0\r\n");
                HistoryEntry ann = ContestantHistory.Load(path).Find("Ann");
                True(ann.Wins == 1 && ann.Winnings == 3000 && ann.IsChampion && ann.CanReturn, "read back");
                ContestantHistory.Load(path).Record(new[] { Result(Finish.Won, 2000, 1, 1, 3000, name: "Ann"), Result(Finish.OutInTheRed, 0, 1, name: "Bob") });
                ContestantHistory history = ContestantHistory.Load(path);
                ann = history.Find("Ann");
                True(ann.Wins == 2 && ann.Winnings == 5000 && ann.AverageWinnings == 2500 && ann.Appearances == 2, "second win");
                True(history.Find("Bob").Wins == 0 && history.Find("Bob").AverageWinnings == 0, "no wins");
                Same(0, history.DamagedLines.Count, "nothing damaged");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void History_reads_the_four_columns_of_earlier_versions()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                File.WriteAllText(path, "Ann\t2\tyes\tyes\r\nBob\t3\tno\tno\r\nCy\t1\tyes\tno\t1\r\n");
                ContestantHistory history = ContestantHistory.Load(path);
                Same("Cy\t1\tyes\tno\t1", history.DamagedLines.Single(), "five columns are damaged");
                HistoryEntry ann = history.Find("Ann");
                True(ann.IsChampion && ann.CanReturn && ann.Appearances == 2 && ann.Wins == 0 && ann.Winnings == 0, "old champion");
                True(!history.MayPlay("Bob") && history.MayPlay("Ann"), "who may play");
                // The setup screen makes her a champion with one win.
                history.Record(new[] { new ContestantResult(new Contestant("Ann", 1, 2, true) { Money = 2000 }, true) });
                Has(File.ReadAllText(path), "Ann\t3\tyes\tyes\t2\t2000\r\n", "Bob\t3\tno\tno\t0\t0\r\n", "Cy\t1\tyes\tno\t1\r\n");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void History_retires_a_champion_after_the_fifth_win()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                File.WriteAllText(path, "Ann\t4\tyes\tyes\t4\t20000\r\n");
                ContestantHistory.Load(path).Record(new[] { Result(Finish.Won, 4000, 4, 4, 20000, name: "Ann"), Result(Finish.LostGrandFinal, 0, name: "Bob") });
                ContestantHistory history = ContestantHistory.Load(path);
                HistoryEntry ann = history.Find("Ann");
                True(!ann.IsChampion && !ann.CanReturn && ann.Wins == 5 && ann.Winnings == 24000 && ann.Appearances == 5, "retired");
                False(history.MayPlay("Ann") || history.MayPlay("Bob"), "neither returns");
                Has(File.ReadAllText(path), "Ann\t5\tno\tno\t5\t24000\r\n");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void History_keeps_the_wins_of_a_defeated_champion()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                File.WriteAllText(path, "Ann\t2\tyes\tyes\t2\t9000\r\n");
                ContestantHistory.Load(path).Record(new[] { Result(Finish.OutInTheRed, 750, 2, 2, 9000, name: "Ann"), Result(Finish.Won, 1000, name: "Bob") });
                ContestantHistory.Load(path).Record(new[] { Result(Finish.Won, 500, 1, 1, 1000, name: "Bob"), Result(Finish.OutInTheRed, name: "Cy") });
                ContestantHistory history = ContestantHistory.Load(path);
                HistoryEntry ann = history.Find("Ann"), bob = history.Find("Bob");
                True(!ann.IsChampion && !ann.CanReturn && ann.Wins == 2 && ann.Winnings == 9000 && ann.Appearances == 3, "defeated champion");
                True(bob.IsChampion && bob.Wins == 2 && bob.Winnings == 1500, "new champion");
                Same("Ann Bob", string.Join(" ", history.Champions().Select(c => c.Name)), "both are seeded");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Champions_are_seeded_by_average_game_winnings()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                File.WriteAllText(path, "Eve\t1\tno\tno\t1\t4500\r\nAnn\t3\tno\tno\t2\t9000\r\nDee\t2\tyes\tno\t0\t0\r\n" +
                    "Bob\t6\tno\tno\t5\t30000\r\nCy\t1\tyes\tyes\t1\t4500\r\nFay\t1\tno\tno\t1\t0\r\n");
                IList<HistoryEntry> seeds = ContestantHistory.Load(path).Champions();
                Same("Bob Ann Cy Eve Fay", string.Join(" ", seeds.Select(c => c.Name)), "average, then wins, then name");
                Same("6000 4500 4500 4500 0", string.Join(" ", seeds.Select(c => c.AverageWinnings)), "averages");
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Only_champions_have_a_win_on_record_for_the_tournament()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "contestants.txt");
                File.WriteAllText(path, "Eve\t1\tno\tno\t1\t4500\r\nDee\t2\tyes\tno\t0\t0\r\nOld\t2\tno\tno\r\n");
                ContestantHistory history = ContestantHistory.Load(path);
                Same("Dee Old Zed", string.Join(" ", history.WithoutWins(new[] { "eve", "Dee", "Old", "Zed" })), "no win on record");
                Same(0, history.WithoutWins(new[] { " Eve " }).Count, "a champion");
            }
            finally { Directory.Delete(folder, true); }
        }

        // ---- The Tournament of Champions ----

        public static void Semifinal_keeps_no_money()
        {
            Clock = new FakeTime();
            GameSession s = Show(Clock, ShowKind.Semifinal);
            False(s.Setup.KeepsMoney, "setup");
            s.StartFirstRound();
            for (int number = 1; number <= 3; number++)
            {
                InTheRedRound round = s.Red;
                False(round.KeepsMoney, "round " + number);
                True(round.Announce(), "announce");
                Clock.Add(2);
                True(round.CurrentValue == 0 && round.AnnouncedValue == 0 && round.ValueAtStake == 0, "no value in round " + number);
                round.PlayQuestion(); round.Answer(round.Question.CorrectIndex);
                True(round.WasCorrect.Value, "correct");
                False(s.OverrideMoney(s.Contestants[4], 500) || s.Do("set-money", 4, 500), "money cannot be overridden");
                PlayRound(s, s.Contestants[number - 1]);
            }
            Same(0, s.Contestants.Sum(c => c.Money), "nobody has money");
            Same(null, s.UpperBracketFirst, "nobody has the most money");
            False(s.StartUpperBracket(), "needs the coin toss");
            HostStep step = new ShowDirector(s).CurrentStep();
            Has(step.Prompt, "toss a coin"); False(step.Prompt.Contains("¥"), "no amounts: " + step.Prompt);
            Same(3, step.Options.Count, "two players and the toss by the program");
            True(s.StartUpperBracket(s.Contestants[4]) && s.Bracket.NextController == s.Contestants[4], "the toss winner goes first");
        }

        public static void Semifinal_pays_its_prizes_and_names_a_semifinal_winner()
        {
            GameSession s = Ended(ShowKind.Semifinal, 70000, 25);
            Same("1000 1000 2000 0 1500", string.Join(" ", s.Results().Select(r => r.Cash)), "prizes");
            Same(0, s.Contestants.Sum(c => c.Money), "no money");
            HostStep step = new ShowDirector(s).CurrentStep();
            Has(step.Title, "Semifinal winner: P4");
            Has(step.Details, "P4: Wins the semifinal and goes to the championship.", "P5: Lost the Lower Bracket Final. Wins ¥1,500.");
        }

        public static void Championship_keeps_money_and_pays_the_jackpot_and_the_scores()
        {
            GameSession s = Ended(ShowKind.Championship, 70000, 25);
            Same("250 500 1000 0 0", string.Join(" ", s.Contestants.Select(c => c.Money)), "money is earned");
            Same("2500 2500 6000 70000 5000", string.Join(" ", s.Results().Select(r => r.Cash)), "prizes");
            s = Ended(ShowKind.Championship, 70000, 25, winner: 2, money: new[] { 250, 500, 1000, 3000, 700 });
            Same("2500 2500 71000 8000 5000", string.Join(" ", s.Results().Select(r => r.Cash)), "the winner wins the jackpot and their score");
            Has(new ShowDirector(s).CurrentStep().Title, "Tournament of Champions winner: P3");

            s = Show(new FakeTime(), ShowKind.Championship); s.Do("first-round"); s.Do("announce");
            Same(250, s.Red.AnnouncedValue, "questions have their value");
            True(s.Do("set-money", 0, 500) && s.Contestants[0].Money == 500, "money can be corrected");
        }

        public static void Tournament_show_with_a_champion_is_refused()
        {
            foreach (ShowKind kind in new[] { ShowKind.Semifinal, ShowKind.Championship })
            {
                bool refused = false;
                try { Show(new FakeTime(), kind, champion: 2, wins: 3); } catch (ArgumentException) { refused = true; }
                True(refused, kind + " with a champion");
                Show(new FakeTime(), kind);
            }
            Show(new FakeTime(), champion: 2, wins: 3);
            foreach (bool jackpot in new[] { true, false })
            {
                bool refused = false;
                try { Show(new FakeTime(), jackpot: jackpot ? -1 : 0, crowned: jackpot ? 0 : -1); } catch (ArgumentException) { refused = true; }
                True(refused, "negative " + (jackpot ? "jackpot" : "champions"));
            }
        }

        public static void Results_file_has_the_jackpot_but_no_money_for_a_semifinal()
        {
            string folder = TempFolder();
            try
            {
                GameSession s = Ended(jackpot: 52000, crowned: 7);
                string text = File.ReadAllText(ResultsFile.Write(folder, s, new DateTime(2026, 1, 2, 3, 4, 5), new string[0]));
                Has(text, "Champion: P4", "The Jet Set Jackpot", "¥1,000 from P3", "now ¥53,000", "8 of 25", "Money at the end of the game", "P3: ¥1,000");
                s = Ended(ShowKind.Semifinal, 52000, 25);
                text = File.ReadAllText(ResultsFile.Write(folder, s, new DateTime(2026, 1, 2, 3, 4, 6), new string[0]));
                Has(text, "Semifinal winner: P4", "P3: Lost the Grand Final. Wins ¥2,000.");
                False(text.Contains("Money at the end") || text.Contains("Jet Set Jackpot") || text.Contains("¥0"), "no money and no jackpot: " + text);
                s = Ended(ShowKind.Championship, 52000, 25);
                text = File.ReadAllText(ResultsFile.Write(folder, s, new DateTime(2026, 1, 2, 3, 4, 7), new string[0]));
                Has(text, "Tournament of Champions winner: P4", "The Jet Set Jackpot of ¥52,000 goes to P4.", "the two Grand Final players win theirs");
            }
            finally { Directory.Delete(folder, true); }
        }

        // ---- The host's words ----

        public static void Play_or_pass_prompt_gives_the_value_and_the_topic()
        {
            var questions = new QuestionSet();
            foreach (QuestionSlot slot in LoadedQuestions().Slots)
                questions.Slots.First(q => q.FileName == slot.FileName).Question = slot.Kind != QuestionKind.InTheRed ? slot.Question
                    : new Question("Topic " + slot.FileName, slot.Question.Text, slot.Question.Choices, slot.Question.CorrectIndex, slot.Question.Clue);
            var time = new FakeTime();
            GameSession s = new GameSession(new ShowSetup { Contestants = Five(), Questions = questions }, time);
            var director = new ShowDirector(s);
            s.Do("first-round");
            Has(director.CurrentStep().Main.Text, "¥250", "P1");
            s.Do("announce"); s.Do("play"); s.Do("answer", s.Red.Question.CorrectIndex);
            time.Add(31); s.Do("announce");
            string prompt = director.CurrentStep().Prompt;
            Has(prompt, "P2", "Topic R1-Q02.txt", "¥500", "play or pass");
            True(prompt.IndexOf("¥500") < prompt.IndexOf("play or pass") && prompt.IndexOf("Topic R1") < prompt.IndexOf("play or pass"), "before the decision: " + prompt);
            Same(5, director.CurrentStep().Options.Count, "play, or pass to one of four");
        }

        public static void Semifinal_rounds_never_mention_yen()
        {
            int decisions = 0;
            for (int seed = 0; seed < 20; seed++)
            {
                var time = new FakeTime(); var random = new Random(seed);
                GameSession s = Show(time, ShowKind.Semifinal);
                var director = new ShowDirector(s); var log = new List<string>();
                s.Logged += log.Add;
                while (s.Phase == ShowPhase.Opening || s.Phase == ShowPhase.InTheRed)
                {
                    HostStep step = director.CurrentStep();
                    string text = step.Title + "|" + step.Prompt + "|" + step.Details + "|" + (step.Main == null ? "" : step.Main.Text) + "|" +
                        string.Join("|", step.Options.Select(o => o.Text));
                    False(text.Contains("¥"), "seed " + seed + ": " + text);
                    if (s.Red != null && s.Red.State == RedState.Deciding) { decisions++; Has(step.Prompt, s.Red.Question.Topic, "play or pass"); }
                    RandomStep(s, director, random, time);
                    time.Add(random.NextDouble() * 2);
                }
                False(log.Any(line => line.Contains("¥")), "seed " + seed + ": " + log.FirstOrDefault(line => line.Contains("¥")));
            }
            True(decisions > 100, "the play or pass prompt was seen");
        }

        // ---- Tournament shows and champions in a show that was cut off ----

        public static void Cut_off_semifinal_is_rebuilt_as_a_semifinal()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "show.txt");
                foreach (int seed in new[] { 1, 2, 3 })
                {
                    var time = new FakeTime(); var random = new Random(seed);
                    GameSession s = Show(time, ShowKind.Semifinal, 61250, 25);
                    using (ShowJournal journal = ShowJournal.Start(path, s.Setup))
                    {
                        journal.Follow(s);
                        var director = new ShowDirector(s);
                        for (int steps = seed * 150; steps > 0 && s.Phase != ShowPhase.Finished; steps--) { RandomStep(s, director, random, time); time.Add(1); }
                        s.Do("set-show-clock", 2000);
                        if (s.Stage != null) s.Do("pause");
                    }
                    SavedShow saved = ShowJournal.Read(path);
                    True(saved.Setup.Kind == ShowKind.Semifinal && saved.Setup.Jackpot == 61250 && saved.Setup.ChampionsCrowned == 25, "kind, jackpot and champions");
                    ShowJournal continued;
                    GameSession again = saved.Resume(DateTime.UtcNow, out continued);
                    using (continued)
                    {
                        Same(Picture(s), Picture(again), "seed " + seed);
                        False(again.Setup.KeepsMoney || again.Do("set-money", 0, 100), "still no money");
                        Same(0, again.Contestants.Sum(c => c.Money), "money");
                        Same(string.Join("|", s.Results().Select(r => r.Describe())), string.Join("|", again.Results().Select(r => r.Describe())), "results");
                    }
                }
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Cut_off_show_keeps_the_champions_wins_and_the_jackpot()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "show.txt");
                var time = new FakeTime(); var random = new Random(4);
                GameSession s = Show(time, ShowKind.Regular, 53250, 9, 1, 3, 12500);
                using (ShowJournal journal = ShowJournal.Start(path, s.Setup))
                {
                    journal.Follow(s);
                    var director = new ShowDirector(s);
                    while (s.Phase != ShowPhase.Finished) { RandomStep(s, director, random, time); time.Add(1); }
                }
                SavedShow saved = ShowJournal.Read(path);
                True(saved.Setup.Kind == ShowKind.Regular && saved.Setup.Jackpot == 53250 && saved.Setup.ChampionsCrowned == 9, "kind, jackpot and champions");
                Same("0/0 3/12500 0/0 0/0 0/0", string.Join(" ", saved.Setup.Contestants.Select(c => c.PreviousWins + "/" + c.PreviousWinnings)), "wins and winnings");
                True(saved.Setup.Contestants[1].IsChampion && saved.Setup.Contestants.Count(c => c.IsChampion) == 1, "champion");
                ShowJournal continued;
                GameSession again = saved.Resume(DateTime.UtcNow, out continued);
                using (continued)
                {
                    Same(Picture(s), Picture(again), "the show");
                    Same(string.Join("|", s.Results().Select(r => r.Describe() + r.Wins + r.Winnings + r.Cash)),
                        string.Join("|", again.Results().Select(r => r.Describe() + r.Wins + r.Winnings + r.Cash)), "results");
                    True(again.JackpotAfter == s.JackpotAfter && again.ChampionsAfter == s.ChampionsAfter && again.FinalLoser.Name == s.FinalLoser.Name, "jackpot");
                    Same(53250 + s.FinalLoser.Money, again.JackpotAfter, "from the saved jackpot");
                }
            }
            finally { Directory.Delete(folder, true); }
        }

        public static void Show_saved_by_the_previous_version_resumes_as_a_regular_show()
        {
            string folder = TempFolder();
            try
            {
                string path = Path.Combine(folder, "show.txt");
                var time = new FakeTime();
                GameSession s = Show(time, champion: 2);
                using (ShowJournal journal = ShowJournal.Start(path, s.Setup))
                {
                    journal.Follow(s);
                    s.Do("start-show"); s.Do("first-round"); s.Do("announce"); s.Do("play"); s.Do("answer", s.Red.Question.CorrectIndex);
                    s.Do("pause");
                }
                // As version 4.2 wrote it: no kind, jackpot or champions, and five fields for a contestant.
                string[] lines = File.ReadAllText(path).Split('\n');
                string[] old = lines.Where(l => !l.StartsWith("kind\t") && !l.StartsWith("jackpot\t") && !l.StartsWith("champions\t"))
                    .Select(l => l.StartsWith("contestant\t") ? string.Join("\t", l.Split('\t').Take(5)) : l).ToArray();
                Same(lines.Length - 3, old.Length, "three lines are new");
                File.WriteAllText(path, string.Join("\n", old));

                SavedShow saved = ShowJournal.Read(path);
                True(saved.Setup.Kind == ShowKind.Regular && saved.Setup.Jackpot == Rules.StartingJackpot && saved.Setup.ChampionsCrowned == 0, "a regular show of a new season");
                Contestant champion = saved.Setup.Contestants[2];
                True(champion.IsChampion && champion.PreviousWins == 1 && champion.PreviousWinnings == 0, "the champion has one win");
                Same(0, saved.Setup.Contestants.Where(c => !c.IsChampion).Sum(c => c.PreviousWins), "nobody else has any");
                ShowJournal continued;
                GameSession again = saved.Resume(DateTime.UtcNow, out continued);
                using (continued)
                {
                    Same(Picture(s), Picture(again), "the show");
                    True(again.Setup.KeepsMoney && again.Contestants[0].Money == 250 && again.Do("set-money", 0, 300), "money as before");
                }
            }
            finally { Directory.Delete(folder, true); }
        }

        // ---- Complete tournament shows through the host's buttons ----

        public static void Random_tournament_shows_finish_within_the_rules_and_pay_by_the_table()
        {
            for (int seed = 0; seed < 600; seed++)
            {
                var random = new Random(seed); var time = new FakeTime();
                ShowKind kind = seed % 2 == 0 ? ShowKind.Semifinal : ShowKind.Championship;
                int jackpot = 50000 + 250 * random.Next(200);
                GameSession s = Show(time, kind, jackpot, 25, minutes: random.Next(45, 61));
                var director = new ShowDirector(s);
                int steps = 0;
                try
                {
                    while (s.Phase != ShowPhase.Finished)
                    {
                        if (++steps > 3000) throw new Exception("the show never ends");
                        RandomStep(s, director, random, time);
                        if (random.Next(50) == 0) Same(kind == ShowKind.Championship, s.Do("set-money", random.Next(5), 250 * random.Next(20)), "money correction");
                        Check(s);
                        if (kind == ShowKind.Semifinal) Same(0, s.Contestants.Sum(c => c.Money), "money in a semifinal");
                        time.Add(random.NextDouble() * 2);
                    }
                    IList<ContestantResult> results = s.Results();
                    Same("1 1 1 2", string.Join(" ", new[] { Finish.Won, Finish.LostGrandFinal, Finish.LostLowerBracket, Finish.OutInTheRed }
                        .Select(f => results.Count(r => r.Finish == f))), "finishes");
                    Same(kind == ShowKind.Semifinal ? 2 * 1000 + 1500 + 2000
                        : 2 * 2500 + 5000 + 5000 + s.FinalLoser.Money + jackpot + s.Winner.Money, results.Sum(r => r.Cash), "prizes of a " + kind);
                    False(results.Any(r => r.CanReturn || r.StaysChampion || r.Donation != 0), "nobody plays on");
                    True(s.JackpotAfter == jackpot && s.ChampionsAfter == 25, "the jackpot and the champions stay");
                }
                catch (Exception error) { throw new Exception("seed " + seed + " (" + kind + "): " + error.Message, error); }
            }
        }
    }
}
