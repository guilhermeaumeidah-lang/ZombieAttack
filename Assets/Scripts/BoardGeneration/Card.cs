using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Card : MonoBehaviour
{
    [SerializeField] public List<Material> landMats = new List<Material>();
    [SerializeField] public List<Material> enemyMats = new List<Material>();
    [SerializeField] public List<Material> itemMats = new List<Material>();

    public enum CardType { LAND, ENEMY, ITEM };
    public CardType Type;
    public Material Mat;

    private float flipDuration = 0.5f;
    private float jumpHeight = 4f;
    private bool isRevealed = false;

    public void Updatematerial()
    {
        GameObject cardFront = transform.Find("CardFront").gameObject;
        Renderer rend = cardFront.GetComponent<Renderer>();
        rend.material = Mat;
    }

    public void EnableHighlight()
    {
        SetLayer("Outline");
    }

    public void DisableHighlight()
    {
        SetLayer("Default");
    }

    private void SetLayer(string layerName)
    {
        int layerIndex = LayerMask.NameToLayer(layerName);
        gameObject.layer = layerIndex;

        foreach (Transform child in gameObject.transform)
        {
            child.gameObject.layer = layerIndex;
        }
    }

    public void Reveal()
    {
        if (isRevealed) return;

        isRevealed = true;
        StartCoroutine(FlipCard());
    }

    private IEnumerator FlipCard()
    {
        yield return new WaitForSeconds(Random.Range(0.5f, 15.0f));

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