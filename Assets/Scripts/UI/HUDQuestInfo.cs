using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
    public class HUDQuestInfo: MonoBehaviour
    {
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
        }
    }
}