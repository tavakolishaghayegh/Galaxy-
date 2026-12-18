using UnityEngine;

public class Scoreboard : MonoBehaviour
{
    int score=0;

   public void IncreaseScore(int amount)
    {
        score=score+ amount;
        Debug.Log(score);
        
    }
    
}
