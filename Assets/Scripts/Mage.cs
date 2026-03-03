using UnityEngine;

public abstract class Mage : MonoBehaviour
{
    private float moveSpeed = 7.0f;
    private float xMoveRange = 17.0f;
    private float zMoveRange = 9.0f;
    private Vector3 projectileOffset = new Vector3(0, 0, 5);

    protected float damage = 10.0f;
    protected int health = 5;
    protected Color baseColor;
    protected MeshRenderer meshRenderer;
    protected Material material;
    protected SpawnManager spawnManager;

    public GameObject projectile;

    public virtual void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        Material material = meshRenderer.material;
        material.color = baseColor;

        spawnManager = GameObject.Find("Spawn Manager").GetComponent<SpawnManager>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W) && transform.position.z < zMoveRange)
        {
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.A) && transform.position.x > -xMoveRange)
        {
            transform.Translate(Vector3.left * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.S) && transform.position.z > -zMoveRange)
        {
            transform.Translate(Vector3.back * moveSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.D) && transform.position.x < xMoveRange)
        {
            transform.Translate(Vector3.right * moveSpeed * Time.deltaTime, Space.World);
        }

        if (Input.GetMouseButtonDown(1))
        {
            Attack();
        }

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.LookAt(new Vector3(mousePos.x, 0.5f, mousePos.z));
    }

    protected void Attack() // ABSTRACTION
    {
        GameObject pooledProjectile = ObjectPooler.SharedInstance.GetPooledObject();
        if (pooledProjectile != null)
        {
            Rigidbody projectileRb = pooledProjectile.GetComponent<Rigidbody>();
            projectileRb.linearVelocity = Vector3.zero;
            pooledProjectile.SetActive(true);
            pooledProjectile.transform.position = transform.position + transform.TransformDirection(projectileOffset);
            projectileRb.AddForce(transform.forward * 25, ForceMode.Impulse);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            GameManager.Instance.GameOver();
        }
    }
}
