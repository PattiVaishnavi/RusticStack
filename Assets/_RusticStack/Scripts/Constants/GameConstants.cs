using UnityEngine;
namespace RusticStack.Constant
{
    [CreateAssetMenu(fileName = "GameConstants", menuName = "RusticStack/GameConstants")]
    public sealed class GameConstants : ScriptableObject
    {
        [Header("Player")]
        [NotEditable] public int playerMaxHealth = 100;
        [NotEditable] public float playerMoveSpeed = 5f;
        [NotEditable] public int scoreIncementer = 1;

        [Header("UI")]
        [NotEditable] public string gameTitle = "Rustic Stack";


        [Header("Audio")]
        public AudioSettings audio = new AudioSettings { masterVolume = 1f, sfxVolume = 1f };
    }
    [System.Serializable]
    public struct AudioSettings
    {
        public float masterVolume;
        public float sfxVolume;
    }
}

