using UnityEngine;
using System.Collections;
using Random = UnityEngine.Random;
using DG.Tweening;
public class Ball : MonoBehaviour
{
    public GameObject explosion;
    public float speed;
    public TrailRenderer trail;
    public SpriteRenderer sprite;

    [Header("Audios")]
    public AudioSource audioSource;
    public AudioClip explode;
    public AudioClip ballHit;
    public AudioClip gameOver;

    private Rigidbody2D rig;
   
    private void Awake() {
        rig = GetComponent<Rigidbody2D>();
    }

    
    void Start()
    {
        StartCoroutine(PlayBall());
    }

    void Launch()
    {

        audioSource.PlayOneShot(ballHit);

        Vector2 direction = Vector2.zero;
       
        if (Random.value < 0.5f)
        {
            direction = Vector2.left;
        }
        
        else
        {
            direction = Vector2.right;
        }   
        
        direction.y = Random.Range(-0.5f, 0.5f);

        rig.linearVelocity = direction * speed;
    }

    public void ResetBall()
    {
        PlayExplode();
        GameObject exp = Instantiate(explosion, transform.position, transform.rotation);
        Destroy(exp, 2f);

        rig.linearVelocity = Vector2.zero;
        trail.Clear();
        trail.enabled = false;
        transform.position = Vector2.zero;
        trail.enabled = true;

        StartCoroutine(PlayBall());
    }

    
    public void PauseBall()
    {
        rig.linearVelocity = Vector2.zero;
        StopAllCoroutines();

        if (trail != null) trail.enabled = false;
        if (sprite != null) sprite.enabled = false;
    }

    IEnumerator PlayBall()
    {
        
        if (sprite != null) sprite.enabled = true;
        yield return new WaitForSeconds(0.5f);
        if (sprite != null) sprite.enabled = false;
        yield return new WaitForSeconds(0.5f);
        if (sprite != null) sprite.enabled = true;
        yield return new WaitForSeconds(0.5f);
        if (sprite != null) sprite.enabled = false;
        yield return new WaitForSeconds(0.5f);
        if (sprite != null) sprite.enabled = true;


        Launch();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Paddle")   
        {
            other.gameObject.GetComponent<PaddleJuice>().PlayHitEffect();

            BallJuice();
        }

        if (other.gameObject.layer == 6)
        {
            BallJuice();
        }
    }


    void BallJuice() 
    {

        audioSource.PlayOneShot(ballHit);

        sprite.transform.DOKill();
        sprite.transform.localScale = Vector3.one;
        sprite.transform.DOScale(1.8f, 0.1f).SetLoops(2, LoopType.Yoyo);


        Camera.main.transform.DOKill();
        Camera.main.transform.DOShakePosition(
            0.1f,
            0.2f,
            10,
            90,
            false,
            true

            );

    }

   void PlayExplode()
    {
        audioSource.PlayOneShot(explode);
        audioSource.PlayOneShot(gameOver);

    }
}
