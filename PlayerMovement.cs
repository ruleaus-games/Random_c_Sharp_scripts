using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] bool canMove;
    [SerializeField] float x;
    [SerializeField] float y;
    [SerializeField] float moveSpeed;

    void Start()
    {
        x = transform.position.x;
        y = transform.position.y;
    }

    void Update()
    {
        VectorLogic();
        PlayerMoveLogic();
        PlayerDefaultState();
    }

    void PlayerMoveLogic()
    {
        if (!canMove) return;

        Vector2 input = Vector2.zero;

        // Movement Input
        if (Input.GetKey(KeyCode.W))
        {
            input.y += 1;
        }
        if (Input.GetKey(KeyCode.S))
        {
            input.y -= 1;
        }
        if (Input.GetKey(KeyCode.A))
        {
            input.x -= 1;
        }
        if (Input.GetKey(KeyCode.D))
        {
            input.x += 1;
        }

        // Apply Normalized Movement
        if (input != Vector2.zero)
        {
            float delta = moveSpeed * Time.deltaTime;
            Vector2 move = input.normalized * delta;
            x += move.x;
            y += move.y;
        }
    }

    void PlayerDefaultState()
    {
        //Default Sprite Animation
    }

    void VectorLogic()
    {
        transform.position = new Vector3(x, y, transform.position.z);
    }
}