using UnityEngine;
using System.Collections;
public class StartupFlow : MonoBehaviour
{
    private void Start()
    { 
        AppStateManager.Instance.SetTutorialOnLoad();
    }
}
