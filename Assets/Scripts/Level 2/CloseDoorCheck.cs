using UnityEngine;

// This class is attached to game objects positioned at the gate opening.
// These objects mark where the moving block must be placed.
// There are 2 game objects per opening, one at the beginning and one at the end
// When the block is correctly aligned, it visually and functionally "closes" the opening.
public class CloseDoorCheck : MonoBehaviour
{

    private bool isClosed;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("MoveBlock"))
        {
            isClosed = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("MoveBlock"))
        {
            isClosed = false;
        }
    }

    public bool IsClosed()
    {
        return isClosed;
    }
}
