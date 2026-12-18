using UnityEngine;

public class Enemy : MonoBehaviour
{
  [SerializeField] GameObject destroyedVFX;
  [SerializeField] int hitpoints=3;
  void OnParticleCollision(GameObject other)
  {
    ProcessHit();

  }

  private void ProcessHit()
  {
    hitpoints = hitpoints - 1;

    if (hitpoints <= 0)
    {
      Instantiate(destroyedVFX, transform.position, Quaternion.identity);
      Destroy(this.gameObject);
    }
  }
}
