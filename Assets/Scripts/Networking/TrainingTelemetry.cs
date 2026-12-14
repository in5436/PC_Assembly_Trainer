using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrainingTelemetry : MonoBehaviour
{
    [Header("Network")]
    [SerializeField] private RestApiClient apiClient;

    [Header("Interface")]
    [SerializeField] private TMP_Text telemetryStatus;
    [SerializeField] private Button retryButton;

    private string pendingJson;
    private string pendingSessionId;
    private bool isSending;

    private void Awake()
    {
        telemetryStatus.text = "Результат ще не надіслано";
        retryButton.interactable = false;
    }

    public void SubmitResult(string json, string sessionId)
    {
        pendingJson = json;
        pendingSessionId = sessionId;

        isSending = false;
        SendResult();
    }

    public void Retry()
    {
        if (!isSending && !string.IsNullOrEmpty(pendingJson))
            SendResult();
    }

    private void SendResult()
    {
        isSending = true;
        retryButton.interactable = false;

        SetStatus(
            "Надсилання результату...",
            new Color32(255, 200, 80, 255)
        );

        string sessionId = pendingSessionId;

        apiClient.PostTrainingResult(
            pendingJson,
            receipt =>
            {
                if (sessionId != pendingSessionId)
                    return;

                if (receipt.status != "success" ||
                    receipt.sessionId != sessionId)
                {
                    OnRequestFailed("Invalid server receipt");
                    return;
                }

                isSending = false;
                pendingJson = null;
                pendingSessionId = null;

                SetStatus(
                    "Результат надіслано на сервер",
                    new Color32(100, 220, 140, 255)
                );

                Debug.Log(
                    "Telemetry sent. Session: " + sessionId
                );
            },
            error =>
            {
                if (sessionId == pendingSessionId)
                    OnRequestFailed(error);
            }
        );
    }

    private void OnRequestFailed(string error)
    {
        isSending = false;
        retryButton.interactable = true;

        SetStatus(
            "Помилка надсилання. Спробуйте повторно.",
            new Color32(255, 100, 100, 255)
        );

        Debug.LogWarning("POST telemetry failed: " + error);
    }

    private void SetStatus(string message, Color color)
    {
        telemetryStatus.text = message;
        telemetryStatus.color = color;
    }
}
