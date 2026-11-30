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
    private float _age, _kickTime, _vy;
    private int _dir;
    private bool _ground;
    public AnimalKind Kind => _kind;
    public AnimalState State { get; private set; }

    public void Place(ValleyStage stage)
    {
        _stage = stage;
        _home = _feet = stage.animalSites[(int)_kind];
        _age = _kickTime = _vy = 0;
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
        if (State == AnimalState.Cleared) return;
        KickEffect.Impact(_art, facing);
        // A kick imparts a finite impulse. An animal still on the map can recover or be kicked again.
        State = AnimalState.KnockedBack;
        _kickTime = 0;
        _dir = facing;
        _vy = _kind == AnimalKind.Bird ? 3 : 5;
        _ground = false;
    }

    public bool Tick(float dt, Vector2 cat, Bounds map)
    {
        if (State == AnimalState.Cleared) return false;
        var before = State;
        _age += dt;
        if (State == AnimalState.KnockedBack)
        {
            _kickTime += dt;
            float speed = Mathf.Max(0, 11f - 10f * _kickTime);
            Vector2 next = _feet + Vector2.right * (_dir * speed * dt);
            if (_kind == AnimalKind.Bird)
                next.y += Mathf.Max(0, 3.0f - 5f * _kickTime) * dt;
            else Gravity(ref next, dt);
            _feet = next;
            Draw();
            var spriteBounds = _art.bounds;
            if (spriteBounds.max.x < map.min.x || spriteBounds.min.x > map.max.x ||
                spriteBounds.max.y < map.min.y || spriteBounds.min.y > map.max.y)
            {
                State = AnimalState.Cleared;
                gameObject.SetActive(false);
            }
            else if (_kickTime >= 1.1f && (_kind == AnimalKind.Bird || _ground))
            {
                State = AnimalState.OnTrail;
                _home.x = _feet.x;
                if (_kind != AnimalKind.Bird) _home.y = _feet.y;
            }
        }
        else
        {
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
                // A bird stays near its new perch after an in-bounds kick.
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
        }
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
