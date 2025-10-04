using UnityEngine;
/// <summary>
/// use the color selected by player (using CarColorPickerGUI script) to apply it to the car body paint renderer
/// else, if useRandom it will create one (used for all AI cars)
/// </summary>
namespace SpinMotion
{
    public class CarColor : MonoBehaviour
    {
        public bool useRandom;
        [Header("AI Car Settings")]
        public Color aiCarColor = Color.gray; // Default grey for AI cars

        void Awake()
        {
            if (TryGetComponent<Renderer>(out var renderer))
            {
                if (useRandom)
                {
                    // Generate random color
                    renderer.material.color = new Color(Random.value, Random.value, Random.value);
                }
                else if (IsAICar())
                {
                    // AI cars use grey color
                    renderer.material.color = aiCarColor;
                }
                else
                {
                    // Player car uses selected color
                    renderer.material.color = CarColorPickerGUI.SelectedCarColor;
                }
            }
        }
        
        private bool IsAICar()
        {
            // Check if this car has CarAIControl component (AI cars)
            return GetComponent<CarAIControl>() != null;
        }
    }
}