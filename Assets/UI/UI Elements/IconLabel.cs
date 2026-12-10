using Unity.Properties;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;

namespace UI.UI_Elements
{
    [UxmlElement]
    public partial class IconLabel : VisualElement, INotifyValueChanged<string>
    {
        private string _labelText = "";
        private readonly IconDatabase _icons = Resources.Load<IconDatabase>("Assets/Icons.asset");
        
        [UxmlAttribute, CreateProperty]
        public string value
        {
            get => _labelText;
            set
            {
                _labelText = value;
                Rebuild(value);
            }
        }
        
        private void Rebuild(string text)
        {
            if (text == null) return;
            IconTextBuilder.Build(
                this,
                text,
                _icons.GetIcon);
        }
        
        public void SetValueWithoutNotify(string newValue)
        {
            _labelText = newValue;
            Rebuild(_labelText);
        }
    }   
}
