
using UnityEngine;

public class Artifact : MonoBehaviour
{
    public float interactionRange = 1.5f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.15f;

    private Transform player;
    private Vector3 startPosition;
    private bool collected;

    void Start()
    {
        startPosition = transform.position;

        GameObject obj =
            GameObject.FindGameObjectWithTag("Player");

        if (obj != null)
            player = obj.transform;
    }

    void Update()
    {
        if (collected || player == null)
            return;

        if (GameManager.Instance == null ||
            GameManager.Instance.IsGameOver)
            return;

        transform.position = startPosition +
            Vector3.up *
            Mathf.Sin(Time.time * bobSpeed) *
            bobHeight;

        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        if (distance <= interactionRange &&
            Input.GetKeyDown(KeyCode.E))
        {
            collected = true;

if (TimePopupManager.Instance != null)
{
    TimePopupManager.Instance.ShowPopup(
        transform.position,
        "+5s!"
    );
}

PlayerAnimation playerAnim =
    player.GetComponent<PlayerAnimation>();

if (playerAnim != null)
{
    playerAnim.PlayTake();
}
GameManager.Instance.CollectArtifact();

Destroy(gameObject);
        }
    }
}
