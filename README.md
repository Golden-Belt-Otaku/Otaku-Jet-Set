# Otaku-Jet-Set
Trivia Game where winners can stay on and play on

## C# version

`Otaku Jet Set CSharp` is the current game: C#, WinForms and .NET Framework 4.8.1. `Otaku Jet Set` is the original VB version.

Open `Otaku Jet Set.slnx` in Visual Studio, set **Otaku Jet Set CSharp** as the startup project and press F5. No packages are needed. To run it on another PC, copy `Otaku Jet Set.exe` and `Otaku Jet Set.exe.config` from `Otaku Jet Set CSharp/bin/Release`.

### Before the show

1. Enter five contestants, or load a text file with one name on each line. Mark the current champion.
2. Choose the show length, 45 to 60 minutes. 60 minutes gives a 12-minute Grand Final, first to five. Anything shorter gives 8 minutes, first to three.
3. Open **Question files** and import the folder with the 86 files. `Sample Questions` is a placeholder set for practice.
4. Shuffle the Grand Final orders, so that a returning champion does not know them.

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
| A-D | The contestant's answer |
| Ctrl+Z | Take back the last ruling or choice |
| P | Pause or resume the game clocks (the show clock keeps going) |
| F11 | Audience screen, full screen or window |

**Override scores** changes money, points, who is in the red, the clocks, and the Grand Final winner. The audience screen opens on the second display if there is one.

Appearances are remembered in `%APPDATA%\Otaku Jet Set\contestants.txt` when a show finishes.

### Tests

Build and run `Otaku Jet Set CSharp Tests`. It checks the rules and plays 2,000 random shows.
