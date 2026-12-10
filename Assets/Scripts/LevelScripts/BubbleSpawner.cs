/*using UnityEngine;

public class BubbleSpawner : MonoBehaviour

{
    public GameObject bubble;
    public Transform ball;

    void OnTriggerEnter(Collider other)
    {        if (!other.CompareTag("Bubble") && !other.CompareTag("Bumper") && !other.CompareTag("Paddle"))
        {
            Instantiate(bubble, ball.position, Quaternion.Euler(90, 0, 0));
        }

    }


} */

using UnityEngine;
using System.Collections.Generic;

public class BubbleSpawner : MonoBehaviour
{
    public float launchSpeed = 12f;
    public float spawnOffset = 1.0f;
    public float cooldown = 0.5f;
    
    public List<GameObject> Bubbles = new List<GameObject>();

    Rigidbody rb;
    float lastSpawn = -99f;

    void Awake() => rb = GetComponent<Rigidbody>();

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("BubbleSpot")) return;
        if (Time.time - lastSpawn < cooldown) return;
        lastSpawn = Time.time;

        Vector3 dir = other.transform.right;   // the spot's red arrow = launch direction
        Vector3 spawnPos = rb.position - dir * spawnOffset;
        spawnPos.z = 0f;

        GameObject prefab = Bubbles[Random.Range(0, Bubbles.Count)];
        Instantiate(prefab, spawnPos, prefab.transform.rotation);
        rb.linearVelocity = dir * launchSpeed;
    }
}
