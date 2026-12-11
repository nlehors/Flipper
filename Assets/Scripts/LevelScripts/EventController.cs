using UnityEngine;
using UnityEngine.Events;

public class EventController : MonoBehaviour
{
    [SerializeField] UnityEvent onTriggerEnterEvent;
    [SerializeField] UnityEvent onTriggerExitEvent;
    [SerializeField] UnityEvent onCollisionEnterEvent;
    [SerializeField] UnityEvent onCollisionExitEvent;
    [SerializeField] UnityEvent onDestroy;
    [SerializeField] public int wallLife;

    [SerializeField] public Material cracks;
    [SerializeField] public Material cracks2;
    [SerializeField] public Material cracks3;
    [SerializeField] private GameObject particle;
    
    public LevelManager levelManager;
    public int level;
 
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter");
        onTriggerEnterEvent.Invoke();
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("OnTriggerExit");
        onTriggerExitEvent.Invoke();
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("OnCollisionEnter");
        onCollisionEnterEvent.Invoke();
        wallLife--;
        Instantiate(particle, transform.position, transform.rotation);
        if (wallLife == 2)
        { 
            GetComponent<Renderer>().material = cracks2;
        }
        if (wallLife == 1)
        {
            GetComponent<Renderer>().material = cracks3;
        }
        
        OnDestroy();
    }
    void OnCollisionExit(Collision collision)
    {
        Debug.Log("OnCollisionExit");
        onCollisionExitEvent.Invoke();
    }
    
    void OnDestroy()
    {
        if (wallLife < 1)
        {
            onDestroy.Invoke();
            Destroy(gameObject);
        }
    }
}