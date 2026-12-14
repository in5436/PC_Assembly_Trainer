using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SensorDashboard : MonoBehaviour
{
    [Header("Network")]
    [SerializeField] private RestApiClient apiClient;

    [Header("Pages")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject monitoringPage;

    [Header("Interface")]
    [SerializeField] private TMP_Text sensorText;
    [SerializeField] private TMP_Text networkStatus;
    [SerializeField] private Button refreshButton;

    private bool isLoading;

    public void OpenDashboard()
    {
        mainMenu.SetActive(false);
        monitoringPage.SetActive(true);

        RefreshSensors();
    }

    public void CloseDashboard()
    {
        monitoringPage.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void RefreshSensors()
    {
        if (isLoading)
            return;

        isLoading = true;
        refreshButton.interactable = false;

        sensorText.text = "Отримання показників датчиків...";

        SetStatus(
            "Завантаження даних...",
            new Color32(255, 200, 80, 255)
        );

        apiClient.GetSensors(
            OnSensorsReceived,
            OnRequestFailed
        );
    }

    private void OnSensorsReceived(SensorData data)
    {
        string updatedAt = data.timestamp;

        if (DateTimeOffset.TryParse(
            data.timestamp, out DateTimeOffset timestamp))
        {
            updatedAt = timestamp.ToLocalTime()
                .ToString("HH:mm:ss");
        }

        sensorText.text =
            $"Температура CPU: {data.cpuTemperature} °C\n" +
            $"Температура GPU: {data.gpuTemperature} °C\n" +
            $"Використання RAM: {data.ramUsage} %\n" +
            $"Швидкість вентилятора: {data.fanSpeed} об/хв\n\n" +
            $"Оновлено: {updatedAt}";

        SetStatus(
            "Дані успішно отримано",
            new Color32(100, 220, 140, 255)
        );

        FinishRequest();
    }

    private void OnRequestFailed(string error)
    {
        sensorText.text =
            "Показники датчиків недоступні.\n" +
            "Перевірте роботу REST-сервера.";

        SetStatus(
            "Помилка з'єднання",
            new Color32(255, 100, 100, 255)
        );

        Debug.LogWarning("GET sensors failed: " + error);

        FinishRequest();
    }

    private void FinishRequest()
    {
        isLoading = false;
        refreshButton.interactable = true;
    }

    private void SetStatus(string message, Color color)
    {
        networkStatus.text = message;
        networkStatus.color = color;
    }
}
