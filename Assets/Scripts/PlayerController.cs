using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    public float speed;
    private GameObject focalPoint;
    public bool powerup;
    private float powerupStrength = 15.0f;
    public GameObject powerupIndicator;
    public GameObject homingMissilePrefab;
    //public ParticleSystem smokeParticle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
        
    }

    // Update is called once per frame
    void Update()
    {
        float forwardInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focalPoint.transform.forward * forwardInput * speed);
        powerupIndicator.transform.position = transform.position + new Vector3(0,-0.5f,0);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered with: " + other.gameObject.name);
        if (other.CompareTag("PowerUp"))
        {
            powerup = true;
            powerupIndicator.SetActive(true);
            Destroy(other.gameObject);
            StartCoroutine(Power());
            HomingMissile();
            //smokeParticle.Play();
        }
    }

    IEnumerator Power()
    {
        yield return new WaitForSeconds(7);
        powerup = false;
        powerupIndicator.gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && powerup)
        {
            Rigidbody enemyRigidbody = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = (collision.gameObject.transform.position - transform.position).normalized;

            Debug.Log("Collided with " + collision.gameObject.name
            + " with powerup set to " + powerup);
            enemyRigidbody.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);
        }
    }
    
    private void HomingMissile()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        if(enemies.Length > 0)
        {
            for(int i = 0; i < 3; i++) // 3 füze oluştur
            {
                int randomEnemeyIndex = Random.Range(0, enemies.Length);
                GameObject homingMissile = Instantiate(homingMissilePrefab,
                transform.position + Vector3.up, Quaternion.identity);
                MissileController missileController = homingMissile.GetComponent<MissileController>();
                
                if(missileController != null)
                {
                    missileController.SetTarget(enemies[randomEnemeyIndex].gameObject);
                }
            }
        }
    }
}
