using DG.Tweening;
using UnityEngine;

public class PaddleJuice : MonoBehaviour
{
    public Transform paddleSprite;
    public float bounceForce;
    public void PlayHitEffect()
    {
        paddleSprite.transform.DOScale(1.3f, 0.1f).SetLoops(2, LoopType.Yoyo);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Ball")
        {
            Rigidbody2D ballRig = other.gameObject.GetComponent<Rigidbody2D>();
            float yOffset = other.transform.position.y - transform.position.y;
            float paffleHeight = GetComponent<BoxCollider2D>().bounds.size.y;
            float normalizedY = yOffset / (paffleHeight / 2f);

            Vector2 direction = new Vector2(Mathf.Sign(ballRig.linearVelocity.x), normalizedY).normalized;

            ballRig.linearVelocity = direction * bounceForce;
        }
    }
}
