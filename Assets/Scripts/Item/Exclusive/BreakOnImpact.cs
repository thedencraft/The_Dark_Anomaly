using UnityEngine;

public class BreakOnImpact : MonoBehaviour
{
    public float breakForceThreshold = 10f;
    public GameObject fracturedVersion;
    [SerializeField] GameObject Sound;
    [SerializeField] float soundVolume;

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody ownRb = GetComponent<Rigidbody>();
        if (ownRb == null) return;

        float impactForce = ownRb.mass * collision.relativeVelocity.magnitude;

        if (impactForce > breakForceThreshold)
        {
            GameObject sound = Instantiate(Sound, transform.position, Quaternion.identity);
            sound.GetComponent<SphereCollider>().radius = soundVolume;
            sound.transform.name = this.transform.name;
            Debug.Log(this.transform.name + "Broke");
            BreakObject(collision);
        }
    }

    void BreakObject(Collision collision)
    {
        GameObject fractured = Instantiate(fracturedVersion, transform.position, transform.rotation);

        // Point the water particle opposite of the collision normal
        Vector3 impactDirection = -collision.contacts[0].normal; // direction away from the wall
        if (fractured.GetComponent<Broken>() != null)
        {
            Transform particleTransform = fractured.GetComponent<Broken>().particle.transform;
            particleTransform.rotation = Quaternion.LookRotation(impactDirection);
        }

        // Copy momentum to shards
        Rigidbody originalRb = GetComponent<Rigidbody>();
        if (originalRb != null)
        {
            Vector3 velocity = originalRb.linearVelocity;
            Vector3 angularVelocity = originalRb.angularVelocity;

            foreach (Rigidbody rb in fractured.GetComponentsInChildren<Rigidbody>())
            {
                rb.linearVelocity = velocity;
                rb.angularVelocity = angularVelocity;
            }
        }

        Destroy(gameObject);
    }


}