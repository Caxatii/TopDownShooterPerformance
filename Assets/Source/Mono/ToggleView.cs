using UnityEngine;

namespace Source.Presentation.View
{
    public class ToggleView : MonoBehaviour
    {
        [SerializeField] private Vector2 _offset;
        [SerializeField] private GameObject[] _objects;

        private bool _isToggled;
        
        public void Toggle()
        {
            if (_isToggled)
                ApplyOffset(-_offset);
            else
                ApplyOffset(_offset);

            _isToggled = !_isToggled;
        }

        private void ApplyOffset(Vector2 offset)
        {
            foreach (GameObject obj in _objects)
                obj.transform.position += (Vector3)offset;
        }
    }
}