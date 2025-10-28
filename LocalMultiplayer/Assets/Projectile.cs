using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 5f;

    private Vector3 moveDirection;

    void Start()
    {
        // Store the forward direction when spawned (ignoring Y rotation)
        moveDirection = transform.forward;
        moveDirection.Normalize();

        // Destroy after a while so projectiles don't live forever
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Move in stored direction
        transform.position += moveDirection * speed * Time.deltaTime;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
