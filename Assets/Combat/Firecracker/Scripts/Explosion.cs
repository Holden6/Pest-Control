using UnityEngine;

public class Explosion : MonoBehaviour
{
    public Hitbox hitbox;
    public float explosionDuration = 1.0f;
    private bool damaged = false;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!damaged && hitbox != null)
        {
            hitbox.HitOverlapping();
            damaged = true;
            Destroy(gameObject, explosionDuration);
        }
        
    }
}
