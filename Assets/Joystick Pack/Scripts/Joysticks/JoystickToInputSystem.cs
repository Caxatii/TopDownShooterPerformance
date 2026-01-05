using UnityEngine;
using UnityEngine.InputSystem.OnScreen;

namespace Presentation.View.JoystickInput
{
    public class JoystickToInputSystem : OnScreenControl
    {
        [SerializeField] private Joystick _joystick;
        
        [field: SerializeField] protected override string controlPathInternal { get; set; }

        private void Update()
        {
            SendValueToControl(_joystick.Direction);
        }
    }
}