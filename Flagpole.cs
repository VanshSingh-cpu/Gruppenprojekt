using System.Collections;
using UnityEngine;

public class Flagpole : MonoBehaviour
{
    public Transform flag;
    public Transform poleBottom;
    public Transform castle;
    public float speed = 6f;
    public int nextWorld = 1;
    public int nextStage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Player player))
        {
            StartCoroutine(MoveTo(flag, poleBottom.position));
            StartCoroutine(LevelCompleteSequence(player));
        }
    }

    private IEnumerator LevelCompleteSequence(Player player)
    {
        // Fully disable movement + collision handling
        player.enabled = false; // Triggers OnDisable in PlayerMovement: disables collider & makes kinematic

        // Slide down the flag
        yield return MoveTo(player.transform, poleBottom.position);

        // Small walk right
        yield return MoveTo(player.transform, player.transform.position + Vector3.right);

        // Step down (optional if terrain has height difference)
        yield return MoveTo(player.transform, player.transform.position + Vector3.right + Vector3.down);

        // Walk to the castle
        yield return MoveTo(player.transform, castle.position);

        // Hide player (simulate entering the castle)
        player.gameObject.SetActive(false);

        // Wait before ending the level
        yield return new WaitForSeconds(2f);

        GameManager.Instance.LoadLevel(nextWorld, nextStage);
    }

    private IEnumerator MoveTo(Transform subject, Vector3 destination)
    {
        while (Vector3.Distance(subject.position, destination) > 0.125f)
        {
            subject.position = Vector3.MoveTowards(subject.position, destination, speed * Time.deltaTime);
            yield return null;
        }

        subject.position = destination;
    }
}
