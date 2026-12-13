using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class playermovement : MonoBehaviour
{
    [SerializeField] float controlSpeed=10f;
    [SerializeField] float xClampRange=5f;
     [SerializeField] float YClampRange=5f;
    Vector2 movement;
    
   
    
    void Update()
  {
    ProcessTranslation();
  }

  

  public void OnMove(InputValue value)
    {
        movement=(value.Get<Vector2>());
        
    }
    private void ProcessTranslation()
  {
    float xoffset = movement.x * controlSpeed * Time.deltaTime;
    float rawXPos=transform.localPosition.x + xoffset;
    float clampedXPos=Mathf.Clamp(rawXPos,-xClampRange,xClampRange);
    
    float yoffset = movement.y * controlSpeed * Time.deltaTime;
    float  rawYPos= transform.localPosition.y + yoffset;
    float clampedYPos=Mathf.Clamp(rawYPos,-YClampRange,YClampRange);
    transform.localPosition = new Vector3(clampedXPos,clampedYPos, 0f);
  }
}
