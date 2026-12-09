# Shadow Slayer — Release Sprint demo

Record the voice-over in English. Use short cuts from the actual Android recordings and Unity Profiler captures.

| Time | On screen | Voice-over |
| --- | --- | --- |
| 0:00–0:15 | Main menu, then gameplay | “This is Shadow Slayer, a 2D action platformer for Android. You collect crystals, learn how to counter different enemies, and fight the Evil Wizard.” |
| 0:15–0:45 | Test banner in the menu, then the ordinary Level 1 portal and the interstitial closing | “The banner is shown in the main menu and is removed when a level loads. The interstitial can appear at a level transition. A three-minute cooldown limits how often it is shown. TestAds manages both formats.” |
| 0:45–1:10 | Show missing health, open pause, show test rewarded ad and health after viewing | “The optional rewarded ad restores one point of health. PauseMenu requests the ad, and PlayerHealth heals the player only when the ad SDK confirms the reward.” |
| 1:10–1:35 | Complete a level, restart the app and show where Play resumes | “SaveSystem writes progress and settings to a local JSON file. SceneButtons reads the completed levels to decide where the player continues.” |
| 1:35–1:55 | Switch between English, Russian and Kazakh in Settings | “GameLanguage translates the interface and keeps your choice between launches. The localized text includes the combat trial hints.” |
| 1:55–2:20 | Show the two Unity Profiler captures and the wizard firing | “WizardShooter uses an object pool for fireballs. WizardProjectile returns used fireballs so they can be reused. These captures show GC allocation before and after pooling.” |
| 2:20–2:40 | Show a short gameplay clip from each phone with model name and FPS | “I tested the Android build on two physical phones. Here are the device models and the frame rates recorded during gameplay.” |

Repository: https://github.com/Samedovadov/Shadow-Slayer

Privacy policy: https://samedovadov.github.io/shadow-slayer-privacy/
