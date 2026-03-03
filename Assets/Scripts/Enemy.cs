using UnityEngine;

public class Enemy : MonoBehaviour
{
    private float moveSpeed = 10.0f;
    private GameObject player;
    public ParticleSystem spawnEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        Instantiate(spawnEffect, transform.position, spawnEffect.transform.rotation);
        spawnEffect.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.IsGameActive)
        {
            Vector3 playerPos = player.transform.position;
            Vector3 moveDir = (player.transform.position - transform.position).normalized;
            transform.Translate(moveDir * moveSpeed * Time.deltaTime);
        }
    }
}
