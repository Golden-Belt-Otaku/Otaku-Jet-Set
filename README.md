# Otaku-Jet-Set
Trivia Game where winners can stay on and play on

## C# version

`Otaku Jet Set CSharp` is the current game: C#, WinForms and .NET Framework 4.8.1.

Open `Otaku Jet Set.slnx` in Visual Studio, set **Otaku Jet Set CSharp** as the startup project and press F5. No packages are needed. To run it on another PC, copy `Otaku Jet Set.exe` and `Otaku Jet Set.exe.config` from `Otaku Jet Set CSharp/bin/Release`, or build in Release and compile `Otaku Jet Set Setup.iss` with Inno Setup. To take the past appearances, the champions and the jackpot along, also copy `contestants.txt` and `season.txt` from `%APPDATA%\Otaku Jet Set`.

### Before the show

1. Enter five contestants, or load a text file with one name on each line. Mark the current champion. The champion's shows won and cash won so far are filled in from the record; correct them if they are wrong.
2. Choose the kind of show. A regular show is an ordinary episode. The two tournament kinds are for the Tournament of Champions, described below.
3. Choose the show length, 45 to 60 minutes. The Grand Final clock is 12 minutes for 55 minutes or more, and 8 minutes for anything shorter. Only a 60-minute show plays the Grand Final first to five. Anything shorter is first to three, and its first three questions are in three different languages unless a number guess is missed.
4. Open **Question files** and import the folder with the 86 files. `Sample Questions` is a placeholder set for practice. Importing a folder replaces all the questions that were loaded before.
5. Shuffle the Grand Final orders, so that a returning champion does not know them.
6. For practice, tick **Rehearsal**. Nothing is saved then.
7. Set the projector to **Extend** (Windows+P), not Duplicate: the host screen shows the answers.

**Open the show** starts the show clock and plays the theme. Press it when the panel begins.

### The 86 question files

**Create blank files** writes all 86 with the right names, ready to fill in with Notepad.

| Files | Count |
| --- | --- |
| `R1-Q01.txt` to `R3-Q15.txt` | 45, In the Red |
| `Upper-Q1.txt` to `Upper-Q7.txt` | 7, Upper Bracket Final |
| `Lower-Q1.txt` to `Lower-Q7.txt` | 7, Lower Bracket Final |
| `Final-T1-English.txt`, `-Japanese`, `-Third`, to `Final-T9-...` | 27, Grand Final |

`Upper-Q1` and `Lower-Q1` hold the same question, and so on to 7: the Upper file words it for Before and After, the Lower file for two dates.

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

The three contestants who reach Play or Pass (the bracket finals) cannot play again unless they win the Grand Final. Neither can a defeated champion, a champion who has retired, or anyone who has played three times. The first screen refuses to open a regular show with them, except in a rehearsal.

Appearances are remembered in `%APPDATA%\Otaku Jet Set\contestants.txt` when a regular show finishes. Each line has a name, the number of appearances, whether they can return (yes or no), whether they are the champion (yes or no), the shows they have won and the cash those wins paid, separated by tabs. Lines written by version 4, which end after the champion, are still read. The previous version of the file is `contestants.txt.bak`.

### Prizes

| Who | Prize |
| --- | --- |
| The Grand Final winner | Convention admission and their money from In the Red |
| The other two bracket finalists | ¥2,000 each |
| A challenger eliminated in round 1 or 2 of a third show | ¥1,000 |
| A champion who is defeated or retires | What their wins paid, or ¥5,000 if that is more |

A champion who wins a fifth show retires undefeated, and the next show has no champion. Outside the Tournament of Champions, a player who has won more than ¥50,000 in cash gives the rest to a 501(c)(3) of their choice; the results name the amount. Convention admission is not cash.

### The Jet Set Jackpot and the Tournament of Champions

The jackpot starts at ¥50,000. After every regular show the Grand Final loser's money is added to it, and a new champion is counted. When the 25th champion is crowned the jackpot is frozen. The first screen shows both numbers. They are kept in `%APPDATA%\Otaku Jet Set\season.txt`, two lines that can be corrected in Notepad: `jackpot`, a tab and the amount; `champions`, a tab and the number.

