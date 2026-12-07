using System.Collections.Generic;
using MistyValley;
using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private TMP_Text _common, _uncommon, _rare, _total, _title, _buttonLabel, _journal;

    public void Activate(int day, int days, ValleyStage stage, bool won, Inventory bag, List<Herb> required)
    {
        gameObject.SetActive(true);
        _title.text = !won ? "Time's Up" : day == days ? "Three Days Complete" : "Day " + day + " Complete";
        var score = bag.Score;
        _common.text = Breakdown(score.Common, Rarity.Common);
        _uncommon.text = Breakdown(score.Uncommon, Rarity.Uncommon);
        _rare.text = Breakdown(score.Rare, Rarity.Rare);
        _total.text = $"Total score   {KickScore.Points(score.Total)}";
        int goals = required.FindAll(herb => bag.Contains(herb.Type)).Count;
        int extras = Mathf.Max(0, bag.DayCount - (won ? 1 : 0));
        _journal.text = $"{Herb.Label(stage.target)}  /  Journal {goals} of {required.Count}  /  Extras {extras}";
        _buttonLabel.text = !won ? "Retry Day" : day == days ? "Play Again" : "Next Day";
    }

    private static string Breakdown(int count, Rarity grade)
        => $"{count} x {(int)grade} = {KickScore.Points(count * (int)grade)}";

    public void RestartButton() => _gameController.RestartGame();
}
