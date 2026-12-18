using UnityEngine;

public class Enemy : MonoBehaviour
{
  [SerializeField] GameObject destroyedVFX;
  [SerializeField] int hitpoints=3;
  [SerializeField] int scoreValue=10;

  Scoreboard scoreboard;
  private void Start() {
    scoreboard=FindAnyObjectByType<Scoreboard>();
  }
  void OnParticleCollision(GameObject other)
  {
    ProcessHit();

  }

  private void ProcessHit()
  {
    hitpoints = hitpoints - 1;

    if (hitpoints <= 0)
    {
        scoreboard.IncreaseScore(scoreValue);
      Instantiate(destroyedVFX, transform.position, Quaternion.identity);
      Destroy(this.gameObject);
    }
  }
}
