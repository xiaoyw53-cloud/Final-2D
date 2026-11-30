using System.Collections.Generic;
using MistyValley;
using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private TMP_Text _target, _extras, _progress, _total, _title, _buttonLabel;

    public void Activate(int day, int days, ValleyStage stage, bool won, Inventory bag, List<Herb> required)
    {
        gameObject.SetActive(true);
        _title.text = !won ? "Time's Up" : day == days ? "Three Days Complete" : "Day " + day + " Complete";
        _target.text = Herb.Label(stage.target);
        _extras.text = Mathf.Max(0, bag.DayCount - (won ? 1 : 0)).ToString();
        _progress.text = required.FindAll(herb => bag.Contains(herb.Type)).Count + " / " + required.Count;
        _total.text = won ? "Today's herb is in your field journal." : "Try this day's trail again.";
        _buttonLabel.text = !won ? "Retry Day" : day == days ? "Play Again" : "Next Day";
    }
    public void RestartButton() => _gameController.RestartGame();
}
