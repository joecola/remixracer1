using UnityEngine;

namespace SpinMotion
{
    [RequireComponent(typeof (CarController))]
    public class CarUserControl : MonoBehaviour
    {
        private CarController m_Car;

        private void Awake()
        {
            m_Car = GetComponent<CarController>();
        }

        private void FixedUpdate()
        {
            // Custom horizontal input using D-pad axis
            float h = GetCustomHorizontalInput();
            
            // Custom vertical input using A/B buttons
            float v = GetCustomVerticalInput();
            
#if !MOBILE_INPUT
            float handbrake = MobileInputManager.GetAxis("Jump");
            m_Car.Move(h, v, v, handbrake);
#else
            m_Car.Move(h, v, v, 0f);
#endif
        }
        
        private float GetCustomHorizontalInput()
        {
            // Use D-pad axis first (your new "d-pad steering" axis)
            float dpadInput = Input.GetAxis("d-pad steering");
            if (Mathf.Abs(dpadInput) > 0.1f)
            {
                return dpadInput;
            }
            
            // Fallback to original horizontal input (analog stick)
            return MobileInputManager.GetAxis("Horizontal");
        }
        
        private float GetCustomVerticalInput()
        {
            // A button (joystick button 1) = down (negative)
            if (Input.GetKey(KeyCode.Joystick1Button1))
            {
                return -1f;
            }
            // B button (joystick button 0) = up (positive)
            else if (Input.GetKey(KeyCode.Joystick1Button0))
            {
                return 1f;
            }
            
            // Fallback to original vertical input
            return MobileInputManager.GetAxis("Vertical");
        }
    }
}