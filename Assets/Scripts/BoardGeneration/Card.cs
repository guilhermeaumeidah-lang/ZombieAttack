using UnityEngine;
using System.Collections;

public class Card : MonoBehaviour
{
    private float flipDuration = 0.5f;
    private float jumpHeight = 4f;
    private bool isRevealed = false;

    public void Reveal()
    {
        if (isRevealed) return;

        isRevealed = true;
        StartCoroutine(FlipCard());
    }

    private IEnumerator FlipCard()
    {
        yield return new WaitForSeconds(2f);

        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, 180f);

        Vector3 startPos = transform.position;

        float elapsed = 0f;

        while (elapsed < flipDuration)
        {
            
            elapsed += Time.deltaTime;

            float t = elapsed / flipDuration;

            // Rotate
            transform.rotation =
                Quaternion.Slerp(startRot, targetRot, t);

            // Jump
            float height =
                Mathf.Sin(t * Mathf.PI) * jumpHeight;

            transform.position =
                startPos + Vector3.up * height;
            
            yield return null;
        }

        // Final correction
        transform.rotation = targetRot;
        transform.position = startPos;
    }
}