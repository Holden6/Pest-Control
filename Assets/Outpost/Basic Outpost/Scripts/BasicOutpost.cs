using UnityEngine;

public class BasicOutpost : MonoBehaviour
{
    public Health health;
    public ParticleSystem hitParticles;
    public GameObject outpostStructure;
    private void Awake()
    {
        health.healthEmptied.AddListener(Defeated);
        health.healthReduced.AddListener(hitParticles.Play);
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void Defeated()
    {
        Destroy(outpostStructure);
    }
}
