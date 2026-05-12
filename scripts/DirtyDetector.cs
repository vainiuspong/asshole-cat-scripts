using UnityEngine;

[DisallowMultipleComponent]
public class DirtyDetector : MonoBehaviour
{
    [Tooltip("Tags of surfaces that count as 'dirtied' when this object lands on them.")]
    [SerializeField] string[] dirtySurfaceTags = {};

    bool hasRegistered; // only count the first contact so bouncing doesn't double-count

    void OnCollisionEnter(Collision collision)
    {
        if (hasRegistered) return;

        foreach (string tag in dirtySurfaceTags)
        {
            if (collision.gameObject.CompareTag(tag))
            {
                hasRegistered = true;
                GameManager.Instance.RegisterDirtyHit(tag, collision.gameObject);
                return;
            }
        }
    }
}
