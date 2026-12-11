
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameLogUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text logText;
    public ScrollRect scrollRect;

    [Header("Log Settings")]
    [Min(1)]
    public int maxMessages = 50;

    private Queue<string> messages = new Queue<string>();

    private bool scrollToBottom = false;

    void Awake()
    {
        logText.text = "";
    }

    void OnEnable()
    {
        // Listen for Unity Console messages.
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        // Stop listening when this object is disabled.
        Application.logMessageReceived -= HandleLog;
    }

    void HandleLog(string message,
                   string stackTrace,
                   LogType type)
    {
        // Only display normal Debug.Log messages.
        if (type != LogType.Log)
        {
            return;
        }

        AddMessage(message);
    }

    public void AddMessage(string message)
    {
        // Add the new message to the log.
        messages.Enqueue(message);

        // Remove old messages when the limit is reached.
        while (messages.Count > maxMessages)
        {
            messages.Dequeue();
        }

        // Update the displayed text.
        logText.text = string.Join("\n\n", messages);

        // Request automatic scrolling.
        scrollToBottom = true;
    }

    void LateUpdate()
    {
        if (scrollToBottom)
        {
            Canvas.ForceUpdateCanvases();

            // Scroll to the newest message.
            scrollRect.verticalNormalizedPosition = 0f;

            scrollToBottom = false;
        }
    }

    public void ClearLog()
    {
        messages.Clear();
        logText.text = "";
    }
}
