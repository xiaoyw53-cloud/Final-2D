using MistyValley;
using UnityEngine;

// One instance per kick. The original plant or animal stays available as a spawn for retries.
[RequireComponent(typeof(SpriteRenderer))]
public class Kickable : MonoBehaviour
{
    private SpriteRenderer _art;
    private Vector2 _velocity;
    public Wildlife Animal { get; private set; }
    public Bounds Bounds => _art.bounds;

    public void Launch(SpriteRenderer source, int facing, Wildlife animal)
    {
        Animal = animal;
        transform.position = source.transform.position;
        _art = GetComponent<SpriteRenderer>();
        _art.sprite = source.sprite;
        _art.flipX = source.flipX;
        _art.sortingLayerID = source.sortingLayerID;
        _art.sortingOrder = 120;
        _velocity = new Vector2(facing * (animal ? 7f : 5.4f), 5.1f);
    }

    public bool Advance(float dt, ValleyStage stage)
    {
        Vector2 from = transform.position;
        _velocity.y -= 18f * dt;
        Vector2 to = from + _velocity * dt;

        // The map uses one-way trail surfaces, the same ones that support the player.
        bool landed = stage.Land(from, to, out float height);
        if (landed) to.y = height;
        bool edge = to.x <= stage.minX || to.x >= stage.maxX;
        to.x = Mathf.Clamp(to.x, stage.minX, stage.maxX);
        float water = stage.spawn.y - .25f;
        bool splashed = to.y <= water;
        to.y = Mathf.Max(to.y, water);
        transform.position = to;
        return landed || edge || splashed;
    }

    public void Burst(Sprite[] frames)
    {
        if (Animal) Animal.Clear();
        KickEffect.Explode(frames, _art);
        Destroy(gameObject);
    }
}
