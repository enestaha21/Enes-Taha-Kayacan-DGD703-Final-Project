# Enes-Taha-Kayacan-DGD703-Final-Project
# Core Sentinel

> A 3D 360-degree auto-firing turret defense prototype focused on a responsive, juicy sci-fi user interface.

Name: Enes Taha Kayacan · Student No: 240404010 · GitHub: enestaha21  
Unity version: 6000.6.7f1  
Figma board: https://www.figma.com/design/irLDzXL7GC83Qw6SzU4YhM/UI_Plan?node-id=0-1&t=xlQxGAskDPs1nIgk-1   

## 1. Concept
Core Sentinel is a 3D top-down 360-degree turret defense game. The player controls a central defense turret that automatically fires while aiming toward the cursor to stop incoming waves of robots. The goal is to survive three escalating waves—culminating in a final boss—without letting the turret's health drop to zero.

## 2. Core Mechanic
- **The player:** Rotates a central 3D turret 360° using the mouse while it fires automatically at approaching robots.
  - **Wave 1 (15s):** 1 robot type (Standard Bot).
  - **Wave 2 (20s):** 2 robot types (Standard + Fast Bot).
  - **Wave 3 (30s):** 3 robot types (Standard + Fast + Heavy) + 1 Boss.
- **Win when:** All 3 waves and the final Boss are defeated.
- **Lose when:** Turret HP reaches 0.

## 3. Controls
| Key / Input | Action |
|-------------|--------|
| Mouse Move  | Aim 360° (Auto-fire) |
| ESC         | Pause / Resume |

## 4. UI Vision
- **Feel:** Crisp, tactical sci-fi with snappy, punchy feedback so every hit, wave change, and button click feels responsive.
- **Inspirations:** *Brotato* (clear wave timer and compact top HUD), *Risk of Rain 2* (clean dark panels and boss health bar), and *Helldivers 2* (high-contrast sci-fi button borders).
- **Player Clarity:** At a glance, the player can read current Wave (1–3), remaining wave time, turret HP bar, score, and the Boss HP bar during Wave 3 without losing focus on the center turret.

## 5. Style Guide
| Element | Specification |
|---------|---------------|
| Font(s) | Orbitron (titles & numbers), Exo 2 (body & buttons) |
| Colours | #0F172A (dark navy background), #1E293B (panels), #38BDF8 (cyan primary buttons/accents), #F43F5E (danger/HP/boss), #F8FAFC (text) |
| Button style | Rounded corners (10px), 9-sliced panel, thin cyan glowing border |
| Reference resolution | 1920 × 1080, Match 0.5 |

## 6. Project Structure
Assets/
Scenes/    Splash, MainMenu, Game
Scripts/
Art/UI/
Fonts/
Prefabs/

## 7. Screen List
| # | Screen | What's on it | Goes to | Status |
|---|--------|--------------|---------|--------|
| 1 | Splash | Logo, loading bar | Main Menu (auto) | Wireframed |
| 2 | Main Menu | Title, Play, Settings, Quit | Game, Settings | In Unity |
| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Wireframed |
| 4 | Game HUD | Score, Wave (1-3), Timer, Turret HP, Boss HP, Pause button | Pause, Game Over / Win | Wireframed |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Wireframed |
| 6 | Game Over / Win | Victory/Defeat result, final score, Restart, Main Menu | Game, Main Menu | Wireframed |


## 8. Juice List
| # | Where | Effect | Trigger | DOTween | Status |
|---|-------|--------|---------|---------|--------|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Main Menu title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash loading bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Planned |
| 4 | Score & Wave text | Pop | Score / Wave changes | DOPunchScale | Planned |
| 5 | Turret HP bar | Shake | Turret takes damage | DOShakePosition | Planned |
| 6 | Settings / Game Over panel | Scale in + fade | Panel opens / Game ends | DOScale, DOFade | Planned |

## 9. Playtest
- **Tester:** Selman Erdoğdu
- **What confused them:** They were not sure at first if the Settings panel could also be opened from the Pause menu.
- **What they liked:** They liked the smooth DOTween button animations and the clean sci-fi color palette.
- **What I changed after the test:** I added a Settings button to the Pause menu and adjusted the panel animation speed.

## 10. AI Use
- Gemini: Used for GDD structure, UI planning, Screen Flow and Wireframe visuals.

## 11. Credits & Licences
- DOTween (HOTween v2) – Demigiant (Unity Asset Store, Free)
- [Add font, icon, and audio links/licences here as you add them]

