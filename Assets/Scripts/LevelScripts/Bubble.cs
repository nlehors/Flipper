/*using UnityEngine;

public class Bubble : MonoBehaviour
{
    public Vector3 force;
    public float strength = 1;
    public Animation animation;

    void OnCollisionEnter(Collision collision)
    {
        force = (collision.transform.position - transform.position).normalized * strength;
        collision.rigidbody.AddForce(force, ForceMode.Impulse);

    }
} */

using UnityEngine;

public class Bubble : MonoBehaviour
{
    public float strength = 12f;
    public float maxSpeed = 25f;
    [SerializeField] Animation animation;
    [SerializeField] private GameObject particle;

    void OnCollisionEnter(Collision collision)
    {
        animation.Play();
        Instantiate(particle, transform.position + new Vector3(0,0,-5), transform.rotation);
        
        Rigidbody rb = collision.rigidbody;
        if (rb == null) return;

        Vector3 dir = rb.position - transform.position;
        dir.z = 0;                                   // remove if your game isn't top-down
        if (dir.sqrMagnitude < 0.0001f) dir = transform.up;   // safety fallback
        dir.Normalize();

        rb.linearVelocity = Vector3.ClampMagnitude(dir * strength, maxSpeed);
    
    }
}
