using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class RedEnergy : MonoBehaviour
{
    [SerializeField] GameObject[] deathEffect = new GameObject[2];
    private Collider[] enemyInRedEnergy;
    private void Start()
    {
        StartCoroutine(DestroyEnergy());
    }
    private void FixedUpdate()
    {
        enemyInRedEnergy = Physics.OverlapSphere(transform.position, 3.4f);
        foreach (var enemy in enemyInRedEnergy)
        {
            if (enemy.tag == "Enemy" || enemy.tag == "Player")
            {
                StartCoroutine(WaitAndKill(enemy));
            }
        }
    }
    private IEnumerator WaitAndKill(Collider enemy)
    {
        yield return new WaitForSeconds(1);
        if (enemy != null)
        {
            Instantiate(deathEffect[0], enemy.transform.position, Quaternion.identity);
            Instantiate(deathEffect[1], enemy.transform.position, Quaternion.identity);
            Destroy(enemy.gameObject);
        }
    }
    private IEnumerator DestroyEnergy()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }
}