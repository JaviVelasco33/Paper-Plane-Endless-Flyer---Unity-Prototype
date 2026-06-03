using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindGeyser : MonoBehaviour
{
    [Header("Force Config")]
    public float UpwardForce = 6f;
    public float SpeedBoost = 5f;

    private void OnTriggerEnter(Collider other)
    {
        // check if the collider belongs to the player plane by looking for the PlaneController component in the parent hierarchy
        PlaneController plane = other.GetComponentInParent<PlaneController>();

        // If it can't find in the parent, look in the object itself just in case
        // Si no lo encuentra en el padre, busca en el propio objeto por si acaso
        if (plane == null)
        {
            plane = other.GetComponent<PlaneController>();
        }

        // If we found the plane and it's currently flying, we apply the geyser physics
        if (plane != null && plane.CurrentState == GameState.Flying)
        {
            Rigidbody rb = plane.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // 1. Reset the current downward velocity so the boost doesn't fight against gravity
                Vector3 currentVel = rb.velocity;
                rb.velocity = new Vector3(currentVel.x, Mathf.Max(0f, currentVel.y), currentVel.z);

                // 2. Apply a clean vertical impulse upwards
                rb.AddForce(Vector3.up * UpwardForce, ForceMode.Impulse);

                // 3. Give them a frontal speed boost in the direction they're currently flying
                plane.ApplyGeyserBoost(SpeedBoost);
            }
        }
    }
}
