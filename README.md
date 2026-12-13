# Hide and Panic

A third-person 3D stealth and hide-and-seek game made in **Unity 6.6 (URP)** and **Blender 5.2** for the EC-301 Computer Graphics semester project at NUST College of E&ME, Rawalpindi (Fall 2026).

You are trapped in an abandoned house with a clown that patrols the rooms. Disguise yourself as furniture, find the one real key among five identical ones, and escape through the cellar hatch before the clown catches you.

| | |
|---|---|
| ![Main menu](Docs/screenshots/menu.jpg) | ![Disguised as a chair](Docs/screenshots/disguise.jpg) |
| ![Seeker torch](Docs/screenshots/seeker_torch.jpg) | ![Picking up a key](Docs/screenshots/key.jpg) |

## Team

| Name | CMS ID | Main work |
|---|---|---|
| Muhammad Mohsin Khan | 505636 | Blender props, Mixamo characters and animations, sound effects, assets log |
| Shammas Nasir | 519469 | Unity scenes and scripting, seeker AI, UI, lighting and fog, house, keys and hatch |

Course Instructor: Dr Mehwish Naseer. Lab Engineer: LE Umair Khalil.

## Links

- **Windows build:** https://drive.google.com/file/d/1pExzLruauQroHoo9RZ2RBFXIdHbvTVmg/view?usp=sharing
- **Demo video:** https://drive.google.com/file/d/1YE7Nt0R4QAGD2lTS7JMPCwh-0dmOz-M3/view?usp=sharing
- **Full Unity project (with all assets):** https://drive.google.com/file/d/1a9-EzbRiSwi1he42n36bRrpT5J8gPKo2/view?usp=sharing
- **Report:** [Docs/Report.pdf](Docs/Report.pdf)

## How to play

| Key | Action |
|---|---|
| `W A S D` | Move |
| Mouse | Look around |
| `Shift` | Sprint (faster, but the clown can hear you) |
| `E` | Disguise near a prop / pick up a key / use the hatch |

- A disguise lasts 8 seconds, you get 5 per round, and there is a 5 second cooldown. It only works while you stand still.
- Five keys glow in different rooms. Only one opens the hatch; a wrong key snaps in the lock.
- Open the hatch to win. If the clown catches you, you lose.

## Features

- **Seeker AI:** a NavMesh agent driven by a four-state machine (Patrol, Investigate, Chase, Return), with a sweeping vision cone, three line-of-sight raycasts, a close-range sense radius, hearing of sprint footsteps, and a 0 to 100 detection meter.
- **Disguise system:** copies the nearest prop onto the player, with limited uses, a time limit and a cooldown.
- **Atmosphere:** exponential fog, warm and cold point lights, Perlin-noise flickering lamps, a shadow-casting torch on the seeker, and reactive audio.
- **Game flow:** main menu with a How to Play panel, HUD, detection bar, win and lose screens, restart.

## Project structure

```
Assets/
  Scripts/      13 C# scripts (player, camera, disguise, seeker AI, game flow, UI, audio)
  Scenes/       MainMenu and Game
  Models/       House, props, keys and hatch (FBX exported from Blender)
  Animations/   Animator controllers for the player and the seeker
  Materials/    URP Lit materials
  Prefabs/      Disguise prop prefab
  Font/         Nosifer font and its TextMeshPro SDF asset
Blender/        Source .blend files for the house, props, key and hatch
Docs/           Report and screenshots
```

## Opening the project

1. Install **Unity 6.6 (6000.6.10f1)** or a newer Unity 6 version.
2. Clone this repository and open the folder in Unity Hub.
3. Open `Assets/Scenes/MainMenu` and press Play.

**Note:** this repository leaves out the third-party assets that may not be shared publicly (see below). Without them the characters, sounds and wall and floor textures will be missing. To run the full game, download the complete project from the Drive link above, or put the original files back in the same folders with the same names. The `.meta` files are kept, so every reference reconnects automatically.

## Third-party assets (not included in this repository)

| Asset | Source |
|---|---|
| Player "Remy" and seeker "Whiteclown N Hallin", with Idle, Walk, Run and Look Around animations (`Assets/Models/Characters`, their textures in `Assets/Textures`) | [Adobe Mixamo](https://www.mixamo.com) |
| Ambience, footsteps, scream, chase music, UI click, win sound (`Assets/Audio`) | [Epidemic Sound](https://www.epidemicsound.com) |
| Wall and floor textures (`TEX_WALL.png`, `TEX_FLOOR.jpg`) | Image search, source unverified |

The **Nosifer** font is included under the SIL Open Font License 1.1 (see `Assets/Font/OFL.txt`).

## Use of AI assistance

Claude (Anthropic) was used as a tutor throughout the project: it helped plan the work, drafted the C# and Blender Python scripts in small steps, and helped debug errors. The team built the scenes, set up every component, tuned the values through play testing and fixed the problems found. See Section 8 of the report for details.
