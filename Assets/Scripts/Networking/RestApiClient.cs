using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class SensorData
{
    public int cpuTemperature;
    public int gpuTemperature;
    public int ramUsage;
    public int fanSpeed;
    public string timestamp;
}

[Serializable]
public class TrainingReceipt
{
    public string status;
    public string sessionId;
}

public class RestApiClient : MonoBehaviour
{
    [Header("Server settings")]
    [SerializeField] private string baseUrl =
        "http://127.0.0.1:8000";

    [SerializeField] private int timeoutSeconds = 5;

    private string GetUrl(string endpoint)
    {
        return baseUrl.TrimEnd('/') + endpoint;
    }

    public void GetSensors(
        Action<SensorData> onSuccess,
        Action<string> onError
    )
    {
        UnityWebRequest request = UnityWebRequest.Get(
            GetUrl("/api/sensors")
        );

        StartCoroutine(
            SendRequest(request, onSuccess, onError)
        );
    }

    public void PostTrainingResult(
        string json,
        Action<TrainingReceipt> onSuccess,
        Action<string> onError
    )
    {
        UnityWebRequest request = new UnityWebRequest(
            GetUrl("/api/training-results"), "POST"
        );

        request.uploadHandler = new UploadHandlerRaw(
            Encoding.UTF8.GetBytes(json)
        );

        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader(
            "Content-Type", "application/json"
        );

        StartCoroutine(
            SendRequest(request, onSuccess, onError)
        );
    }

    private IEnumerator SendRequest<T>(
        UnityWebRequest request,
        Action<T> onSuccess,
        Action<string> onError
    ) where T : class
    {
        using (request)
        {
            request.timeout = timeoutSeconds;

            request.SetRequestHeader(
                "Accept", "application/json"
            );

            UnityWebRequestAsyncOperation operation;

            try
            {
                operation = request.SendWebRequest();
            }
            catch (Exception exception)
            {
                onError?.Invoke(exception.Message);
                yield break;
            }

            yield return operation;

            if (request.result != UnityWebRequest.Result.Success)
            {
                string error = request.responseCode > 0
                    ? $"HTTP {request.responseCode}: {request.error}"
                    : request.error;

                onError?.Invoke(error);
                yield break;
            }

            T data;

            try
            {
                data = JsonUtility.FromJson<T>(
                    request.downloadHandler.text
                );

                if (data == null)
                    throw new FormatException("Empty JSON response");
            }
            catch (Exception exception)
            {
                onError?.Invoke(
                    "JSON error: " + exception.Message
                );

                yield break;
            }

            Debug.Log(
                $"{request.method} {request.url}\n" +
                $"HTTP {request.responseCode}\n" +
                request.downloadHandler.text
            );

            onSuccess?.Invoke(data);
        }
    }
}
