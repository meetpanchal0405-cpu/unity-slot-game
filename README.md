# Lucky Reels — Unity Slot Game

A 3-reel slot machine game built in Unity for a Unity Developer
assignment. The whole game (canvas, reels, UI) is built in code at
runtime, so it runs with **zero manual scene setup**: open the
project, open the scene, press Play.

## How to run

1. Open this folder as a project in **Unity 2022.3 LTS** (or newer).
   Unity will generate the remaining ProjectSettings/Library files on
   first open — that is normal.
2. Open `Assets/Scenes/MainScene.unity`.
3. Press **Play**.

No prefabs to drag, no references to wire: `GameBootstrap` creates
everything when the scene loads.

## Controls

| Action | Input |
| --- | --- |
| Spin | **SPIN** button or **Space** key |
| Change bet | **+** / **−** buttons (10–100 coins) |

You start with 1,000 coins. If you run out, the balance refills to
1,000 so the game never dead-ends during testing.

## Features

- **Winning logic** — you win when all three reels land on the same
  symbol on the centre payline.
- **Smooth reel animation** — reels scroll with an ease-out curve and
  stop left-to-right with a stagger, like a real machine.
- **Clean symbol display** — seven colour-coded symbols, always
  aligned on the payline.
- **RNG outcomes** — results are drawn first from a seeded
  `System.Random` with per-symbol weights (rare symbols land less
  often), then the reels animate to the drawn result. Fair and
  unpredictable.
- **Payouts** — see the table below; wins flash the payline cells.
- **Bonus feature (WILD + free spins)** — WILD substitutes for any
  symbol. A win that uses a WILD awards **1 free spin**; three WILDs
  pay the top prize and award **3 free spins**. Free spins do not
  deduct from the balance.

## Payout table (three of a kind)

| Symbol | Pays (× bet) | Weight (frequency) |
| --- | ---: | ---: |
| Cherry | 5 | 30 |
| Lemon | 8 | 26 |
| Bell | 12 | 20 |
| Star | 20 | 14 |
| Diamond | 40 | 7 |
| Seven (7) | 100 | 2 |
| Wild | 150 | 1 |

Weights and multipliers live in `Assets/Scripts/SymbolData.cs` —
change one number to rebalance the game.

## Code structure

Object-oriented, one responsibility per class, all in
`Assets/Scripts/` under the `SlotGame` namespace:

| File | Responsibility |
| --- | --- |
| `GameBootstrap.cs` | Entry point; builds canvas, background, payline, reels and wires everything together |
| `SlotMachine.cs` | Game state (balance, bet, free spins), RNG draw, spin flow |
| `Reel.cs` | One reel: scrolling symbol strip, ease-out spin animation, win highlight |
| `PayoutTable.cs` | Pure win evaluation (three-of-a-kind, WILD rules, free spins) — no Unity dependencies |
| `SymbolData.cs` | Symbol definitions: name, colours, weight, payout |
| `UIManager.cs` | Labels and buttons; listens to `SlotMachine` events |

Logic and presentation are separated: `SlotMachine` raises events,
`UIManager` only displays them, and `PayoutTable` can be unit-tested
without Unity.

## Note on assets

The assignment's provided art assets could not be downloaded while
this project was prepared, so symbols are drawn as clean coloured
cells with text glyphs generated in code. To use sprite artwork
instead, add the sprites to `Assets/` and swap the cell background/
label in `Reel.AssignCell` for the sprite — no other code changes
are needed.
