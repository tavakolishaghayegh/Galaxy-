using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class playermovement : MonoBehaviour
{
    [SerializeField] float controlSpeed=10f;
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
    float yoffset = movement.y * controlSpeed * Time.deltaTime;
    transform.localPosition = new Vector3(transform.localPosition.x + xoffset, transform.localPosition.y + yoffset, 0f);
  }
}
