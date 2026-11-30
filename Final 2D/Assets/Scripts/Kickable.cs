using MistyValley;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Kickable : MonoBehaviour
{
    private const float FlightTime = .58f;
    private const float ScatterTime = .27f;
    private Vector3 _start;
    private float _elapsed;
    private int _direction;
    private bool _flying, _scattered;
    private SpriteRenderer _sprite;

    public void Launch(int direction)
    {
        _sprite = GetComponent<SpriteRenderer>();
        _start = transform.position;
        _direction = direction;
        _elapsed = 0;
        _flying = true;
        _scattered = false;
        _sprite.sortingOrder = 120;
    }

    public void ResetFlight()
    {
        _flying = false;
        transform.rotation = Quaternion.identity;
        _sprite = GetComponent<SpriteRenderer>();
        _sprite.sortingOrder = 10;
        _sprite.color = Color.white;
    }

    private void Update()
    {
        if (!_flying) return;
        _elapsed += Time.deltaTime;
        float t = Mathf.Min(FlightTime, _elapsed);
        transform.position = _start + new Vector3(_direction * 5.4f * t, 4.8f * t - 8.8f * t * t, 0);
        transform.rotation = Quaternion.Euler(0, 0, -_direction * 175 * t);
        if (t >= ScatterTime)
        {
            if (!_scattered)
            {
                KickEffect.ScatterLeaves(_sprite, _direction);
                _scattered = true;
            }
            var color = _sprite.color;
            color.a = (FlightTime - t) / (FlightTime - ScatterTime);
            _sprite.color = color;
        }
        if (_elapsed >= FlightTime)
        {
            _flying = false;
            _sprite.enabled = false;
        }
    }
}
