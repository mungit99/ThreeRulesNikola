using UnityEngine;

public class LeverAnimation : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite leverBridgeClosed;
    [SerializeField] private Sprite leverBridgeOpen;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OpenBridge()
    {
        spriteRenderer.sprite = leverBridgeOpen;
    }

    public void CloseBridge()
    {
        spriteRenderer.sprite = leverBridgeClosed;
    }
    
}
