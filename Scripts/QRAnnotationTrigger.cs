using UnityEngine;
using Microsoft.MixedReality.OpenXR;

/// <summary>
/// Put this on the SAME prefab that has the ARMarker component (the prefab
/// you assign to ARMarkerManager -> Marker Prefab). ARMarkerManager
/// instantiates one of these per detected QR code and destroys it
/// automatically when the marker is removed, so the spawned annotation
/// panel (a child of this object) is cleaned up for free, no manual
/// tracking dictionary needed.
/// </summary>
[RequireComponent(typeof(ARMarker))]
public class QRAnnotationTrigger : MonoBehaviour
{
    [Tooltip("Prefab with an AnnotationPanelUI component on it.")]
    [SerializeField] private GameObject annotationPanelPrefab;

    [Tooltip("Local offset from the QR code so the panel floats beside the book instead of overlapping it.")]
    [SerializeField] private Vector3 panelOffset = new Vector3(0.15f, 0.05f, 0f);

    private ARMarker marker;
    private bool spawned;

    private void Awake()
    {
        marker = GetComponent<ARMarker>();
    }

    private void Start()
    {
        if (BookDatabase.Instance != null && BookDatabase.Instance.IsReady)
        {
            TrySpawnPanel();
        }
        else if (BookDatabase.Instance != null)
        {
            BookDatabase.Instance.OnReady += TrySpawnPanel;
        }
        else
        {
            Debug.LogError("QRAnnotationTrigger: no BookDatabase in scene. Add one to a persistent GameObject.");
        }
    }

    private void OnDestroy()
    {
        if (BookDatabase.Instance != null)
        {
            BookDatabase.Instance.OnReady -= TrySpawnPanel;
        }
    }

    private void TrySpawnPanel()
    {
        if (spawned || marker == null)
        {
            return;
        }

        string decodedId = marker.GetDecodedString();

        if (string.IsNullOrEmpty(decodedId))
        {
            Debug.LogWarning("QRAnnotationTrigger: marker decoded to an empty string, skipping.");
            return;
        }

        if (!BookDatabase.Instance.TryGetBook(decodedId, out BookAnnotation book))
        {
            Debug.LogWarning($"QRAnnotationTrigger: no book found for QR payload '{decodedId}'. Check books_data.json.");
            return;
        }

        if (annotationPanelPrefab == null)
        {
            Debug.LogError("QRAnnotationTrigger: annotationPanelPrefab is not assigned in the Inspector.");
            return;
        }

        GameObject panelInstance = Instantiate(annotationPanelPrefab, transform);
        panelInstance.transform.localPosition = panelOffset;
        panelInstance.transform.localRotation = Quaternion.identity;

        AnnotationPanelUI panelUI = panelInstance.GetComponent<AnnotationPanelUI>();
        if (panelUI == null)
        {
            Debug.LogError("QRAnnotationTrigger: annotationPanelPrefab has no AnnotationPanelUI component.");
            return;
        }

        panelUI.SetText(book);

        BookDatabase.Instance.LoadBookImage(book, texture =>
        {
            if (texture != null)
            {
                panelUI.SetImage(texture);
            }
        });

        spawned = true;
    }
}
