using UnityEngine;

public class BugHome : MonoBehaviour
{
    [SerializeField] private Colors.Type color;

    private bool isCorrectBugHome;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Bug bug = collision.GetComponent<Bug>();
        if (bug != null && bug.GetColor() == color)
        {
            // When the correct bug enters home, the home contains the correct bug
            isCorrectBugHome = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Bug bug = collision.GetComponent<Bug>();
        if (bug != null && bug.GetColor() == color)
        {
            // When the correct bug leaves home, the home no longer contains the correct bug
            isCorrectBugHome = false;
        }
    }

    public bool IsCorrectBugHome()
    {
        return isCorrectBugHome;
    }
}
