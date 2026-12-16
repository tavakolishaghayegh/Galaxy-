using UnityEngine;

public class CollisionHandler : MonoBehaviour
{ 
    
    void OnTriggerEnter(Collider other) 
    {
        Debug.Log("hit" + other.name);

        
    }
}
