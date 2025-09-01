using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb2d;
    InputAction moveAction;

    [SerializeField] float moveSpeed;
    [SerializeField] float flipSpeed;
    int targetDir = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        //eh ill remember how the new input system works in a bit

        rb2d.linearVelocityX += moveSpeed * Time.deltaTime * moveAction.ReadValue<Vector2>().x;
        if(rb2d.linearVelocityX != 0)
        {
            targetDir = (int)Mathf.Sign(rb2d.linearVelocity.x);
        }
        transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(1 * targetDir, 1, 1), flipSpeed * Time.deltaTime);
    }
}
