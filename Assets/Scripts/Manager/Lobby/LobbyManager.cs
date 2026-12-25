using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Mirror;

public class LobbyManager : MonoBehaviour
{
    public static LobbyManager instance { get; private set; }

    [Header("UI Elements")]
    [SerializeField] private Button startButton;
    [SerializeField] private TMP_Text startButtonText;

    [Header("Scene Settings")]
    [SerializeField] private string gameplaySceneName = "Gameplay";

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        if (startButton != null)
        {
            startButton.interactable = NetworkServer.active;
            if (startButtonText != null)
                startButtonText.text = NetworkServer.active ? "Start" : "Waiting for host...";
        }
    }

    public void StartGame()
    {
        if (!NetworkServer.active) return;

        int totalPlayers = NetworkServer.connections.Count;
        Prefs.SetInt(PP.PLAYER_COUNT, totalPlayers);

        SceneLoader.GlobalLoad(gameplaySceneName);
    }
}
