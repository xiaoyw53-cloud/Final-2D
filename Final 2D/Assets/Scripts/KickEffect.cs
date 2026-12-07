using System;
using UnityEngine;

namespace MistyValley
{
    public sealed class KickEffect : MonoBehaviour
    {
        private static Sprite[] _leaves, _impact;
        private Sprite[] _frames;
        private SpriteRenderer _renderer;
        private float _startedAt, _framesPerSecond;
        public const float ExplosionFps = 12f;

        public static void Explode(Sprite[] frames, SpriteRenderer item)
        {
            Play(frames, ExplosionFps, item.bounds.center, item, 1);
        }

        public static void ScatterLeaves(SpriteRenderer plant, int facing)
        {
            _leaves ??= LoadFrames("HerbScatter");
            Play(_leaves, 20f, plant.bounds.center, plant, facing);
        }

        public static void Impact(SpriteRenderer animal, int facing)
        {
            _impact ??= LoadFrames("KickImpact");
            var bounds = animal.bounds;
            Vector3 contact = bounds.center;
            contact.x -= facing * bounds.extents.x * .65f;
            Play(_impact, 24f, contact, animal, facing);
        }

        private static Sprite[] LoadFrames(string name)
        {
            var frames = Resources.LoadAll<Sprite>("MistyValleyFX/" + name);
            Array.Sort(frames, (a, b) => string.CompareOrdinal(a.name, b.name));
            if (frames.Length == 0) Debug.LogError("Missing kick effect sprites: " + name);
            return frames;
        }

        private static void Play(Sprite[] frames, float fps, Vector3 position, SpriteRenderer source, int facing)
        {
            if (frames.Length == 0) return;
            // The animal may leave the map during the hit. Let the contact flash finish in place.
            var go = new GameObject("Kick effect");
            go.layer = source.gameObject.layer;
            go.transform.position = position;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sortingLayerID = source.sortingLayerID;
            renderer.sortingOrder = Mathf.Max(180, source.sortingOrder + 1);
            renderer.flipX = facing < 0;
            renderer.sprite = frames[0];
            var effect = go.AddComponent<KickEffect>();
            effect._frames = frames;
            effect._renderer = renderer;
            effect._framesPerSecond = fps;
            effect._startedAt = Time.time;
        }

        private void Update()
        {
            int frame = (int)((Time.time - _startedAt) * _framesPerSecond);
            if (frame >= _frames.Length) Destroy(gameObject);
            else _renderer.sprite = _frames[frame];
        }
    }
}
