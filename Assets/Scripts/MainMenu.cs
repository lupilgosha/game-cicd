using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameHUD hud;
    public CanvasGroup menu;
    public CanvasGroup game;
    public Text title;
    public Text bestTime;
    public Text playLabel;
    public Text quitLabel;
    public Button russian;
    public Button english;
    [Min(0.05f)] public float fadeDuration = 0.3f;

    // Только повторный раунд пропускает главное меню после загрузки сцены.
    private static bool playAgain;

    private IEnumerator Start()
    {
        menu.alpha = 0f;
        bool restarting = playAgain;
        playAgain = false;
        yield return LocalizationSettings.InitializationOperation;
        ApplyLanguage(LocalizationSettings.SelectedLocale);

        if (restarting)
            ShowGame();
        else
            FadeIn(menu);
    }

    public void ChooseLanguage(string code)
    {
        if (!menu.interactable)
            return;
        Locale locale = LocalizationSettings.AvailableLocales.GetLocale(code);
        if (locale == null || locale == LocalizationSettings.SelectedLocale)
            return;

        LocalizationSettings.SelectedLocale = locale;
        ApplyLanguage(locale);
    }

    private void ApplyLanguage(Locale locale)
    {
        var table = LocalizationSettings.StringDatabase.GetTable("Game", locale);
        hud.SetLanguage(table);
        title.text = table.GetEntry("Title").Value;
        playLabel.text = table.GetEntry("Play").Value;
        quitLabel.text = table.GetEntry("Exit").Value;
        bestTime.text = hud.BestTimeText();
        russian.interactable = locale.Identifier.Code != "ru";
        english.interactable = locale.Identifier.Code != "en";
    }

    public void Play()
    {
        if (menu.interactable)
            FadeOut(menu, ShowGame);
    }

    private void ShowGame()
    {
        FadeIn(game, hud.cart.Begin);
    }

    public void Reload(bool restart)
    {
        if (!game.interactable || !hud.cart.Finished)
            return;

        FadeOut(game, () =>
        {
            playAgain = restart;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });
    }

    public void Quit()
    {
        if (!menu.interactable)
            return;

        FadeOut(menu, () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
    }

    private void FadeOut(CanvasGroup panel, TweenCallback done)
    {
        panel.interactable = false;
        panel.blocksRaycasts = false;
        panel.DOFade(0f, fadeDuration).SetLink(gameObject).OnComplete(done);
    }

    private void FadeIn(CanvasGroup panel, TweenCallback done = null)
    {
        panel.DOFade(1f, fadeDuration).SetLink(gameObject).OnComplete(() =>
        {
            panel.blocksRaycasts = true;
            panel.interactable = true;
            done?.Invoke();
        });
    }
}
