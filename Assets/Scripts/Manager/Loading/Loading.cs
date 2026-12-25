using System.Collections;
using UnityEngine;
using Mirror;

public class Loading : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string menuSceneName = "Menu";
    [SerializeField] private float maxWaitTime = 15f;

    private static bool hasLoaded = false;

    private void Start()
    {
        if (hasLoaded)
        {
            SceneLoader.LocalLoad(menuSceneName);
            return;
        }

        hasLoaded = true;
        RegisterAllNetworkPrefabsFromResources();
        StartCoroutine(WaitForTransportAndLoadMenu());
    }

    private void RegisterAllNetworkPrefabsFromResources()
    {
        if (NetworkManager.singleton == null) return;

        Object[] prefabs = Resources.LoadAll("", typeof(GameObject));
        foreach (Object obj in prefabs)
        {
            GameObject go = obj as GameObject;
            if (go == null || !go.TryGetComponent(out NetworkIdentity _)) continue;

            if (NetworkManager.singleton.playerPrefab == go) continue;

            if (!NetworkManager.singleton.spawnPrefabs.Contains(go))
            {
                NetworkManager.singleton.spawnPrefabs.Add(go);
            }
        }
    }

    private IEnumerator WaitForTransportAndLoadMenu()
    {
        float timer = 0f;

        while ((Transport.active == null || !Transport.active.Available()) && timer < maxWaitTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (Transport.active != null && Transport.active.Available())
        {
            Debug.Log("Connecting...");
        }
        else
        {
            Debug.LogWarning("Can not connect, returning to Menu...");
        }

        SceneLoader.LocalLoad(menuSceneName);
    }
}
