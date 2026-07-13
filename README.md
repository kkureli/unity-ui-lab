# Unity UI Lab (Beginner)

Practice mobile-style UI flow in Unity:

**Main Menu → Play (HUD) → Pause → Resume / Restart / Main Menu**

## How to run

1. Unity Hub → **Add** this folder
2. Open with Unity 6
3. Press **Play**

## Controls

- **Play** button: enter game HUD
- **Pause** button or **Esc**: pause overlay (`Time.timeScale = 0`)
- **Space**: +1 score (fake gameplay so HUD updates)
- **Resume / Restart / Main Menu** from pause

## What you learn

| Concept | Where |
|---|---|
| Screen / panel flow | `ScreenFlowController` |
| Canvas + Buttons | `UiLabBootstrap` |
| Pause with `timeScale` | Pause overlay |
| Event wiring | `Button.onClick.AddListener` |

React analogy: panels ≈ routes/screens; `Show(screen)` ≈ setting current route.

## Notes

- Beginner learning project for portfolio / CV while learning Unity
- No commercial game content — UI/UX engineering practice
