using System.Collections;
using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    private float xBounds = 20.0f;
    private float zBounds = 12.0f;
    public ParticleSystem collisionEffect;

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x > xBounds ||  
            transform.position.x < -xBounds ||
            transform.position.z > zBounds ||
            transform.position.z < -zBounds)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Instantiate(collisionEffect, transform.position, collisionEffect.transform.rotation);
            Destroy(collision.gameObject);
            gameObject.SetActive(false);
            collisionEffect.Play();
            GameManager.Instance.IncreaseScore();
        }
    }
}
