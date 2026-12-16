using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public GameObject pickupEffect;

    void Awake()
    {
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            Player player = collision.GetComponent<Player>();
            GameController.Instance.score += 1;
            GameController.Instance.scoreText.text = "Score: " + GameController.Instance.score.ToString();
            GameObject effect = Instantiate(pickupEffect, transform.position, transform.rotation);
            Destroy(effect, 5);
            Destroy(gameObject);
            
        }
    }
}
