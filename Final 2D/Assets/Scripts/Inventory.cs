using System.Collections.Generic;
using UnityEngine;

namespace MistyValley
{
    public class Inventory : MonoBehaviour
    {
        private readonly List<HerbType> _gathered = new List<HerbType>();
        private int _dayStart;
        private KickScore _score, _dayStartScore;
        public KickScore Score => _score;
        public void RecordKick(Rarity rarity) => _score.Add(rarity);
        public int DayCount => _gathered.Count - _dayStart;
        public bool Contains(HerbType type) => _gathered.Contains(type);
        public void Add(HerbType type) { if (!Contains(type)) _gathered.Add(type); }
        public void NewDay()
        {
            _dayStart = _gathered.Count;
            _dayStartScore = _score;
        }

        public void Retry()
        {
            _gathered.RemoveRange(_dayStart, DayCount);
            _score = _dayStartScore;
        }

        public void Clear()
        {
            _gathered.Clear();
            _score = default;
            NewDay();
        }
    }
}
