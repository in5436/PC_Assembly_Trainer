using UnityEngine;
using Meta.XR.MRUtilityKit;

public class RoomSceneController : MonoBehaviour
{
    private void Start()
    {
        if (MRUK.Instance == null)
        {
            Debug.LogError("MRUK: менеджер не знайдено.");
            return;
        }

        MRUK.Instance.RegisterSceneLoadedCallback(OnSceneLoaded);
    }

    private void OnDestroy()
    {
        if (MRUK.Instance != null)
            MRUK.Instance.SceneLoadedEvent.RemoveListener(OnSceneLoaded);
    }

    private void OnSceneLoaded()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        if (room == null)
        {
            Debug.LogWarning("MRUK: кімнату не знайдено.");
            return;
        }

        int floors = 0;
        int walls = 0;
        int tables = 0;

        foreach (MRUKAnchor anchor in room.Anchors)
        {
            if (anchor.HasAnyLabel(MRUKAnchor.SceneLabels.FLOOR))
                floors++;

            if (anchor.HasAnyLabel(MRUKAnchor.SceneLabels.WALL_FACE))
                walls++;

            if (anchor.HasAnyLabel(MRUKAnchor.SceneLabels.TABLE))
                tables++;

            Debug.Log(
                $"Scene API: {anchor.Label}, " +
                $"позиція: {anchor.transform.position:F2}"
            );
        }

        Debug.Log(
            $"Кімнату завантажено. Підлога: {floors}, " +
            $"стіни: {walls}, столи: {tables}."
        );
    }
}