using UnityEngine;
using UnityEngine.SceneManagement;
using Mirror;

public class SceneLoader : MonoBehaviour
{

    public static void LocalLoad(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public static void GlobalLoad(string sceneName)
    {
        if (NetworkServer.active && NetworkManager.singleton != null)
        {
            NetworkManager.singleton.ServerChangeScene(sceneName);
        }
    }

    public static void Quit()
    {
        Application.Quit();
    }
}
