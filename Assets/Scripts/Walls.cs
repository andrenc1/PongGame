using UnityEngine;

public class Walls : MonoBehaviour
{
    public GameManager GameManager;

    private void Awake()
    {
        if (GameManager == null)
            GameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {

        if (other.gameObject.tag == "Ball")
        {      

            if (CompareTag("IAWall"))
            {
                GameManager.PlayerPoint();
            }

            if (CompareTag("PlayerWall"))
            {
                GameManager.AIPoint();
            }


            other.gameObject.GetComponent<Ball>().ResetBall();
        }
    }

}
