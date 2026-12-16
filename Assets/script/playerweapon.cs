using UnityEngine;
using UnityEngine.InputSystem;

public class playerweapon : MonoBehaviour
{
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crosshair;
     [SerializeField] Transform targetPoint;
     [SerializeField] float targetDistance=100f;
    bool isFiring=false;

    private void Start() {
        Cursor.visible=false;
        
    }

  void Update()
  {
    ProcessFiring();
    movecrosshair();
    MoveTargetPoint();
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
    void MoveTargetPoint()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 targetPointPosition=new Vector3(mousePosition.x,mousePosition.y,targetDistance);
        targetPoint.position=Camera.main.ScreenToWorldPoint(targetPointPosition);
    }
  
    

}
