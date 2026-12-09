using UI.UI_Elements;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;

namespace UI
{
    public class HUDQuestInfo: MonoBehaviour
    {
        public IconDatabase iconDatabase;
        
        private GameManager _gameManager;
        
        public void OnEnable()
        {
            _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
            PanelRenderer renderer = GetComponent<PanelRenderer>();
            renderer.RegisterUIReloadCallback(RenderUI);
        }

        private void RenderUI(PanelRenderer _, VisualElement root, int version)
        {
            root.Q<VisualElement>("QuestHUD").dataSource = _gameManager.GetQuestManager();
            root.Q<VisualElement>("QuestTitle").dataSource = _gameManager.GetQuestManager();
            root.Q<VisualElement>("QuestDescription").dataSource = _gameManager.GetQuestManager();
            root.Q<VisualElement>("QuestProgress").dataSource = _gameManager.GetQuestManager();
        }

        #if UNITY_EDITOR
            [InitializeOnLoadMethod]
        #else
            [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        #endif
        public static void RegisterConverters()
        {
            var group = new ConverterGroup("Visibility");
            group.AddConverter((ref bool visible) => new StyleEnum<Visibility>(visible ? Visibility.Visible : Visibility.Hidden));
            ConverterGroups.RegisterConverterGroup(group);
            var descriptionGroup = new ConverterGroup("Description With Keybinds");
            descriptionGroup.AddConverter((ref string description) =>
            {
                IconLabel label = new IconLabel();
                label.value = description;
                return label;
            });
            ConverterGroups.RegisterConverterGroup(descriptionGroup);
        }
    }
}