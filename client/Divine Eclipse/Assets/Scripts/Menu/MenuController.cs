using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Starts the menu: the first screen asks which server to use.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class MenuController : MonoBehaviour
    {
        void Start()
        {
            Application.targetFrameRate = 60;
            SettingsScreen.ApplySaved();
            new Flow(GetComponent<UIDocument>().rootVisualElement).Go(new SplashScreen());
        }
    }
}
