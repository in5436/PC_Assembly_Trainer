using UnityEngine;
using Meta.XR.MRUtilityKit;

public class TablePlacementController : MonoBehaviour
{
    [SerializeField] private Transform workbench;

    [SerializeField] private float maxScale = 0.5f;
    [SerializeField] private float surfaceOffset = 0.01f;

    private void Start()
    {
        if (MRUK.Instance == null || workbench == null)
        {
            Debug.LogError("Не налаштовано розміщення ПК.");
            return;
        }

        MRUK.Instance.RegisterSceneLoadedCallback(PlaceWorkbench);
    }

    private void OnDestroy()
    {
        if (MRUK.Instance != null)
            MRUK.Instance.SceneLoadedEvent.RemoveListener(PlaceWorkbench);
    }

    private void PlaceWorkbench()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        if (room == null)
            return;

        foreach (MRUKAnchor anchor in room.Anchors)
        {
            if (!anchor.HasAnyLabel(MRUKAnchor.SceneLabels.TABLE))
                continue;

            if (!anchor.VolumeBounds.HasValue)
                continue;

            Bounds bounds = anchor.VolumeBounds.Value;

            Vector3 localTop = new Vector3(
                bounds.center.x,
                bounds.center.y,
                bounds.max.z
            );

            Vector3 surface = anchor.transform.TransformPoint(localTop);

            bool longSideX = bounds.size.x >= bounds.size.y;

            float length = Mathf.Max(bounds.size.x, bounds.size.y);
            float width = Mathf.Min(bounds.size.x, bounds.size.y);

            Vector3 right = longSideX
                ? anchor.transform.right
                : anchor.transform.up;

            right = Vector3.ProjectOnPlane(
                right, Vector3.up
            ).normalized;

            if (Camera.main != null &&
                Vector3.Dot(right, Camera.main.transform.position - surface) > 0)
            {
                right = -right;
            }

            Vector3 forward = Vector3.Cross(right, Vector3.up);

            float scale = Mathf.Min(
                maxScale,
                length / 3.4f,
                width / 1.6f
            );

            workbench.SetPositionAndRotation(
                surface + Vector3.up * surfaceOffset,
                Quaternion.LookRotation(forward, Vector3.up)
            );

            workbench.localScale = Vector3.one * scale;
            workbench.gameObject.SetActive(true);

            Debug.Log(
                $"ПК розміщено на столі. " +
                $"Поверхня: {surface:F2}. " +
                $"Розміри столу: {length:F2} x {width:F2} м. " +
                $"Масштаб: {scale:F2}."
            );

            return;
        }

        Debug.LogWarning("Придатний стіл не знайдено.");
    }
}