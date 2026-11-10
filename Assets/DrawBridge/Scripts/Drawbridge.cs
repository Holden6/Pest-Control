using UnityEngine;

public class Drawbridge : MonoBehaviour
{
    public Target target;
    public Transform pivot;
    bool dropping;
    
    void Awake()
    {
        target.targetHit.AddListener(LowerBridge);
    }

    private void Update()
    {
        if (dropping)
        {
            Vector3 currRotation = pivot.transform.eulerAngles;
            Vector3 targetRotation = new Vector3(90, 0, 0);
            pivot.transform.eulerAngles = Vector3.MoveTowards(pivot.transform.eulerAngles, targetRotation, Time.deltaTime * 50f);
        }
    }

    void LowerBridge()
    {
        dropping = true;
    }
}
