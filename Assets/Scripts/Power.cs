using UnityEngine;

public class Power : MonoBehaviour
{
    public GameObject powerupIndicator;
    private Vector3 offset = new Vector3(0, -0.5f, 0);

    void Start()
    {
        powerupIndicator.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            StartCoroutine(PowerupCountdownRoutine());
        }
    }

    System.Collections.IEnumerator PowerupCountdownRoutine()
    {
        powerupIndicator.SetActive(true);
        yield return new WaitForSeconds(5.0f);
        powerupIndicator.SetActive(false);
    }

    //void Update()
    //{
        
    //    if (powerupIndicator.activeSelf)
    //    {
    //        powerupIndicator.transform.position = transform.position + offset;
    //    }
    //}

}
