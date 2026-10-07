using UnityEngine;
using UnityEngine.AI;

public class EnemyNavigation : MonoBehaviour
{
    public NavMeshAgent navAgent;
    void Start()
    {
        navAgent.updatePosition = false;
        navAgent.updateRotation = false;
    }

    public void UpdateTarget()
    {
        Vector3 testDestination = Player.instance.transform.position;
        navAgent.SetDestination(testDestination);
    }

    public Vector3 GetVelocity()
    {
        return navAgent.desiredVelocity;
    }
}
