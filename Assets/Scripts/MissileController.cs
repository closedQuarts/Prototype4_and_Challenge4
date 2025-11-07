using UnityEngine;
using System.Collections;
public class MissileController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float speed = 10.0f;
    private GameObject target;
    private float rotationSpeed = 3.0f;
    private float lifetime = 5.0f;
    public ParticleSystem smokeParticle;
    void Start()
    {
        Destroy(gameObject, lifetime);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            Vector3 direction = (target.transform.position - transform.position);
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
            transform.Translate(Vector3.forward * speed * Time.deltaTime);

        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetTarget(GameObject enemyTarget)
    {
        target = enemyTarget;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == target)
        {
            Destroy(collision.gameObject);
            smokeParticle.Stop();
        }
    }
}
