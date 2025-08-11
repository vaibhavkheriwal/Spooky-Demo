using System.Collections;
using UnityEngine;
public class PlayerCombat : MonoBehaviour
{
    [SerializeField] GameObject redEnergy;
    [SerializeField] Transform aim;
    private bool spawnEnergy = true;
    private void Start()
    {

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && spawnEnergy)
        {
            Instantiate(redEnergy, aim.position, Quaternion.identity);
            spawnEnergy = false;
            StartCoroutine(Wait());
        }
    }
    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(2);
        spawnEnergy = true;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Enemy")
        {
            Destroy(gameObject);
        }
    }
}