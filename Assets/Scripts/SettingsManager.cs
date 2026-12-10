using AmbientSounds;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

namespace DefaultNamespace
{
    public class SettingsManager: MonoBehaviour
    {
        [SerializeField] private AmbienceManager ambienceManager;

        [UxmlAttribute, CreateProperty]
        private float masterVolume
        {
            get => PlayerPrefs.GetFloat("MasterVolume", 1);
            set => PlayerPrefs.SetFloat("MasterVolume", value);
        }

        [UxmlAttribute, CreateProperty]
        private float musicVolume
        {
            get => PlayerPrefs.GetFloat("MusicVolume", 1);
            set => PlayerPrefs.SetFloat("MusicVolume", value);
        }
        
        [UxmlAttribute, CreateProperty]
        private float mouseSensitivity
        {
            set => PlayerPrefs.SetFloat("MouseSensitivity", value);
            get => PlayerPrefs.GetFloat("MouseSensitivity");
        }

        [UxmlAttribute, CreateProperty]
        private bool fullscreen
        {
            get => PlayerPrefs.GetInt("Fullscreen", 0) == 1;
            set => PlayerPrefs.SetInt("Fullscreen", value ? 1 : 0);
        }

        public void CloseSettings()
        {
            
        }
        

        public void Start()
        {
            ambienceManager.m_volume = masterVolume;
            if (fullscreen)
            {
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            }
            else
            {
                Screen.fullScreenMode = FullScreenMode.Windowed;
            }
        }
    }
}