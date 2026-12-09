# DECISIONS.md

## Assignment 11 — Data and Saves

**2026-11-18**
- Used AI assistance to understand the assignment requirements and review the existing game systems.
- Checked the player health, enemy behaviour, level transitions and ScriptableObject data.
- Tested the game after making changes and fixed issues found during testing.

**2026-11-19**
- Used AI assistance to improve JSON saving and loading with `JsonUtility`.
- Added safe handling for missing or corrupted save files, using default values.
- Connected audio settings and reset progress to the save system.
- Tested saving settings, resetting progress and saving data when the application is paused or closed.
- Verified the game starts correctly with a corrupted save file.

## Assignment 13 - Juice Pass

**2026-12-02**
- Used AI assistance to implement the visual effects and chose distinct death effects for the skeleton, wizard and charger.
- During playtesting, I noticed the hit effect fired on button press. We moved damage and the effect to an animation event so they line up with the sword swing.
- I tested the Android build in BlueStacks and captured the FPS counter and Unity Profiler during gameplay.

## Assignment 14–15 - Release Sprint

**2026-12-09**
- Added English, Russian and Kazakh UI text, including combat trial instructions and portal messages.
- Stored the selected language as a device preference so resetting a run keeps the menu language.
- Verified the source font includes the required Kazakh glyphs and configured it as a TextMesh Pro fallback.
- Confirmed the project targets Android ARM64 with IL2CPP and added Git ignore rules for local signing keys.
