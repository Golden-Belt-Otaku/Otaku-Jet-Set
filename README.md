# Otaku-Jet-Set
Trivia Game where winners can stay on and play on

## C# version

`Otaku Jet Set CSharp` is the current game: C#, WinForms and .NET Framework 4.8.1.

Open `Otaku Jet Set.slnx` in Visual Studio, set **Otaku Jet Set CSharp** as the startup project and press F5. No packages are needed. To run it on another PC, copy `Otaku Jet Set.exe` and `Otaku Jet Set.exe.config` from `Otaku Jet Set CSharp/bin/Release`, or build in Release and compile `Otaku Jet Set Setup.iss` with Inno Setup. To take the past appearances along, also copy `%APPDATA%\Otaku Jet Set\contestants.txt`.

### Before the show

1. Enter five contestants, or load a text file with one name on each line. Mark the current champion.
2. Choose the show length, 45 to 60 minutes. 55 minutes or more gives a 12-minute Grand Final, first to five. Anything shorter gives 8 minutes, first to three.
3. Open **Question files** and import the folder with the 86 files. `Sample Questions` is a placeholder set for practice. Importing a folder replaces all the questions that were loaded before.
4. Shuffle the Grand Final orders, so that a returning champion does not know them.
5. For practice, tick **Rehearsal**. Nothing is saved then.
6. Set the projector to **Extend** (Windows+P), not Duplicate: the host screen shows the answers.

**Open the show** starts the show clock and plays the theme. Press it when the panel begins.

### The 86 question files

**Create blank files** writes all 86 with the right names, ready to fill in with Notepad.

| Files | Count |
| --- | --- |
| `R1-Q01.txt` to `R3-Q15.txt` | 45, In the Red |
| `Upper-Q1.txt` to `Upper-Q7.txt` | 7, Upper Bracket Final |
| `Lower-Q1.txt` to `Lower-Q7.txt` | 7, Lower Bracket Final |
| `Final-T1-English.txt`, `-Japanese`, `-Third`, to `Final-T9-...` | 27, Grand Final |

Every line has a fixed position. Leave unused question lines blank.

| Line | In the Red and Grand Final | Bracket finals |
| --- | --- | --- |
| 1 | Topic | Topic |
| 2-4 | Question | Question |
| 5-6 | Answers A and B | The two choices (Before and After, or two dates) |
| 7 | Answer C | The correct choice, copied exactly |
| 8 | Answer D | |
| 9 | The correct answer, copied exactly | |
| 10 | Grand Final only: the clue to the topic | |

The clue is needed in one language only; if several files have one, the English clue is used. Save the files as UTF-8.

### During the show

| Key | Action |
| --- | --- |
| Space | The main button |
| 1-9 | The choice buttons, left to right |
| A-D | The contestant's answer, once the answer clock runs. Click an answer to accept it earlier |
| Ctrl+Z | Take back the last ruling or choice, or the step to a part that has not started yet |
| P | Pause or resume the game clocks (the show clock keeps going) |
| F11 | Audience screen, full screen or window |

The first clue starts the Grand Final clock. If less of the show is left than that clock is set to (12 or 8 minutes, or the time set with Override), it starts by itself as soon as the Grand Final opens, or at that moment while the first clue is still waiting. It is then shortened so that the whistle blows with five minutes of the show left, but never to less than one minute; a time set with Override is not shortened. It does not start while the clocks are paused.

**Override scores** changes money, points, who is in the red, the clocks, and the Grand Final winner. **Go back a part**, in the same window, returns to the end of the previous round or final, even after the next one has started. Crowning the champion is the only step that cannot be taken back. The audience screen opens on the second display if there is one.

If the PC or the program stops during a show, start the program again and choose **Resume the unfinished show**. The show clock will have kept running.

### After the show

Press **End Show** to close the program. It has to be clicked; Space does not press it.

The prizes and the course of the show are saved in `Documents\Otaku Jet Set results`.

The three contestants who reach Play or Pass (the bracket finals) cannot play again unless they win the Grand Final. Neither can a defeated champion or anyone who has played three times. The first screen refuses to open a show with them, except in a rehearsal.

Appearances are remembered in `%APPDATA%\Otaku Jet Set\contestants.txt` when a show finishes. Each line has a name, the number of appearances, whether they can return (yes or no) and whether they are the champion (yes or no), separated by tabs. The previous version of the file is `contestants.txt.bak`.

### Tests

Build and run `Otaku Jet Set CSharp Tests`. It checks the rules, plays 2,000 random shows, and resumes shows that were cut off.
