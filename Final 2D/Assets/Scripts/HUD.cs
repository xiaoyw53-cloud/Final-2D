using System.Collections.Generic;
using MistyValley;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private List<ChecklistItemUI> _rows;
    [SerializeField] private TMP_Text _timer, _count, _note, _prompt, _stageTitle, _objective;
    [SerializeField] private GameObject _waitButton;
    [SerializeField] private TMP_Text _animalTitle, _animalRows;
    [SerializeField] private TMP_Text _common, _uncommon, _rare, _points;
    private int _lastSecond;

    public void Begin(int day, string title, List<Herb> required, Inventory bag)
    {
        _lastSecond = -1;
        _stageTitle.text = "Day " + day + " / 3   " + title;
        UpdateChecklist(required, bag);
        UpdateScore(bag.Score);
        SetWaitVisible(false);
        SetNote("A/D: move    W: jump    SPACE: kick    E: talk");
        SetPrompt("");
    }

    public void UpdateScore(KickScore score)
    {
        _common.text = $"Common  {KickScore.Points(score.Common)}";
        _uncommon.text = $"Uncommon  {KickScore.Points(score.Uncommon * (int)Rarity.Uncommon)}";
        _rare.text = $"Rare  {KickScore.Points(score.Rare * (int)Rarity.Rare)}";
        _points.text = $"Total  {KickScore.Points(score.Total)}";
    }

    public void UpdateChecklist(List<Herb> required, Inventory bag)
    {
        int checkedCount = 0;
        for (int i = 0; i < required.Count; i++)
        {
            bool done = bag.Contains(required[i].Type);
            if (done) checkedCount++;
            _rows[i].Show(required[i], done);
        }
        _count.text = "Three-day checklist   " + checkedCount + " / " + required.Count;
    }

    public void UpdateTimerText(float seconds)
    {
        int current = Mathf.Max(0, Mathf.CeilToInt(seconds));
        if (current == _lastSecond) return;
        _lastSecond = current;
        _timer.text = "Time left   " + (current / 60) + ":" + (current % 60).ToString("00");
    }

    public void SetWaitVisible(bool visible) => _waitButton.SetActive(visible);
    public void UpdateWildlife(List<Wildlife> animals)
    {
        int cleared = 0;
        var lines = new System.Text.StringBuilder();
        foreach (var animal in animals)
        {
            bool gone = animal.State == AnimalState.Cleared;
            if (gone) cleared++;
            lines.Append(gone ? "[x] " : "[ ] ").Append(animal.Kind);
            if (gone) lines.Append(" - cleared");
            else if (animal.State == AnimalState.Chasing) lines.Append(" - following");
            else if (animal.State == AnimalState.KnockedBack) lines.Append(" - kicked");
            lines.AppendLine();
        }
        _animalTitle.text = "Wildlife   " + cleared + " / " + animals.Count;
        _animalRows.text = lines.ToString().TrimEnd();
    }
    public void SetNote(string text) => _note.text = text;
    public void SetObjective(string text) => _objective.text = text;
    public void SetPrompt(string text) { if (_prompt.text != text) _prompt.text = text; }
}
