using TMPro;
using UnityEngine;

namespace Source.Presentation.View
{
    public class FloatToText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        public void SetText(float value)
        {
            _text.text = value.ToString();
        }
    }
}