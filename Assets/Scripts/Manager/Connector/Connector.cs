using UnityEngine;
using TMPro;
using Mirror;

public class Connector : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField nickNameInput;
    [SerializeField] private TMP_InputField joinCodeInput;

    private void Start()
    {
        if (nickNameInput != null)
        {
            nickNameInput.text = Prefs.GetString(PP.NICKNAME);
        }
    }

    private void SaveNickname(string inputName)
    {
        string finalName = string.IsNullOrWhiteSpace(inputName)
            ? Prefs.GetString(PP.NICKNAME, Formatter.RandomPlayerName())
            : inputName.Trim();

        if (string.IsNullOrWhiteSpace(finalName))
        {
            finalName = Formatter.RandomPlayerName();
        }

        if (nickNameInput != null)
        {
            nickNameInput.text = finalName;
        }

        Prefs.SetString(PP.NICKNAME, finalName);
    }



    public void Create()
    {
        if (nickNameInput != null)
        {
            SaveNickname(nickNameInput.text);
        }

        NetworkManager.singleton.maxConnections = Config.maxPlayerPerRoom;

        NetworkManager.singleton.StartHost();
    }
    
    public void Join()
    {
        if (nickNameInput != null)
        {
            SaveNickname(nickNameInput.text);
        }

        string code = joinCodeInput != null ? joinCodeInput.text.Trim() : "";
        if (string.IsNullOrEmpty(code))
        {
            Debug.LogWarning("Empty Room Code!");
            return;
        }

        NetworkManager.singleton.networkAddress = code;

        NetworkManager.singleton.StartClient();
    }
}
