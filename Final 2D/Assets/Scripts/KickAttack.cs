using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] private float _lifetime = .30f;
    private float _until;
    public bool Active => Time.time < _until;

    public bool StartKick()
    {
        if (Active) return false;
        _until = Time.time + _lifetime;
        return true;
    }
    public void ResetAttack() => _until = 0;
}
