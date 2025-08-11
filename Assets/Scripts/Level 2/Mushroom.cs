using UnityEngine;

public class Mushroom : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Bug bug = collision.GetComponent<Bug>();
        if (bug != null)
        {
            // Bug steps on a poisonous mushroom and eats it - Game Over
            GameManager.GetLevel().GameOver();
        }
    }
}
