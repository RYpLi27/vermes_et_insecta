using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class LobbyManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject menuPanel;
    public GameObject lobbyPanel;
    public GameObject battlePanel;

    [Header("Buttons")]
    public Button playButton;
    public Button createButton;
    public Button joinButton;
    public Button backButton;

    [Header("Text")]
    public TMP_InputField codeInput;
    public TMP_Text codeText;
    public TMP_Text statusText;

    ISession session;
    bool busy;

    async void Start()
    {
        playButton.onClick.AddListener(() => Show(lobbyPanel));
        createButton.onClick.AddListener(CreateLobby);
        joinButton.onClick.AddListener(JoinLobby);
        backButton.onClick.AddListener(BackToMenu);
        Show(menuPanel);

        await Run("Connecting...", SignIn);
    }

    async Task SignIn()
    {
        if (UnityServices.State == ServicesInitializationState.Uninitialized)
        {
            var options = new InitializationOptions();
#if UNITY_EDITOR
            // Editor Player acc
            options.SetProfile(Guid.NewGuid().ToString("N").Substring(0, 20));
#endif
            await UnityServices.InitializeAsync(options);
        }

        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();

        statusText.text = "Ready";
    }

    async void CreateLobby()
    {
        await Run("Creating lobby...", async () =>
        {
            await SignIn();
            await LeaveSession();
            var options = new SessionOptions { MaxPlayers = 2 };
            Enter(await MultiplayerService.Instance.CreateSessionAsync(options));
        });
    }

    async void JoinLobby()
    {
        string code = codeInput.text.Trim().ToUpper();
        if (code.Length == 0)
        {
            statusText.text = "Type a code first";
            return;
        }

        await Run("Joining...", async () =>
        {
            await SignIn();
            await LeaveSession();
            Enter(await MultiplayerService.Instance.JoinSessionByCodeAsync(code));
        });
    }

    void Enter(ISession newSession)
    {
        session = newSession;
        session.Changed += Refresh;
        codeText.text = "Code: " + session.Code;
        Refresh();
    }

    void Refresh()
    {
        if (session == null) return;

        if (session.PlayerCount == 2)
        {
            Show(battlePanel);
            statusText.text = "Connected! Battle!";
        }
        else
        {
            Show(lobbyPanel);
            statusText.text = "Waiting for player 2...";
        }
    }

    async void BackToMenu()
    {
        await Run("Leaving...", async () =>
        {
            await LeaveSession();
            Show(menuPanel);
            statusText.text = "Ready";
        });
    }

    async Task LeaveSession()
    {
        if (session == null) return;

        var old = session;
        session = null;
        old.Changed -= Refresh;
        codeText.text = "";
        await old.LeaveAsync();
    }
    async Task Run(string message, Func<Task> action)
    {
        if (busy) return;
        busy = true;
        statusText.text = message;
        try
        {
            await action();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            statusText.text = "Error: " + e.Message;
        }
        finally
        {
            busy = false;
        }
    }

    void Show(GameObject panel)
    {
        menuPanel.SetActive(panel == menuPanel);
        lobbyPanel.SetActive(panel == lobbyPanel);
        battlePanel.SetActive(panel == battlePanel);
    }
}