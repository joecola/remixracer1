using UnityEngine;
/// <summary>
/// replace with your car controller brake input data to toggle mesh renderer brake lights
/// </summary>
namespace SpinMotion
{
    public class BrakeLight : MonoBehaviour
    {
        public CarController car; // reference to the car controller, must be dragged in inspector
        public Color brakeColor = Color.red; // color when braking
        public Color offColor = Color.black; // color when not braking

        private Renderer m_Renderer;
        private Material brakeLightMaterial;

        private void Start()
        {
            m_Renderer = GetComponent<Renderer>();
            brakeLightMaterial = m_Renderer.material;
            
            // Set initial color to off state
            brakeLightMaterial.color = offColor;
        }

        private void Update()
        {
            // Always keep the renderer enabled
            m_Renderer.enabled = true;
            
            // Change color based on brake input
            if (car.BrakeInput > 0f)
            {
                // Braking - use red color
                brakeLightMaterial.color = brakeColor;
            }
            else
            {
                // Not braking - use black color
                brakeLightMaterial.color = offColor;
            }
        }
    }
}