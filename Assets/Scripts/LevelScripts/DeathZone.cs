using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public LevelManager levelManager;
    [SerializeField] private GameObject particle;
    
    void OnTriggerEnter(Collider other)
    {
        Destroy(other.gameObject);
        Instantiate(particle, transform.position + new Vector3(0,0,-5), transform.rotation);
        levelManager.LoseLife();
    }
}
