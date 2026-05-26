using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private GameObject _boardOb;
    [SerializeField] public int posX;
    [SerializeField] public int posY;

    
    private enum Direction { UP, DOWN, LEFT, RIGHT };
    private Direction _direction = Direction.LEFT;


    // Update is called once per frame
    void Update()
    {
        List<PlayerController.Input> inputs = PlayerController.GetInputs();
        GridGenerator board = _boardOb.GetComponent<GridGenerator>();
        GoToCoords();

        foreach (PlayerController.Input input in inputs)
        {
            if (input == PlayerController.Input.UP || input == PlayerController.Input.DOWN || input == PlayerController.Input.LEFT || input == PlayerController.Input.RIGHT)
                DeselectTileInDirection();
            else
                continue;

            switch (input)
            {
                case PlayerController.Input.UP:
                    _direction = Direction.UP;
                    break;
                case PlayerController.Input.DOWN:
                    _direction = Direction.DOWN;
                    break;
                case PlayerController.Input.LEFT:
                    _direction = Direction.LEFT;
                    break;
                case PlayerController.Input.RIGHT:
                    _direction = Direction.RIGHT;
                    break;
                default:
                    break;
            }

            SelectTileInDirection();
        }

        
    }

    void GoToCoords()
    {
        
        if (!_boardOb)
        {
            Debug.Log("NO BOARD OBJECT");
            return;
        }
        GridGenerator board = _boardOb.GetComponent<GridGenerator>();
        if (!board)
        {
            Debug.Log("NO BOARD");
            return;
        }
        float heightOffset = 0.6f;
        float xOffset = 0.5f;
        float zOffset = -1.5f;
        Card targetCard = board.GetCardByCoord(posX, posY);
        if (!targetCard)
        {
            Debug.Log("NO CARD");
            return;
        }
        transform.position = new Vector3(targetCard.transform.position.x + xOffset, targetCard.transform.position.y + heightOffset, targetCard.transform.position.z + zOffset);
    }
    
    void SelectTileInDirection()
    {
        if (!IsNextPosValid())
        {
            RotateLookDirection90();
            SelectTileInDirection();
        }
            
        GridGenerator board = _boardOb.GetComponent<GridGenerator>();

        switch (_direction)
        {
            case Direction.UP:
                board.GetCardByCoord(posX, posY + 1).EnableHighlight();
                break;
            case Direction.DOWN:
                board.GetCardByCoord(posX, posY - 1).EnableHighlight();
                break;
            case Direction.LEFT:
                board.GetCardByCoord(posX + 1, posY).EnableHighlight();
                break;
            case Direction.RIGHT:
                board.GetCardByCoord(posX - 1, posY).EnableHighlight();
                break;
            default:
                break;
        }
    }

    void DeselectTileInDirection()
    {

        GridGenerator board = _boardOb.GetComponent<GridGenerator>();

        switch (_direction)
        {
            case Direction.UP:
                board.GetCardByCoord(posX, posY + 1).DisableHighlight();
                break;
            case Direction.DOWN:
                board.GetCardByCoord(posX, posY - 1).DisableHighlight();
                break;
            case Direction.LEFT:
                board.GetCardByCoord(posX + 1, posY).DisableHighlight();
                break;
            case Direction.RIGHT:
                board.GetCardByCoord(posX - 1, posY).DisableHighlight();
                break;
            default:
                break;
        }
    }

    bool IsNextPosValid()
    {
        GridGenerator board = _boardOb.GetComponent<GridGenerator>();

        switch (_direction)
        {
            case Direction.UP:
                if (posY + 1 > board.GridHeight) return false;
                break;
            case Direction.DOWN:
                if (posY - 1 < 1) return false;
                break;
            case Direction.LEFT:
                if (posX + 1 > board.GridWidth) return false;
                break;
            case Direction.RIGHT:
                if (posX - 1 < 1) return false;
                break;
            default:
                break;
        }

        return true;
    }

    void RotateLookDirection90()
    {
        switch (_direction)
        {
            case Direction.UP:
                _direction = Direction.RIGHT;
                break;
            case Direction.DOWN:
                _direction = Direction.LEFT;
                break;
            case Direction.LEFT:
                _direction = Direction.UP;
                break;
            case Direction.RIGHT:
                _direction = Direction.DOWN;
                break;
            default:
                break;
        }
    }

}
