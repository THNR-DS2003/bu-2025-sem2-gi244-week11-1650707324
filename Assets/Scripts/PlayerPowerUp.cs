using UnityEngine;

public class PlayerPowerUp : MonoBehaviour
{
    public GameObject powerupIndicator;

    void Start()
    {
        powerupIndicator.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("PowerUp"))
        {
            Destroy(other.gameObject);
            StartCoroutine(PowerupCountdownRoutine());
        }
    }

    System.Collections.IEnumerator PowerupCountdownRoutine()
    {
        powerupIndicator.SetActive(true);
        yield return new WaitForSeconds(7);
        powerupIndicator.SetActive(false);
    }

    void Update()
    {
       
        if (powerupIndicator.activeSelf)
        {
            powerupIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);
        }
    }
}
