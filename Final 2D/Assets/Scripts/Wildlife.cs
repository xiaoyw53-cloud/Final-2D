using MistyValley;
using UnityEngine;

public enum AnimalKind { Rabbit, Bird, Wolf }
public enum AnimalState { OnTrail, Chasing, KnockedBack, Cleared }

[RequireComponent(typeof(SpriteRenderer))]
public class Wildlife : MonoBehaviour
{
    [SerializeField] private AnimalKind _kind;
    [SerializeField] private Sprite _rest, _moving;
    private ValleyStage _stage;
    private SpriteRenderer _art;
    private Vector2 _feet, _home;
    private float _age, _vy;
    private int _dir;
    private bool _ground;
    public AnimalKind Kind => _kind;
    public bool CanKick => State == AnimalState.OnTrail || State == AnimalState.Chasing;
    public Rarity Grade => _kind switch
    {
        AnimalKind.Wolf => Rarity.Rare,
        AnimalKind.Bird => Rarity.Uncommon,
        _ => Rarity.Common
    };
    public AnimalState State { get; private set; }

    public void Place(ValleyStage stage)
    {
        _stage = stage;
        _home = _feet = stage.animalSites[(int)_kind];
        _age = _vy = 0;
        _dir = 1;
        _ground = true;
        State = AnimalState.OnTrail;
        gameObject.SetActive(true);
        _art = GetComponent<SpriteRenderer>();
        _art.sprite = _rest;
        _art.sortingOrder = 12;
        Draw();
    }

    public void Shoo(int facing)
    {
        KickEffect.Impact(_art, facing);
        State = AnimalState.KnockedBack;
        gameObject.SetActive(false);
    }

    public void Clear() => State = AnimalState.Cleared;

    public bool Tick(float dt, Vector2 cat)
    {
        if (!CanKick) return false;
        var before = State;
        _age += dt;
        float distance = (cat - _feet).sqrMagnitude;
        if (_kind == AnimalKind.Wolf)
            State = distance <= (State == AnimalState.Chasing ? 100f : 49f)
                ? AnimalState.Chasing : AnimalState.OnTrail;
        bool chasing = State == AnimalState.Chasing;
        float targetX = chasing ? cat.x : _home.x + Mathf.Sin(_age * .95f) * .8f;
        float speed = chasing ? 2.5f : 1.1f;
        Vector2 next = _feet;
        if (Mathf.Abs(targetX - _feet.x) > (chasing ? .55f : .03f))
        {
            _dir = targetX > _feet.x ? 1 : -1;
            next.x = Mathf.MoveTowards(_feet.x, targetX, speed * dt);
        }
        next.x = Mathf.Clamp(next.x, _stage.minX, _stage.maxX);
        if (_kind == AnimalKind.Bird)
        {
            next.y = Mathf.MoveTowards(_feet.y, _home.y, 2f * dt);
        }
        else
        {
            if (_ground && !_stage.HasFooting(new Vector2(next.x, _feet.y)))
            {
                if (chasing) { _ground = false; _vy = 7.5f; }
                else next.x = _feet.x;
            }
            if (chasing && _ground && cat.y > _feet.y + .85f && Mathf.Abs(cat.x - _feet.x) < 3)
            {
                _ground = false;
                _vy = 8.2f;
            }
            Gravity(ref next, dt);
            if (next.y < _stage.fallLimit)
            {
                next = _stage.animalSites[(int)_kind];
                _home = next;
                _vy = 0;
                _ground = true;
            }
        }
        _feet = next;
        Draw();
        return State != before;
    }

    private void Gravity(ref Vector2 next, float dt)
    {
        if (_ground && !_stage.HasFooting(new Vector2(next.x, _feet.y))) _ground = false;
        if (_ground) return;
        _vy -= 22f * dt;
        next.y += _vy * dt;
        if (_stage.Land(_feet, next, out float top))
        {
            next.y = top;
            _vy = 0;
            _ground = true;
        }
    }

    private void Draw()
    {
        float bob = _kind == AnimalKind.Bird ? .32f + .10f * Mathf.Sin(_age * 4)
            : _kind == AnimalKind.Rabbit && _ground ? .10f * Mathf.Max(0, Mathf.Sin(_age * 4)) : 0;
        transform.position = _feet + Vector2.up * bob;
        _art.flipX = _dir < 0;
        _art.sprite = (int)(_age * (State == AnimalState.Chasing ? 10 : 5)) % 2 == 0 ? _rest : _moving;
    }
}
