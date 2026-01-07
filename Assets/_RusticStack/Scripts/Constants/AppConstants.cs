using UnityEngine;
namespace RusticStack.Constant
{
    [CreateAssetMenu(fileName = "AppConstants", menuName = "RusticStack/AppConstants")]
    public sealed class AppConstants : ScriptableObject
    {
     [Header("App Settings")]   
     [NotEditable] public float splashScreenDuration = 3f;
     [NotEditable] public string appVersion = "1.0.0";
     [NotEditable] public string defaultLanguage = "en";
     [NotEditable] public int valueZero = 0;

    }
}