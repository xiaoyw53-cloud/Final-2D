using UnityEngine;

namespace MistyValley
{
    public class TimeController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer scenery;
        private ValleyStage _stage;
        public bool IsNight { get; private set; }
        public Bounds MapBounds => scenery.bounds;

        public void BeginDay(ValleyStage stage)
        {
            _stage = stage;
            IsNight = false;
            scenery.sprite = stage.day;
        }

        public void EnterNight()
        {
            IsNight = true;
            scenery.sprite = _stage.night;
            foreach (var site in _stage.herbs) site.plant.Refresh(true);
        }
    }
}
