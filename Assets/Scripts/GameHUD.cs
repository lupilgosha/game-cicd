using System;
using UnityEngine;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    public Player player;
    public Cart cart;
    public Text counters;
    public GameObject resultPanel;
    public Text resultText;
    public Text resultTime;
    public Text restartLabel;
    public Text menuLabel;

    private StringTable strings;

    public void SetLanguage(StringTable table)
    {
        strings = table;
        restartLabel.text = strings.GetEntry("Restart").Value;
        menuLabel.text = strings.GetEntry("Menu").Value;
        Refresh();
    }

    public void Refresh()
    {
        if (strings == null || counters == null || player == null || cart == null)
            return;

        counters.text = string.Format(strings.GetEntry("Counters").Value,
            cart.Durability, cart.maxDurability, player.Cabbages, player.Materials,
            cart.Delivered, cart.cabbageGoal);
    }

    private static string FormatTime(float seconds)
    {
        return TimeSpan.FromSeconds(seconds).ToString(@"mm\:ss\.ff");
    }

    public string BestTimeText()
    {
        string time = Cart.BestTime > 0f ? FormatTime(Cart.BestTime) : "—";
        return strings.GetEntry("Best").Value + ": " + time;
    }

    public void ShowResult(bool won)
    {
        resultText.text = strings.GetEntry(won ? "Won" : "Lost").Value;
        resultTime.text = BestTimeText();
        if (won)
            resultTime.text = strings.GetEntry("Time").Value + ": " + FormatTime(cart.RoundTime) +
                "\n" + resultTime.text;
        resultPanel.SetActive(true);
    }
}
