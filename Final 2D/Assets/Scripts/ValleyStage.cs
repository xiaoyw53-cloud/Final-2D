using System;
using UnityEngine;

namespace MistyValley
{
    [Serializable]
    public struct TrailSurface
    {
        public float left, right, top;
        public bool Supports(float x) => x >= left && x <= right;
    }

    [Serializable]
    public struct HerbSite
    {
        public Herb plant;
        public Vector2 feet;
    }

    [Serializable]
    public class ValleyStage
    {
        public string title, clue;
        public HerbType target;
        public Sprite day, night;
        public Vector2 spawn, guide;
        public Vector2[] animalSites;
        public float minX, maxX, fallLimit, seconds;
        public TrailSurface[] surfaces;
        public HerbSite[] herbs;

        public bool HasFooting(Vector2 feet)
        {
            foreach (var surface in surfaces)
                if (surface.Supports(feet.x) && Mathf.Abs(feet.y - surface.top) < .005f)
                    return true;
            return false;
        }

        // One-way landings: only a downward crossing from above can land the cat.
        public bool Land(Vector2 from, Vector2 to, out float landingHeight)
        {
            landingHeight = float.NegativeInfinity;
            if (to.y >= from.y) return false;
            foreach (var surface in surfaces)
            {
                if (surface.top < to.y || surface.top > from.y + .001f || !surface.Supports(to.x)) continue;
                float t = Mathf.Clamp01((from.y - surface.top) / (from.y - to.y));
                if (surface.Supports(Mathf.Lerp(from.x, to.x, t)))
                    landingHeight = Mathf.Max(landingHeight, surface.top);
            }
            return !float.IsNegativeInfinity(landingHeight);
        }
    }
}
