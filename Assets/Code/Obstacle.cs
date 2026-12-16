using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public GameObject playerExplosion;
    public float maxScale = 1.3f;
    public float minScale = 0.7f;
    public float maxRotation = 180f;
    public float minRotation = 0f;

    void Start()
    {
        RandomSize();
        RandomRotation();
    }

    void RandomSize()
    {
        float scaleFactor = Random.Range(minScale, maxScale);
        transform.localScale = (Vector2)transform.localScale * scaleFactor;
    }

    void RandomRotation()
    {
        float rotationFactor = Random.Range(minRotation, maxRotation);
        transform.localEulerAngles = Vector3.forward * rotationFactor;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            GameObject player = collision.gameObject;
            GameObject effect = Instantiate(playerExplosion, player.transform.position, player.transform.rotation);
            GameController.Instance.GameOver();
            Destroy(effect, 5);
            Destroy(player);
        }
    }
}
