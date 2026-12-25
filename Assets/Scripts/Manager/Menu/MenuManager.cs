using System;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private string connectorSceneName = "Connector";
 
    public void Play()
    {
        SceneLoader.LocalLoad(connectorSceneName);
    }
    public void Quit()
    {
        SceneLoader.Quit();
    }
}
