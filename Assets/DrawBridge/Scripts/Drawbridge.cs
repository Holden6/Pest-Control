using UnityEngine;

public class Drawbridge : MonoBehaviour
{
    public Target target;
    public Transform pivot;
    bool dropping;

    private float elapsedFallTime;
    
    void Awake()
    {
        target.targetHit.AddListener(LowerBridge);
    }

    private void Update()
    {
        if (dropping)
        {
            elapsedFallTime += Time.deltaTime;
            Vector3 currRotation = pivot.transform.eulerAngles;
            Vector3 targetRotation = new Vector3(90, 0, 0);
            float weight = Mathf.Clamp01(elapsedFallTime * elapsedFallTime);
            pivot.transform.localEulerAngles = Vector3.Lerp(Vector3.zero, targetRotation, weight);
        }
    }

    void LowerBridge()
    {
        if (!dropping)
        {
            dropping = true;
            elapsedFallTime = 0.0f;
        }
    }
}
