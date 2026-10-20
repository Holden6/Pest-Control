using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBlockCombat : MonoBehaviour
{
    public InputActionReference blockInputAction;
    public bool isDamageable = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(blockInputAction.action.inProgress)
        {
            isDamageable = false;
        }
        else if(!isDamageable)
        {
            isDamageable = true;
        }
    }
}
