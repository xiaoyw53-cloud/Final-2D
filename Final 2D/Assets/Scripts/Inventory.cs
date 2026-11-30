using System.Collections.Generic;
using UnityEngine;

namespace MistyValley
{
    public class Inventory : MonoBehaviour
    {
        private readonly List<HerbType> _gathered = new List<HerbType>();
        private int _dayStart;
        public int DayCount => _gathered.Count - _dayStart;
        public bool Contains(HerbType type) => _gathered.Contains(type);
        public void Add(HerbType type) { if (!Contains(type)) _gathered.Add(type); }
        public void NewDay() => _dayStart = _gathered.Count;
        public void Retry() => _gathered.RemoveRange(_dayStart, DayCount);
        public void Clear() { _gathered.Clear(); _dayStart = 0; }
    }
}
