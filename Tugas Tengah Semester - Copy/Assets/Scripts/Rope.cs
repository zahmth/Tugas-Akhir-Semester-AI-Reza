
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Rope : MonoBehaviour
{
    public Transform topPoint;
    public Transform bottomPoint;

    public float TopY
    {
        get { return topPoint.position.y; }
    }

    public float BottomY
    {
        get { return bottomPoint.position.y; }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement player =
            other.GetComponent<PlayerMovement>();

        if (player != null)
            player.EnterRope(this);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerMovement player =
            other.GetComponent<PlayerMovement>();

        if (player != null)
            player.EnterRope(this);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        PlayerMovement player =
            other.GetComponent<PlayerMovement>();

        if (player != null)
            player.ExitRope(this);
    }
}
