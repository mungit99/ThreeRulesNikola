using UnityEngine;

// This class was created to avoid duplicating animation code.
// It will be extended by Bug, Sheep, and Wolf classes since they share the same horizontal animation logic
public class Animal : MonoBehaviour
{
    public virtual bool IsWalking()
    {
        return false;
    }

    public virtual float HorizontalDirection()
    {
        return 0f;
    }
}
