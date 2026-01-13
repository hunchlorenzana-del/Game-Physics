using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class TowerDetection : MonoBehaviour
{
    public float targetRange = 5f;
    private float dis;

    private void Start()
    {
        InvokeRepeating("Scan", 0f, 3f);
    }

    private void Scan()
    {
        Collider[] enemiesInRange = Physics.OverlapSphere(transform.position, targetRange);
        float minDistance = Mathf.Infinity;

        GameObject closestEnemy = null;

        foreach (Collider enemy in enemiesInRange)
        {
            if (enemy.CompareTag("Enemy"))
            {
                float dis = Vector3.Distance(this.transform.position, enemy.transform.position);

                if(dis < minDistance)
                {
                    minDistance = dis;
                    closestEnemy = enemy.gameObject;
                }

            }
        }

        if (closestEnemy != null)
        {
            Debug.Log("Damaged enemy: " + closestEnemy.name);
            MeshRenderer mesh = closestEnemy.GetComponent<MeshRenderer>();
            mesh.material.color = Color.red;
            Destroy(closestEnemy.gameObject);
        }

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, targetRange);
        Gizmos.color = Color.red;
    }
}


