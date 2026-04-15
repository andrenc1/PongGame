using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddle : MonoBehaviour
{
    public float speed;

    public float minY = -4.5f;
    public float maxY = 4.5f;

    private Vector2 directionInput;
    void Update()
    {
        float move = directionInput.y;
        Vector3 delta = Vector3.up * move * speed * Time.deltaTime;
        transform.position += delta;

        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;

        
    }

    public void OnMove(InputValue value)
    {
        directionInput = value.Get<Vector2>();
    }
}
