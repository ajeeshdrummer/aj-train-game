# AJ Train Game for Windows

A small Windows program that opens the train game at https://www.ajkl.bar/train-game in its own window, with no browser address bar, no tabs and no menus. It is meant to feel like a game, not like a website.

It always loads the live page, so anything changed on the site reaches the program with no new download.

## Download and run

1. Download `AJTrainGame.exe` from the [latest release](https://github.com/ajeeshdrummer/aj-train-game/releases/latest/download/AJTrainGame.exe).
2. Press Enter on the downloaded file.
3. Windows shows a blue "Windows protected your PC" box because the program is not signed. Choose "More info", then "Run anyway". (If your copy of Windows does not show that box, skip this step.)
4. The game window opens with focus already inside the game. Press Enter or Space on the game's own buttons as usual.

The first run unpacks the game files into `%LOCALAPPDATA%\AJTrainGame\app\1.0.0\` and starts them. Later runs skip that step.

## What it needs

- 64-bit Windows 10 or Windows 11.
- The Microsoft Edge WebView2 Runtime. Windows 11 already has it, and most updated Windows 10 machines do too. If it is missing, the program says so in a message you can read with a screen reader and offers to open Microsoft's download page. It never shows a silent blank window.

## How it behaves

- One window, titled "AJ Train Game", with no other chrome.
- Window size, position and maximised state are remembered in `%LOCALAPPDATA%\AJTrainGame\window.txt` and restored on the next run, but only if the saved position is still on a screen.
- Accessibility is left alone: the page's own accessibility tree is exposed to screen readers exactly as in Edge, and the program does not intercept the page's keys. NVDA reads the game as it does in a browser.
- Escape does not close the window. Alt+F4 closes it normally.
- Ctrl+R reloads the page if it ever fails to load. Ctrl+plus and Ctrl+minus still zoom.
- If the page cannot be reached, the program says so and offers Retry instead of leaving a blank page.

## Offline copy (not used yet)

If a folder named `game` containing `index.html` sits next to the program files, the program loads that local copy instead of the live site. Nothing ships with such a folder today; it is there so an offline build can be dropped in later without changing the code.

## How it is built

Two projects, both .NET Framework 4.8, built with the .NET SDK:

- `src/AJTrainGameApp`: the real program. A WinForms window hosting a WebView2 control (`Microsoft.Web.WebView2`), forced to x64, with the WebView2 native loader copied next to the exe.
- `src/AJTrainGameLauncher`: a tiny launcher that carries the app folder inside itself as an embedded zip. It unpacks once into `%LOCALAPPDATA%\AJTrainGame\app\<version>\` and starts the app. That is what makes the download a single `.exe` instead of a folder.

Run `./build.sh` to produce `dist/AJTrainGame.exe`.

## Honest notes

- The executable is unsigned, so Windows will warn on first run.
- It was cross-built on Linux. The code compiles and the packaging is checked, but it has not been run on a Windows machine yet, so the first real run is the first real test.
- Sound and game logic belong to the website; this program only hosts the page.
