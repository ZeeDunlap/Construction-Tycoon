using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
    [CreateAssetMenu(fileName = "IconDatabase", menuName = "Icon Database")]
    public class IconDatabase: ScriptableObject
    {
        
        [SerializeField]
        public Dictionary<string, Texture2D> icons = new() ;
        
        public Texture2D GetIcon(string iconId)
        {
            if (icons.ContainsKey(iconId))
            {
                return icons[iconId];
            }
            else
            {
                return new Texture2D(32, 32);
            }
        }
    }
}