**Champions...** on the first screen lists everybody who has won a show, in the seeding order of the semifinals: the highest average winnings for each show won comes first. Champions from before version 5 have no wins on record. To include them, add their shows won and cash won to the end of their line in `contestants.txt`.

A tournament show has no defending champion, changes nobody's appearances and leaves the jackpot as it is. It opens with contestants who cannot play a regular show. Only champions play in it: the first screen warns about a name that has no show won on record, and can still open the show.

| | Semifinal | Championship |
| --- | --- | --- |
| Money in In the Red | None: the questions have no value, and a coin toss decides who goes first in the Upper Bracket Final | As in a regular show |
| Eliminated in round 1 or 2 | ¥1,000 | ¥2,500 |
| Lower Bracket Final loser | ¥1,500 | ¥5,000 |
| Grand Final loser | ¥2,000 | ¥5,000 and their money |
| Grand Final winner | Goes to the championship | The jackpot and their money |

### Tests

Build and run `Otaku Jet Set CSharp Tests`. It checks the rules, plays 2,000 random shows, and resumes shows that were cut off.

### Releases

Every pull request and every push to `main` is built and tested on GitHub. The installer is compiled there and the MSIX package is packed. To release a version, set it in `Otaku Jet Set CSharp/Properties/AssemblyInfo.cs`, in `Otaku Jet Set Setup.iss` and in `Package/AppxManifest.xml`, then push a tag such as `v5.1`. GitHub builds the installer and the package and puts them in a draft release, which is published by hand.

### The MSIX package

`Otaku Jet Set.msix` holds the same program as the installer, for Windows 10 version 1903 and later. It keeps `contestants.txt` and `season.txt` in `%APPDATA%\Otaku Jet Set`, like the installed program, and removing the package leaves them there.

Windows does not install an unsigned package. A release is signed by SignPath once these are set in the repository settings on GitHub, under Secrets and variables, Actions:

| Kind | Name | Value |
| --- | --- | --- |
| Secret | `SIGNPATH_API_TOKEN` | The API token of a SignPath user who may submit to the project |
| Variable | `SIGNPATH_ORGANIZATION_ID` | The organization ID at SignPath. Signing stays off while it is empty |
| Variable | `SIGNPATH_PROJECT_SLUG` | The slug of the project at SignPath |
| Variable | `SIGNPATH_PUBLISHER` | The subject of the signing certificate, copied exactly from SignPath, such as `CN=...` |
| Variable | `SIGNPATH_SIGNING_POLICY_SLUG` | Only if the signing policy is not called `release-signing` |
| Variable | `SIGNPATH_MSIX_ARTIFACT_CONFIGURATION_SLUG` | Only if the artifact configuration is not called `msix` |

The SignPath project needs an artifact configuration with the slug `msix` and the contents of `Package/signpath-artifact-configuration.xml`. Only a tag is signed. The build then waits up to an hour for an approver to approve the signing request at SignPath, and fails if nobody does. A build of a pull request or of `main` packs the package without signing it.

The package is signed with the publisher in `SIGNPATH_PUBLISHER`. Without the variable, the `Publisher` in `Package/AppxManifest.xml` is used, which SignPath refuses.

To pack it on this PC, build in Release and run `powershell -ExecutionPolicy Bypass -File Build-Msix.ps1`. It needs the Windows SDK. To try the result without signing it, turn on Developer Mode in Windows and run `Add-AppxPackage -Register "Package\bin\Layout\AppxManifest.xml"` in PowerShell. `Get-AppxPackage GoldenBeltOtaku.OtakuJetSet | Remove-AppxPackage` takes it away again. `Package/Make-Logos.ps1` draws the logos in `Package/Assets`.

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

Team roles:

- Committers and reviewers: [Jacob Flax](https://github.com/flaxj)
- Approvers: [Jacob Flax](https://github.com/flaxj)

Privacy policy: this program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.

## License

Otaku Jet Set is released under the [MIT License](LICENSE).
