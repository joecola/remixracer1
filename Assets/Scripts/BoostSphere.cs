using System.Collections;
using UnityEngine;

namespace SpinMotion
{
    public class BoostSphere : MonoBehaviour
    {
        [Header("Boost Settings")]
        [SerializeField] private float boostMultiplier = 1.5f; // 150% of top speed
        [SerializeField] private float boostDuration = 2f; // seconds
        
        [Header("Optional Visual/Audio")]
        [SerializeField] private GameObject boostEffect; // Optional particle effect
        [SerializeField] private AudioClip boostSound; // Optional sound
        
        [Header("Respawn Settings (Optional)")]
        [SerializeField] private bool shouldRespawn = true;
        [SerializeField] private float respawnDelay = 10f;
        [SerializeField] private GameObject visualMesh; // Reference to the sphere mesh
        
        private bool isActive = true;

        private void Start()
        {
            // Make sure this GameObject has a trigger collider
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isActive) return; // Don't activate if on cooldown
            
            // Only affect the player car
            if (!other.CompareTag("Player")) return;
            
            // Check if the object has a CarController component
            CarController carController = other.GetComponent<CarController>();
            
            if (carController != null)
            {
                // Start the boost coroutine
                StartCoroutine(ApplyBoost(carController));
                
                if (shouldRespawn)
                {
                    StartCoroutine(RespawnCooldown());
                }
                else
                {
                    // Destroy or disable if not respawning
                    gameObject.SetActive(false);
                }
            }
        }

        private IEnumerator ApplyBoost(CarController carController)
        {
            // Get the rigidbody
            Rigidbody rb = carController.GetComponent<Rigidbody>();
            
            if (rb == null)
            {
                Debug.LogError("CarController doesn't have a Rigidbody!");
                yield break;
            }
            
            // Store the original top speed
            float originalTopSpeed = carController.m_Topspeed;
            
            // Calculate boosted speed
            float boostedSpeed = originalTopSpeed * boostMultiplier;
            
            // Set the new top speed limit
            carController.m_Topspeed = boostedSpeed;
            
            // Immediately boost the current velocity to the new maximum
            // Get current direction of movement
            Vector3 currentDirection = rb.linearVelocity.normalized;
            
            // Convert boosted speed from MPH/KPH to Unity units per second
            // The CarController uses 2.23693629f to convert to MPH
            float boostedVelocityMagnitude = boostedSpeed / 2.23693629f;
            
            // Apply the boosted velocity in the current direction
            rb.linearVelocity = currentDirection * boostedVelocityMagnitude;
            
            // Optional: Play sound effect
            if (boostSound != null)
            {
                AudioSource.PlayClipAtPoint(boostSound, transform.position);
            }
            
            // Optional: Spawn visual effect
            if (boostEffect != null)
            {
                GameObject effect = Instantiate(boostEffect, carController.transform.position, Quaternion.identity);
                Destroy(effect, boostDuration);
            }
            
            Debug.Log($"Boost activated! Speed: {originalTopSpeed} -> {boostedSpeed} | Velocity magnitude: {rb.linearVelocity.magnitude}");
            
            // Wait for boost duration
            yield return new WaitForSeconds(boostDuration);
            
            // Restore original top speed
            carController.m_Topspeed = originalTopSpeed;
            
            Debug.Log($"Boost ended. Speed restored to: {originalTopSpeed}");
        }
        
        private IEnumerator RespawnCooldown()
        {
            isActive = false;
            
            // Hide the boost sphere
            if (visualMesh != null)
            {
                visualMesh.SetActive(false);
            }
            else
            {
                // If no specific mesh reference, hide the whole object's renderer
                Renderer renderer = GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.enabled = false;
                }
            }
            
            // Wait for respawn
            yield return new WaitForSeconds(respawnDelay);
            
            // Show the boost sphere again
            if (visualMesh != null)
            {
                visualMesh.SetActive(true);
            }
            else
            {
                Renderer renderer = GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.enabled = true;
                }
            }
            
            isActive = true;
        }
    }
}

