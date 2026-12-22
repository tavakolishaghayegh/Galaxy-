using UnityEngine;

public class CollisionHandler : MonoBehaviour
{ 
    [SerializeField] GameObject destroyedVFX;
    GameSceneManager gameSceneManager;


    private void Start() {
        gameSceneManager=FindAnyObjectByType<GameSceneManager>();
    }
    
    void OnTriggerEnter(Collider other) 
    {
        gameSceneManager.ReloadLevel();
        Debug.Log("OnTriggerEnter");
        Instantiate(destroyedVFX, transform.position,Quaternion.identity);
        Destroy(gameObject);

        
    }
}
