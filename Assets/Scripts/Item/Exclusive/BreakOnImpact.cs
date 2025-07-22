using UnityEngine;

public class BreakOnImpact : MonoBehaviour
{
    public float breakForceThreshold = 10f;
    public GameObject fracturedVersion;

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody ownRb = GetComponent<Rigidbody>();
        if (ownRb == null) return;

        float impactForce = ownRb.mass * collision.relativeVelocity.magnitude;

        if (impactForce > breakForceThreshold)
        {
            BreakObject();
        }
    }

    void BreakObject()
    {
        GameObject fractured = Instantiate(fracturedVersion, transform.position, transform.rotation);

        // Copy momentum to each shard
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