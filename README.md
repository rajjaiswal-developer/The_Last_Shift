# The Last Shift

A first-person psychological exploration game built in Unity, where atmosphere and discovery matter more than combat or jump scares.

## 🎮 Project Status

**Complete and fully playable.** This was developed solo as my major academic project for my BSc in Information Technology, built over **2–3 months**. Every core system listed below is implemented and working end-to-end — only a few minor bugs remain. **Not yet published** anywhere; this repository is a code/portfolio showcase, not a release.

I used AI-assisted development tools (e.g. GitHub Copilot / Claude) throughout to speed up implementation and keep the codebase clean — used as a productivity aid for writing and debugging logic faster, not as a substitute for the actual game design and engineering decisions, which are my own.

## 📖 Story

You play as **Inspector Raaghav**, called to investigate **Aster Residences** — a sealed, abandoned apartment-hotel — to uncover the truth behind two unresolved cases: the death of **Riya Deshmukh**, a young professional found dead in her hotel room years earlier, and the disappearance of **Aanya Sharma**, an intern who vanished months later under mysterious circumstances.

There's no combat and no voice-over — the story unfolds entirely through environmental exploration, scattered notes and journals, and subtitle-driven internal dialogue as Raaghav reacts to what he finds. Flickering lights, restored power systems, and ambient sound build the tension instead.

### Explorable Areas
- **Lobby Complex** — Reception, Maintenance Room, Basement
- **Hallway Zone**
- **Main Apartment** — including Riya's Room 200

## 🛠 Core Systems Implemented

- **First-person movement & look controls**
- **Interaction system** — doors (single & double), cabinets, chests, drawers, keypad locks
- **Fuse Box Power System** — restores lighting/power and gates progression
- **Key & lock progression** — multiple interlocking key/door/chest mechanics
- **Note & Journal system** — 9 main story notes plus indirect clues, built on a ScriptableObject-based note data structure
- **Subtitle-driven dialogue system** — narrative reactions without voice acting
- **Task/Objective Manager** — auto-updating notebook UI that tracks player progress
- **Flashlight system**
- **Environmental horror event triggers** — scripted scares, light flicker, ambient audio cues
- **Area transition / teleport system** between zones
- **PlayerPrefs-based persistence** — username, audio/sensitivity settings, and session data saved locally
- **Full UI flow** — Username Entry, Main Menu, Pause, Controls, Options, Notebook, Notes Journal

## ✅ Testing & QA

Development followed a **V-Model** process with structured testing at every stage:
- Unit, integration, functional, performance, usability, and regression testing — **12 documented test cases, all passing**
- Performance testing held a stable **60 FPS** target across mid-to-high-end PCs (GTX 1050Ti–RTX 3060) during 30+ minute continuous play sessions
- **Beta tested** with an external group of horror/puzzle genre players, with feedback used to refine lighting balance, scare timing, and pacing

## 🧩 Known Limitations

Honest scope limits from the current build, documented in the project report:
- Single-player, offline only — no multiplayer/leaderboard
- Player profile data (name, settings) persists via PlayerPrefs, but full game-state checkpointing (mid-playthrough save/resume) isn't implemented yet
- Environmental events are scripted rather than AI-driven (no adaptive NPC behavior)
- One linear ending rather than branching outcomes

## 🧰 Tech Stack

- **Unity Engine** — core development, rendering, physics, lighting
- **C# / Visual Studio 2022** — all gameplay scripting and logic
- **Unity ProBuilder** — in-editor level geometry for the hotel's interior
- **Blender + Mixamo** — 3D modeling, character rigging, and animation

## 📂 About This Repository

This repo contains the project's **original source code, custom editor tools, project settings, and package manifest only**. Art, audio, and other binary assets are intentionally excluded to keep the repository lightweight and to avoid redistributing third-party/asset-store content.

## 👤 My Role

Solo developer — designed and implemented all systems above, from gameplay scripting to UI flow to the narrative/note architecture, as my BSc IT capstone project at Ramniranjan Jhunjhunwala College, University of Mumbai.