using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpatialAnchorController : MonoBehaviour
{
    [SerializeField] private Transform workbench;
    [SerializeField] private GameObject infoPanel;

    private const string AnchorKey = "Lab6_InfoAnchor_UUID";

    private IEnumerator Start()
    {
        while (!workbench.gameObject.activeInHierarchy)
            yield return null;

        yield return new WaitForSecondsRealtime(5f);

        Debug.Log("Spatial Anchor: початок ініціалізації.");

        InitializeAnchor();
    }

    private async void InitializeAnchor()
    {
        if (PlayerPrefs.HasKey(AnchorKey))
        {
            if (Guid.TryParse(PlayerPrefs.GetString(AnchorKey),
                out Guid uuid))
            {
                await RestoreAnchor(uuid);
                return;
            }
        }

        CreateAnchor();
    }

    private async void CreateAnchor()
    {
        GameObject anchorObject = new GameObject("PC_InfoAnchor");

        Vector3 position = workbench.TransformPoint(
            new Vector3(0.95f, 1.45f, 0f)
        );

        Quaternion rotation = Quaternion.LookRotation(
            workbench.right, Vector3.up
        );

        anchorObject.transform.SetPositionAndRotation(
            position, rotation
        );

        Debug.Log($"Spatial Anchor: запланована позиція {position:F3}");

        OVRSpatialAnchor anchor =
            anchorObject.AddComponent<OVRSpatialAnchor>();

        if (!await anchor.WhenLocalizedAsync())
        {
            Debug.LogError("Spatial Anchor: помилка створення.");
            Destroy(anchorObject);
            return;
        }

        if (this == null)
            return;

        AttachPanel(anchor);

        var result = await anchor.SaveAnchorAsync();

        if (!result.Success)
        {
            Debug.LogError(
                $"Spatial Anchor: помилка збереження: {result.Status}"
            );
            return;
        }

        PlayerPrefs.SetString(AnchorKey, anchor.Uuid.ToString());
        PlayerPrefs.Save();

        Debug.Log(
            $"Spatial Anchor збережено. UUID: {anchor.Uuid}. " +
            $"Позиція: {anchor.transform.position:F3}"
        );
    }

    private async System.Threading.Tasks.Task RestoreAnchor(Guid uuid)
    {
        var anchors = new List<OVRSpatialAnchor.UnboundAnchor>();

        Debug.Log($"Spatial Anchor: завантаження UUID {uuid}");
        
        var result = await OVRSpatialAnchor.LoadUnboundAnchorsAsync(
            new[] { uuid }, anchors
        );

        if (!result.Success || anchors.Count == 0)
        {
            Debug.LogError(
                $"Spatial Anchor: не вдалося завантажити {uuid}. " +
                $"Статус: {result.Status}"
            );
            return;
        }

        var unboundAnchor = anchors[0];

        if (!await unboundAnchor.LocalizeAsync())
        {
            Debug.LogError("Spatial Anchor: помилка локалізації.");
            return;
        }

        if (this == null)
            return;

        GameObject anchorObject = new GameObject("PC_InfoAnchor");

        OVRSpatialAnchor anchor =
            anchorObject.AddComponent<OVRSpatialAnchor>();

        unboundAnchor.BindTo(anchor);

        if (!await anchor.WhenLocalizedAsync() || this == null)
            return;

        AttachPanel(anchor);

        Debug.Log(
            $"Spatial Anchor відновлено. UUID: {anchor.Uuid}. " +
            $"Позиція: {anchor.transform.position:F3}"
        );
    }

    private void AttachPanel(OVRSpatialAnchor anchor)
    {
        string key = $"Lab6_PanelOffset_{anchor.Uuid}";

        infoPanel.transform.SetParent(anchor.transform, false);

        if (PlayerPrefs.HasKey(key))
        {
            Pose offset = JsonUtility.FromJson<Pose>(
                PlayerPrefs.GetString(key)
            );

            infoPanel.transform.localPosition = offset.position;
            infoPanel.transform.localRotation = offset.rotation;
        }
        else
        {
            Vector3 position = workbench.TransformPoint(
                new Vector3(0.95f, 1.45f, 0f)
            );

            Quaternion rotation = Quaternion.LookRotation(
                workbench.right, Vector3.up
            );

            infoPanel.transform.SetPositionAndRotation(
                position, rotation
            );

            Pose offset = new Pose(
                infoPanel.transform.localPosition,
                infoPanel.transform.localRotation
            );

            PlayerPrefs.SetString(
                key, JsonUtility.ToJson(offset)
            );

            PlayerPrefs.Save();
        }

        infoPanel.SetActive(true);

        Debug.Log(
            $"Spatial Anchor: позиція панелі " +
            $"{infoPanel.transform.position:F3}"
        );
    }
}