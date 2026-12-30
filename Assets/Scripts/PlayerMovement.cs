using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 6f;
    public float rotateSpeed = 5f;

    void Update()
    {
        var kb = Keyboard.current;//replace this by InputAction later when we set up a proper input system
        Vector2 dir = new Vector2(
            (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0), 
            (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0)).normalized;

        Vector3 moveDir = new Vector3(dir.x, 0f, dir.y);
        transform.position += moveDir * speed * Time.deltaTime;

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDir),
            Time.deltaTime * rotateSpeed);
        
    }

}
