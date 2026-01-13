using UnityEngine;

public class SamplePhysicsOverlap : MonoBehaviour
{
    public float radius = 5f;
    public float damage = 50f;

    public GameObject explosionVFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("Explode", 1f);
    }

    void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Debug.Log("Damaged enemy: " + hit.name);
                MeshRenderer mesh = hit.GetComponent<MeshRenderer>();
                mesh.material.color = Color.red;

                Rigidbody enemyRB = hit.GetComponent<Rigidbody>();
                Vector3 dir = (this.transform.position - hit.transform.position).normalized;

                enemyRB.AddForce(dir * -1f * damage, ForceMode.Impulse);
            }
        }
        Instantiate(explosionVFX, transform.position, transform.rotation);
        Destroy(gameObject, 0.1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.color = Color.red;
    }
}
