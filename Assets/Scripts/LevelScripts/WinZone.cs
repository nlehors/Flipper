using UnityEngine;

public class WinZone : MonoBehaviour
{
    public LevelManager levelManager;

    void OnTriggerEnter(Collider other)
    {
        Destroy(other.gameObject);
        levelManager.GameWin();
    }
}
