using UnityEngine;

public class Bumper : MonoBehaviour
{
    public Vector3 force;
    public float strength = 1;
    public Animation animation;
    public int pointsValue = 100;
    
    [SerializeField] Material materialAngry;
    [SerializeField] Material materialSad;
    [SerializeField] private GameObject particle;

    void OnCollisionEnter(Collision collision)
    {
        force=(collision.transform.position - transform.position).normalized*strength;
        collision.rigidbody.AddForce(force, ForceMode.Impulse);
        BumperAnimation();
       
        ScoreManager.instance.GainPoints(100);
    }

    void BumperAnimation()
    {
        GetComponent<MeshRenderer>().material = materialSad;
        animation.Play();
        Instantiate(particle, transform.position, transform.rotation);
        Invoke(nameof(MaterialChange), 3.0f);
    }
    
    void MaterialChange()
    {
        GetComponent<MeshRenderer>().material = materialAngry;
    }
}
