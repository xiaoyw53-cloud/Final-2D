using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _lifetime = .35f;
    private SpriteRenderer _sprite;
    private Vector3 _velocity;
    private float _elapsed;

    public void Play(SpriteRenderer sprite, Vector3 velocity)
    {
        _sprite = sprite;
        _velocity = velocity;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        if (_elapsed >= _lifetime)
        {
            Destroy(gameObject);
            return;
        }
        transform.position += _velocity * Time.deltaTime;
        if (_sprite != null)
        {
            var color = _sprite.color;
            color.a = 1f - _elapsed / _lifetime;
            _sprite.color = color;
        }
    }
}
