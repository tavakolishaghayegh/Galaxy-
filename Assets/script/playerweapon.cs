using UnityEngine;
using UnityEngine.InputSystem;

public class playerweapon : MonoBehaviour
{
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crosshair;
    bool isFiring=false;

    private void Start() {
        Cursor.visible=false;
        
    }

  void Update()
  {
    ProcessFiring();
    movecrosshair();
  }
  public void OnFire(InputValue value)
    {
        isFiring=value.isPressed;

        
    }

    void ProcessFiring()
    {
       foreach (GameObject laser in lasers)
       {var emmissionModule= laser.GetComponent<ParticleSystem>().emission;
        emmissionModule.enabled=isFiring; 
        
       }  
    }

    void movecrosshair()
    {
        crosshair.position=Mouse.current.position.ReadValue();
        
    }
  
    

}
