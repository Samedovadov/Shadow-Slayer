using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

internal static class GameLanguage
{
    private const string Preference = "ShadowSlayer.Language";
    private static int current;
    private static readonly Dictionary<Component, string> labels = new();
    private static readonly string[] languageNames = { "LANGUAGE  EN", "ЯЗЫК  RU", "ТІЛ  KZ" };

    private static readonly Dictionary<string, (string Russian, string Kazakh)> translations = new()
    {
        ["A 2D Action Platformer"] = ("Двухмерный платформер", "Екі өлшемді платформер"),
        ["PLAY"] = ("ИГРАТЬ", "ОЙНАУ"),
        ["SETTINGS"] = ("НАСТРОЙКИ", "БАПТАУЛАР"),
        ["RESET PROGRESS"] = ("СБРОС ПРОГРЕССА", "ІЛГЕРІЛЕУДІ ӨШІРУ"),
        ["RESET PROGRESS?"] = ("СБРОСИТЬ ПРОГРЕСС?", "ІЛГЕРІЛЕУДІ ӨШІРУ КЕРЕК ПЕ?"),
        ["Your current run will be cleared.\nAudio settings are kept."] =
            ("Текущее прохождение будет сброшено.\nНастройки звука сохранятся.",
             "Ағымдағы ойын барысы өшіріледі.\nДыбыс баптаулары сақталады."),
        ["QUIT"] = ("ВЫХОД", "ШЫҒУ"),
        ["BACK"] = ("НАЗАД", "АРТҚА"),
        ["CANCEL"] = ("ОТМЕНА", "БАС ТАРТУ"),
        ["RESET"] = ("СБРОСИТЬ", "ӨШІРУ"),
        ["MUSIC VOLUME"] = ("ГРОМКОСТЬ МУЗЫКИ", "МУЗЫКА ДЕҢГЕЙІ"),
        ["SFX VOLUME"] = ("ГРОМКОСТЬ ЭФФЕКТОВ", "ӘСЕРЛЕР ДЫБЫСЫ"),
        ["MUTE ALL"] = ("ВЫКЛЮЧИТЬ ЗВУК", "ДЫБЫСТЫ ӨШІРУ"),
        ["ATK"] = ("УДАР", "СОҚ"),
        ["JUMP"] = ("ПРЫЖОК", "СЕКІР"),
        ["Combat Trial"] = ("Боевое испытание", "Жауынгерлік сынақ"),
        ["PAUSED"] = ("ПАУЗА", "ҮЗІЛІС"),
        ["WATCH AD · +1 HP"] = ("РЕКЛАМА · +1 ЗДОРОВЬЕ", "ЖАРНАМА · +1 ӨМІР"),
        ["RESUME"] = ("ПРОДОЛЖИТЬ", "ЖАЛҒАСТЫРУ"),
        ["RESTART"] = ("ЗАНОВО", "ҚАЙТА БАСТАУ"),
        ["MAIN MENU"] = ("ГЛАВНОЕ МЕНЮ", "БАС МӘЗІР"),
        ["EVIL WIZARD"] = ("ЗЛОЙ МАГ", "ЗҰЛЫМ СИҚЫРШЫ"),
        ["PLAY AGAIN"] = ("ИГРАТЬ СНОВА", "ҚАЙТА ОЙНАУ"),
        ["The Evil Wizard has been defeated"] = ("Злой маг повержен", "Зұлым сиқыршы жеңілді"),
        ["VICTORY!"] = ("ПОБЕДА!", "ЖЕҢІС!"),
        ["EXIT OPEN"] = ("ВЫХОД ОТКРЫТ", "ШЫҒУ АШЫҚ"),
        ["Need {0} more crystals!"] = ("Не хватает кристаллов: {0}!", "Тағы {0} кристалл керек!"),
        ["Trial complete! Follow the path to the portal."] =
            ("Испытание пройдено! Иди по тропе к порталу.", "Сынақ аяқталды! Соқпақпен порталға бар."),
        ["Skeleton: Step back from its swing, then move in and strike."] =
            ("Скелет: отступи от удара, затем подойди и атакуй.", "Қаңқа: соққысынан шегін, сосын жақындап соқ."),
        ["Wizard: Swing at an incoming fireball. Move in between shots."] =
            ("Маг: разруби летящий огненный шар. Приближайся между выстрелами.",
             "Сиқыршы: ұшып келе жатқан от шарын шап. Атқылау арасында жақында."),
        ["Charger: Jump over the charge. Strike while it recovers."] =
            ("Таранщик: перепрыгни рывок и ударь, пока он приходит в себя.",
             "Шабуылшы: екпіндегенде үстінен секір. Есін жиғанша соқ."),
    };

    internal static string SelectionLabel => languageNames[current];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        current = Mathf.Clamp(PlayerPrefs.GetInt(Preference), 0, languageNames.Length - 1);
        SceneManager.sceneLoaded -= RegisterScene;
        SceneManager.sceneLoaded += RegisterScene;
    }

    internal static string Translate(string source)
    {
        if (!translations.TryGetValue(source, out var translation))
            return source;

        return current switch { 1 => translation.Russian, 2 => translation.Kazakh, _ => source };
    }

    internal static void SelectNext()
    {
        current = (current + 1) % languageNames.Length;
        PlayerPrefs.SetInt(Preference, current);
        PlayerPrefs.Save();
        Apply();
    }

    private static void RegisterScene(Scene scene, LoadSceneMode mode)
    {
        labels.Clear();

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (TMP_Text label in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (translations.ContainsKey(label.text))
                    labels.Add(label, label.text);
            }

            foreach (Text label in root.GetComponentsInChildren<Text>(true))
            {
                if (translations.ContainsKey(label.text))
                    labels.Add(label, label.text);
            }
        }

        Apply();
    }

    private static void Apply()
    {
        foreach (var entry in labels)
        {
            string translation = Translate(entry.Value);
            if (entry.Key is TMP_Text tmp)
            {
                if (current != 0 && !tmp.enableAutoSizing)
                {
                    tmp.fontSizeMax = tmp.fontSize;
                    tmp.fontSizeMin = tmp.fontSize * 0.65f;
                    tmp.enableAutoSizing = true;
                }
                tmp.text = translation;
            }
            else if (entry.Key is Text text)
                text.text = translation;
        }
    }
}
