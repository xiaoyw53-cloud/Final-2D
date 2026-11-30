using UnityEngine;

namespace MistyValley
{
    public enum HerbType { Sunfern, Moondew, CrimsonReed, Stonebloom, Mint, Clover, Yarrow, Sage }

    [RequireComponent(typeof(SpriteRenderer), typeof(Kickable))]
    public class Herb : MonoBehaviour
    {
        [SerializeField] private HerbType type;
        [SerializeField] private Sprite daySprite, nightSprite;
        public HerbType Type => type;
        public Sprite Icon => type == HerbType.Moondew ? nightSprite : daySprite;
        public bool Picked { get; private set; }
        public static string Label(HerbType value) => value == HerbType.CrimsonReed ? "Crimson Reed" : value.ToString();
        public bool CanPick(bool night) => !Picked && (type != HerbType.Moondew || night);

        public void Place(Vector2 feet)
        {
            gameObject.SetActive(true);
            transform.position = feet;
            GetComponent<Kickable>().ResetFlight();
            Picked = false;
            GetComponent<SpriteRenderer>().enabled = true;
            Refresh(false);
        }

        public void Refresh(bool night)
        {
            if (!Picked) GetComponent<SpriteRenderer>().sprite = night ? nightSprite : daySprite;
        }

        public void Kick(int facing)
        {
            Picked = true;
            GetComponent<Kickable>().Launch(facing);
        }
    }
}
