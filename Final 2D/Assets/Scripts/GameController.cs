using System.Collections.Generic;
using MistyValley;
using UnityEngine;

public class GameController : MonoBehaviour
{
    private enum Phase { Intro, Searching, ShowingKick, Results }
    [SerializeField] private HUD _hud;
    [SerializeField] private StartGameUI _startGameUI;
    [SerializeField] private GameOverUI _gameOverUI;
    [SerializeField] private Player _player;
    [SerializeField] private Inventory _bag;
    [SerializeField] private Transform _guide;
    [SerializeField] private Herb[] _plants;
    [SerializeField] private List<Wildlife> _wildlife;
    [SerializeField] private TimeController _time;
    [SerializeField] private Camera _camera;
    [SerializeField] private ValleyStage[] _stages;
    [SerializeField] private List<Herb> _requiredHerbs;
    [SerializeField] private Kickable _kickedItem;
    [SerializeField] private Sprite[] _explosionFrames;
    [SerializeField] private AudioClip _musicClip, _explosionClip, _herbImpactClip;
    private readonly List<Kickable> _flights = new List<Kickable>();
    private AudioSource _music, _effects;
    private int _index;
    private Phase _phase;
    private float _remaining, _burstEndsAt, _impactDrop;
    private bool _hasClue, _won;
    private ValleyStage Stage => _stages[_index];

    private void Start()
    {
        _music = gameObject.AddComponent<AudioSource>();
        _music.clip = _musicClip;
        _music.loop = true;
        _music.volume = .22f;
        _effects = gameObject.AddComponent<AudioSource>();
        _phase = Phase.Intro;
        _player.enabled = false;
        _hud.gameObject.SetActive(false);
        _startGameUI.gameObject.SetActive(true);
        _gameOverUI.gameObject.SetActive(false);
        PlaceDay();
    }

    private void PlaceDay()
    {
        _impactDrop = 0;
        foreach (var plant in _plants) plant.gameObject.SetActive(false);
        _time.BeginDay(Stage);
        foreach (var site in Stage.herbs) site.plant.Place(site.feet);
        _player.Place(Stage);
        _guide.position = Stage.guide;
        foreach (var animal in _wildlife) animal.Place(Stage);
        _remaining = Stage.seconds;
        _hasClue = _won = false;
        FrameCamera();
    }

    public void StartGame()
    {
        if (!_music.isPlaying) _music.Play();
        _index = 0;
        _bag.Clear();
        BeginSearch();
    }

    private void BeginSearch()
    {
        _burstEndsAt = 0;
        _bag.NewDay();
        _startGameUI.gameObject.SetActive(false);
        _gameOverUI.gameObject.SetActive(false);
        PlaceDay();
        _phase = Phase.Searching;
        _player.enabled = true;
        _hud.gameObject.SetActive(true);
        _hud.Begin(_index + 1, Stage.title, _requiredHerbs, _bag);
        _hud.UpdateWildlife(_wildlife);
        _hud.UpdateTimerText(_remaining);
        RefreshObjective();
        ShowPrompt();
    }

    private void FrameCamera()
    {
        var bounds = _time.MapBounds;
        float aspect = Mathf.Max(.1f, _camera.aspect);
        float h = Mathf.Min(5.15f, Mathf.Min(bounds.extents.y, bounds.extents.x / aspect));
        _camera.orthographicSize = h;
        float w = aspect * h;
        Vector2 focus = _player.Feet + Vector2.up * (1.4f - _impactDrop);
        _camera.transform.position = new Vector3(Mathf.Clamp(focus.x, bounds.min.x+w, bounds.max.x-w),
            Mathf.Clamp(focus.y, bounds.min.y+h, bounds.max.y-h), -10);
    }

    private void LateUpdate() => FrameCamera();

    private void Update()
    {
        if (_phase == Phase.Searching || _phase == Phase.ShowingKick)
        {
            bool changed = false;
            foreach (var animal in _wildlife)
                changed |= animal.Tick(Time.deltaTime, _player.Feet);
            if (changed) _hud.UpdateWildlife(_wildlife);
            AdvanceKicks(Time.deltaTime);
        }
        if (_phase == Phase.ShowingKick)
        {
            if (_flights.Count == 0 && Time.time >= _burstEndsAt) ShowResults();
            return;
        }
        if (_phase != Phase.Searching) return;
        _remaining = Mathf.Max(0, _remaining - Time.deltaTime);
        _hud.UpdateTimerText(_remaining);
        if (_remaining <= 0) { EndSearch(); return; }
        if (Stage.target == HerbType.Moondew && !_time.IsNight && Stage.seconds - _remaining >= 18) WaitUntilNight();
        ShowPrompt();
    }

    public void WaitUntilNight()
    {
        if (_phase != Phase.Searching || _time.IsNight || Stage.target != HerbType.Moondew) return;
        _time.EnterNight();
        _hud.SetWaitVisible(false);
        _hud.SetNote("Night has fallen. Watch for a blue glow.");
    }

    private void RefreshObjective()
    {
        string status = _bag.Contains(Stage.target) ? "1/1" : "0/1";
        _hud.SetObjective(_hasClue || _won
            ? Herb.Label(Stage.target) + "   " + status + "\n" + Stage.clue
            : "Speak to the guide beside the trailhead.");
    }

    private bool NearGuide() => ((Vector2)_guide.position - _player.Feet).sqrMagnitude <= 1.8f * 1.8f;

    public void Talk()
    {
        if (_phase != Phase.Searching || !NearGuide()) return;
        _hasClue = true;
        RefreshObjective();
        _hud.SetWaitVisible(Stage.target == HerbType.Moondew && !_time.IsNight);
        _hud.SetNote("Guide: " + Stage.clue);
    }

