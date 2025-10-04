using System.Collections;
using UnityEngine;
/// <summary>
/// Rotates HCTop 720 degrees over 200ms when the player car crosses a checkpoint
/// </summary>
namespace SpinMotion
{
    public class HCTopCheckpointRotator : MonoBehaviour
    {
        [Header("Game Events")]
        public GameEvents gameEvents;
        
        [Header("HCTop Settings")]
        public Transform hcTopTransform;
        public float rotationDuration = 0.2f; // 200ms
        public float rotationAmount = 720f; // 720 degrees (2 full rotations)
        
        [Header("Debug")]
        public bool enableDebugLogs = true;
        
        private bool isRotating = false;
        
        private void Awake()
        {
            if (gameEvents != null)
            {
                gameEvents.CheckpointPassedEvent.AddListener(OnCheckpointPassed);
            }
            else
            {
                Debug.LogError("GameEvents reference is missing on HCTopCheckpointRotator!");
            }
            
            if (hcTopTransform == null)
            {
                Debug.LogError("HCTop Transform reference is missing on HCTopCheckpointRotator!");
            }
        }
        
        private void OnDestroy()
        {
            if (gameEvents != null)
            {
                gameEvents.CheckpointPassedEvent.RemoveListener(OnCheckpointPassed);
            }
        }
        
        private void OnCheckpointPassed(int carRacePositionIndex, int checkpointNumber)
        {
            // Only trigger for player car (carRacePositionIndex = 0)
            if (carRacePositionIndex == 0)
            {
                if (enableDebugLogs)
                    Debug.Log($"Player crossed checkpoint {checkpointNumber}! Rotating HCTop...");
                
                StartCoroutine(RotateHCTop());
            }
        }
        
        private IEnumerator RotateHCTop()
        {
            // Prevent multiple rotations from overlapping
            if (isRotating)
            {
                if (enableDebugLogs)
                    Debug.Log("HCTop is already rotating, skipping this checkpoint rotation.");
                yield break;
            }
            
            isRotating = true;
            
            if (hcTopTransform == null)
            {
                Debug.LogError("Cannot rotate HCTop - transform reference is null!");
                isRotating = false;
                yield break;
            }
            
            // Store the initial rotation
            Quaternion startRotation = hcTopTransform.localRotation;
            
            // Calculate the target rotation (720 degrees around Y axis)
            Quaternion targetRotation = startRotation * Quaternion.Euler(0, rotationAmount, 0);
            
            float elapsedTime = 0f;
            
            // Rotate over the specified duration
            while (elapsedTime < rotationDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / rotationDuration;
                
                // Use smooth interpolation for the rotation
                hcTopTransform.localRotation = Quaternion.Slerp(startRotation, targetRotation, progress);
                
                yield return null;
            }
            
            // Ensure we end at exactly the target rotation
            hcTopTransform.localRotation = targetRotation;
            
            if (enableDebugLogs)
                Debug.Log("HCTop rotation completed!");
            
            isRotating = false;
        }
        
        // Public method to manually trigger rotation (for testing)
        [ContextMenu("Test Rotation")]
        public void TestRotation()
        {
            if (!isRotating)
            {
                StartCoroutine(RotateHCTop());
            }
        }
    }
}