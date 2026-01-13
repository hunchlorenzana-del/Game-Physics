using UnityEngine;

public class SampleTrigger : MonoBehaviour
{
    public float damaage = 50f;

    public MeshRenderer enemyMesh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SphereCollider sc = gameObject.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 5f;

        Destroy(gameObject, 0.5f);

    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            Rigidbody enemyRB = other.GetComponent<Rigidbody>();
            enemyMesh = other.GetComponent<MeshRenderer>();

            enemyMesh.material.color = Color.red;
            Debug.Log("Damage enemy: " + other.name);

            if(enemyRB != null)
            {
                Debug.Log("Yes");
            }
            else
            {
                Debug.Log("No");
            }
        }
    }
}
