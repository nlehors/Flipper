using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public LevelManager levelManager;

    void OnTriggerEnter(Collider other)
    {
        Destroy(other.gameObject);
        
        levelManager.LoseLife();
    }
}
