![Ten doors, one of them talking](docs/img/hero.jpg)

# What Did I Come In Here For?

You walked into Nana's kitchen and forgot why. Now you're in the Bureau of Forgotten Reasons with a talking doorknob called Handel, and there are ten locked rooms between you and the reason.

A comedy escape-room game: ten rooms, seventy puzzles, one story, and a speedrun mode for afterwards.

**[Play it in your browser](https://nearbycoder.github.io/what-did-i-come-in-here-for/play/)** · **[Website](https://nearbycoder.github.io/what-did-i-come-in-here-for/)** · **[Downloads](https://github.com/nearbycoder/what-did-i-come-in-here-for/releases/latest)** (Mac, Windows, Linux, Android, iOS) · **[Cheat sheet PDF](https://nearbycoder.github.io/what-did-i-come-in-here-for/cheat-sheet.pdf)**

![Six of the rooms](docs/img/rooms.jpg)

## Playing

| | Mouse and keyboard | Touch | Gamepad |
| --- | --- | --- | --- |
| Walk | WASD or arrows, Shift to hurry | drag on the left | left stick |
| Look | mouse | drag on the right | right stick |
| Use | click or E | tap (tapping something far away walks you to it) | A |
| Step back | right click, Q or Esc | Step back button | B |
| Hint / notebook | H / N | buttons, top right | Y / X |

Every puzzle has three hints: a nudge, a proper clue, and the answer. They cost one, two and five minutes. Everything you read is copied into the notebook. Progress saves by itself.

**Story** always has the same answers. **Shuffled** and **daily** runs rebuild every code, clue and culprit from a seed, so the second playthrough is a new game.

## Building it

You need Unity **7000.0.0b2** (with the modules for whichever platforms you want), Python 3 with `numpy` and `Pillow`, and `ffmpeg` if you're touching the audio. The generated models, textures and sounds are checked in, so you can just open `game/` and press Play.

```sh
tools/dev.sh                 # Mac development player
tools/bot.sh -seeds 3        # a robot finishes every room, with real clicks, on 3 different seeds
tools/shots.sh out -room 4   # photograph a room and all its close-ups
tools/ui.sh out              # photograph every menu and HUD state
audio/voice/record.sh        # record any new or changed dialogue
tools/guide.sh               # regenerate the cheat sheet from the game's own answers
tools/release.sh             # every platform, zipped, with checksums
python3 tools/site.py        # assemble the website into dist/site
tools/publish.sh             # ...and put it on GitHub Pages
```

## How it's put together

- **Rooms** are one C# file each in [`game/Assets/Scripts/Rooms`](game/Assets/Scripts/Rooms), built from code when you walk in. A room's state is an ordered log of things that have happened, and loading a save replays the log.
- **Puzzles** are generated from a seed and checked by brute force, so each has exactly one answer (or accepts any valid one).
- **The bot** plays through real colliders and line of sight. If it can't see a thing or reach it, the test fails.
- **Models** are Python scripts for [Angelo](https://angelo.studio), in [`art/angelo`](art/angelo). Textures are Python too.
- **Music and sound** are arithmetic: [`audio/`](audio) synthesises twelve tracks and 57 effects with numpy. Every room's music hides the same waltz.
- **Voices** are AI-generated, on one laptop. [`audio/voice`](audio/voice) reads every line out of the source, casts each character from a written description with [Qwen3-TTS](https://github.com/QwenLM/Qwen3-TTS), records it, listens back with Whisper and redoes the ones that came out wrong. Nobody real was cloned.
- **The cheat sheet** is typeset from the hints and answers the game exports, so it can't disagree with the game.

There's more in [docs/DESIGN.md](docs/DESIGN.md), including the entire plot.

## Licence

[MIT](LICENSE). Fonts and Unity's packages have their own licences, listed in [THIRD_PARTY.md](THIRD_PARTY.md).
