using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public GameObject explosion;
    

    public float speed = 10f;


    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Obstacle")
        {
            GameObject effect = Instantiate(explosion, transform.position, transform.rotation);
            GameController.Instance.score += 1;
            GameController.Instance.scoreText.text = "Score: " + GameController.Instance.score.ToString();
            Destroy(effect, 5);
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Destroy(gameObject, 2f);
    }
    void Update()
    {
        transform.position = (Vector2)transform.position + Vector2.up * speed * Time.deltaTime;
    }
}
