using UnityEngine;

namespace MistyValley
{
    public enum HerbType { Sunfern, Moondew, CrimsonReed, Stonebloom, Mint, Clover, Yarrow, Sage }

    [RequireComponent(typeof(SpriteRenderer))]
    public class Herb : MonoBehaviour
    {
        [SerializeField] private HerbType type;
        [SerializeField] private Sprite daySprite, nightSprite;
        public HerbType Type => type;
        public Rarity Grade => type switch
        {
            HerbType.Moondew or HerbType.CrimsonReed or HerbType.Stonebloom => Rarity.Rare,
            HerbType.Yarrow or HerbType.Sage => Rarity.Uncommon,
            _ => Rarity.Common
        };
        public Sprite Icon => type == HerbType.Moondew ? nightSprite : daySprite;
        public bool Picked { get; private set; }
        public static string Label(HerbType value) => value == HerbType.CrimsonReed ? "Crimson Reed" : value.ToString();
        public bool CanPick(bool night) => !Picked && (type != HerbType.Moondew || night);

        public void Place(Vector2 feet)
        {
            gameObject.SetActive(true);
            transform.position = feet;
            Picked = false;
            GetComponent<SpriteRenderer>().enabled = true;
            Refresh(false);
        }

        public void Refresh(bool night)
        {
            if (!Picked) GetComponent<SpriteRenderer>().sprite = night ? nightSprite : daySprite;
        }

        public void Collect()
        {
            Picked = true;
            gameObject.SetActive(false);
        }
    }
}
