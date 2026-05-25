using System.Collections.Generic;
using UnityEngine;
[ExecuteAlways]
public class GridGenerator : MonoBehaviour
{
    [SerializeField] private GameObject Card;
    [SerializeField] private int GridWidth;
    [SerializeField] private int GridHeight;
    [SerializeField] private float GridSpacingHorizontal;
    [SerializeField] private float GridSpacingVertical;
    [SerializeField] private bool GenerateBoard;

    private List<GameObject> Cards = new List<GameObject>();

    private void OnEnable()
    {
        ClearBoard();
        GenerateNewBoard();
    }

    private void Update()
    {
        if (GenerateBoard)
        {
            ClearBoard();
            GenerateNewBoard();
            GenerateBoard = false;
        }

    }

    public int GetCardCount()
    {
        return Cards.Count;
    }

    // Assumes Coordinates (x,y) in which 1 <= x <= BoardSize, 1 <= y <= BoardSize
    public Card GetCardByCoord(int x, int y)
    {
        if (Cards.Count < GridWidth * GridHeight)
            return null;

        if (x < 1 || x > GridWidth || y < 1 || y > GridHeight)
            return null;

        int cardNum = (y - 1) * GridWidth + (x - 1);

        return Cards[cardNum].GetComponent<Card>();
    }

    private void GenerateNewBoard()
    {
        if (transform.childCount != 0)
            return;

        float xOffset = transform.position.x;
        float zOffset = transform.position.z;
        float height = transform.position.y;

        for (int y = 0; y < GridHeight; y++)
        {
            for (int x = 0; x < GridWidth; x++)
            {
                float worldX = x * GridSpacingHorizontal + xOffset;
                float worldZ = -y * GridSpacingVertical + zOffset;

                GameObject newCard = Instantiate(Card, new Vector3(worldX, height, worldZ), Quaternion.identity);

                newCard.transform.SetParent(transform);

                Cards.Add(newCard);
            }
        }
    }

    private void ClearBoard()
    {
        if (transform.childCount == 0) return;

        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }

        Cards.Clear();
    }
}
