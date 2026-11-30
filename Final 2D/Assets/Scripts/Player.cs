using MistyValley;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
public class Player : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private float _speed = 5.4f;
    [SerializeField] private KickAttack _paw;
    [SerializeField] private float _gravity = 24, _jumpSpeed = 9.5f;
    private const float FootOffset = .55f;
    private Rigidbody2D _body;
    private SpriteRenderer _sprite;
    private Animator _animator;
    private ValleyStage _stage;
    private float _move, _vertical;
    private bool _grounded, _jumpRequest;
    private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
    private static readonly int Walk = Animator.StringToHash("Base Layer.Walk");
    private static readonly int Jump = Animator.StringToHash("Base Layer.Jump");
    private static readonly int Kick = Animator.StringToHash("Base Layer.Kick");
    private int _animation;

    public Vector2 Feet => _body.position - Vector2.up * FootOffset;
    public int Facing { get; private set; } = 1;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _sprite = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }

    public void Place(ValleyStage stage)
    {
        _stage = stage;
        _body.position = stage.spawn + Vector2.up * FootOffset;
        transform.position = _body.position;
        _vertical = _move = 0;
        _grounded = stage.HasFooting(stage.spawn);
        _jumpRequest = false;
        Facing = 1;
        _sprite.flipX = false;
        _paw.ResetAttack();
        _animation = 0;
        ShowAnimation(Idle);
    }

    private void Update()
    {
        _move = Input.GetAxisRaw("Horizontal");
        if (!_paw.Active && _move != 0) Facing = _move > 0 ? 1 : -1;
        _sprite.flipX = Facing < 0;
        if (_grounded && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))) _jumpRequest = true;
        if (Input.GetKeyDown(KeyCode.Space) && _paw.StartKick())
        {
            ShowAnimation(Kick);
            _gameController.KickForward(Facing);
        }
        if (Input.GetKeyDown(KeyCode.E)) _gameController.Talk();
        ShowAnimation(_paw.Active ? Kick : !_grounded ? Jump : _move != 0 ? Walk : Idle);
    }

    private void ShowAnimation(int state)
    {
        if (_animation == state) return;
        _animation = state;
        _animator.Play(state, 0, 0f);
    }

    private void FixedUpdate()
    {
        Vector2 feet = Feet;
        float dt = Time.fixedDeltaTime;
        Vector2 next = feet;
        next.x = Mathf.Clamp(feet.x + _move * _speed * dt, _stage.minX, _stage.maxX);
        if (_grounded && !_stage.HasFooting(new Vector2(next.x, feet.y))) _grounded = false;
        if (_grounded && _jumpRequest)
        {
            _vertical = _jumpSpeed;
            _grounded = false;
        }
        _jumpRequest = false;
        if (!_grounded)
        {
            _vertical -= _gravity * dt;
            next.y += _vertical * dt;
            if (_stage.Land(feet, next, out float top))
            {
                next.y = top;
                _grounded = true;
                _vertical = 0;
            }
        }
        if (next.y < _stage.fallLimit)
        {
            Place(_stage);
            _gameController.Fell();
            return;
        }
        _body.MovePosition(next + Vector2.up * FootOffset);
    }

    private void OnDisable() { _jumpRequest = false; _move = 0; }
}