    private Component InKickRange(int facing)
    {
        Component chosen = null;
        float best = float.PositiveInfinity;
        Vector2 origin = _player.Feet;
        void Consider(Component candidate)
        {
            Vector2 delta = (Vector2)candidate.transform.position - origin;
            float forward = facing * delta.x;
            if (forward < -.06f || forward > 1.38f || Mathf.Abs(delta.y) > .72f) return;
            if (delta.sqrMagnitude >= best) return;
            best = delta.sqrMagnitude;
            chosen = candidate;
        }
        foreach (var site in Stage.herbs)
            if (!site.plant.Picked) Consider(site.plant);
        foreach (var animal in _wildlife)
            if (animal.CanKick) Consider(animal);
        return chosen;
    }

    public void KickForward(int facing)
    {
        if (_phase != Phase.Searching) return;
        Component hit = InKickRange(facing);
        if (hit is Wildlife animal)
        {
            Launch(animal, facing, animal.Grade);
            animal.Shoo(facing);
            _hud.UpdateWildlife(_wildlife);
            _hud.SetNote($"{animal.Kind}  /  {animal.Grade}  +{KickScore.Points((int)animal.Grade)}");
            return;
        }
        if (!(hit is Herb herb)) return;
        if (!herb.CanPick(_time.IsNight))
        {
            _hud.SetNote("The pale buds will open after sunset.");
            return;
        }
        Launch(herb, facing, herb.Grade);
        KickEffect.ScatterLeaves(herb.GetComponent<SpriteRenderer>(), facing);
        herb.Collect();
        _bag.Add(herb.Type);
        _hud.UpdateChecklist(_requiredHerbs, _bag);
        _hud.SetNote($"{Herb.Label(herb.Type)}  /  {herb.Grade}  +{KickScore.Points((int)herb.Grade)}");
        if (herb.Type == Stage.target)
        {
            _won = true;
            EndSearch();
        }
        RefreshObjective();
    }

    private void Launch(Component source, int facing, Rarity grade)
    {
        var item = Instantiate(_kickedItem);
        item.Launch(source.GetComponent<SpriteRenderer>(), facing, source as Wildlife);
        _flights.Add(item);
        _bag.RecordKick(grade);
        _hud.UpdateScore(_bag.Score);
    }

    private void AdvanceKicks(float dt)
    {
        // Short steps prevent fast items from skipping a plant or a narrow ledge.
        while (dt > 0 && _flights.Count > 0)
        {
            float step = Mathf.Min(dt, .016f);
            dt -= step;
            for (int i = _flights.Count - 1; i >= 0; i--)
            {
                var item = _flights[i];
                bool hitTerrain = item.Advance(step, Stage);
                // Keep a goal kicked off a high ledge visible above the bottom HUD.
                if (_phase == Phase.ShowingKick)
                    _impactDrop = Mathf.Max(_impactDrop, _player.Feet.y - item.transform.position.y - .6f);
                if (hitTerrain || HitObject(item.Bounds))
                {
                    Burst(i);
                    continue;
                }
                for (int j = i - 1; j >= 0; j--)
                {
                    if (!item.Bounds.Intersects(_flights[j].Bounds)) continue;
                    Burst(i);
                    Burst(j);
                    i--;
                    break;
                }
            }
        }
    }

    private bool HitObject(Bounds bounds)
    {
        foreach (var site in Stage.herbs)
            if (!site.plant.Picked && bounds.Intersects(site.plant.GetComponent<SpriteRenderer>().bounds))
                return true;
        foreach (var animal in _wildlife)
            if (animal.CanKick && bounds.Intersects(animal.GetComponent<SpriteRenderer>().bounds))
                return true;
        return bounds.Intersects(_guide.GetComponent<SpriteRenderer>().bounds);
    }

    private void Burst(int index)
    {
        var item = _flights[index];
        _flights.RemoveAt(index);
        AudioClip impactClip = item.Animal ? _explosionClip : _herbImpactClip;
        item.Burst(_explosionFrames);
        _effects.PlayOneShot(impactClip, .5f);
        _burstEndsAt = Time.time + _explosionFrames.Length / KickEffect.ExplosionFps;
        _hud.UpdateWildlife(_wildlife);
    }

    private void EndSearch()
    {
        _phase = Phase.ShowingKick;
        _player.enabled = false;
        _hud.SetPrompt("");
        _hud.SetWaitVisible(false);
    }

    private void ShowPrompt()
    {
        var hit = InKickRange(_player.Facing);
        if (hit is Herb h) _hud.SetPrompt(h.CanPick(_time.IsNight) ? $"SPACE   Kick {Herb.Label(h.Type)}   /   {h.Grade} +{(int)h.Grade}" : "Closed buds");
        else if (hit is Wildlife a) _hud.SetPrompt($"SPACE   Kick {a.Kind}   /   {a.Grade} +{(int)a.Grade}");
        else _hud.SetPrompt(NearGuide() ? "E   Talk to guide" : "");
    }

    public void Fell() => _hud.SetNote("Back at the trailhead. Your gathered herbs are safe.");

    private void ShowResults()
    {
        _phase = Phase.Results;
        _player.enabled = false;
        _hud.gameObject.SetActive(false);
        _gameOverUI.Activate(_index + 1, _stages.Length, Stage, _won, _bag, _requiredHerbs);
    }

    public void RestartGame()
    {
        if (_phase != Phase.Results) return;
        if (!_won) _bag.Retry();
        else if (++_index == _stages.Length) { StartGame(); return; }
        BeginSearch();
    }
}
