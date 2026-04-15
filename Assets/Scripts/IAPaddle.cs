using UnityEngine;

public class IAPaddle : MonoBehaviour
{
    private Transform ball;

    [Header("Movimento")]
    [Tooltip("Velocidade máxima do paddle")]
    public float speed;

    [Tooltip("Zona morta")]
    public float deadZone = 0.12f;

    [Tooltip("Previsão")]
    public float predictionFactor = 0.12f;

    [Tooltip("Tempo de suavização do movimento")]
    public float smoothTime = 0.05f;

    [Tooltip("Se true, usa Rigidbody2D.MovePosition em FixedUpdate")]
    public bool useRigidbody = true;

    private float velocityY = 0f;
    private Rigidbody2D rb;

    void Start()
    {
        var go = GameObject.FindGameObjectWithTag("Ball");
        if (go != null) ball = go.transform;

        if (useRigidbody)
            TryGetComponent(out rb);
    }

    void Update()
    {

        if (ball == null) return;

        Vector2 ballVel = Vector2.zero;
        var ballRb = ball.GetComponent<Rigidbody2D>();
        if (ballRb != null) ballVel = ballRb.linearVelocity;

        float targetY = ball.position.y + ballVel.y * predictionFactor;
        float currentY = transform.position.y;


        float distance = targetY - currentY;
        if (Mathf.Abs(distance) <= deadZone) return;


        float newY = Mathf.SmoothDamp(currentY, targetY, ref velocityY, smoothTime, speed);


        if (rb == null || !useRigidbody)
        {
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
        else
        {

            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }

    void FixedUpdate()
    {
        if (useRigidbody && rb != null)
        {
            Vector2 targetPos = new Vector2(transform.position.x, transform.position.y);
            rb.MovePosition(targetPos);
        }
    }
}