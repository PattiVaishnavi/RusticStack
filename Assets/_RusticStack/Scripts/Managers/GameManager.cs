using RusticStack.Constant;
using UnityEngine;
using Zenject;

namespace RusicStack.Managers
{
    public class GameManager : MonoBehaviour
    {
        [Inject] private AppConstants _appConstants;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            int val = _appConstants.valueZero;
            Debug.Log(val);
        }
    }
}

