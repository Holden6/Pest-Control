using UnityEngine;

public class BasicOutpost : MonoBehaviour
{
    public Health health;
    public ParticleSystem hitParticles;
    public GameObject outpostStructure;
    public GameObject cheeseDrop;
    public GameObject coinDrop;
    public GameObject abilityDrop;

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
        cheeseDrop.SetActive(true);
        coinDrop.SetActive(true);
        if (abilityDrop != null)
        {
            abilityDrop.SetActive(true);
        }
        
        Destroy(outpostStructure);
    }
}
