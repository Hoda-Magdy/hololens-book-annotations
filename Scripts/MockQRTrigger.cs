using UnityEngine;

/// <summary>
/// Editor/emulator-only testing aid. Neither Unity Editor Play Mode nor the
/// standalone HoloLens 2 Emulator has a real camera feed, so ARMarkerManager
/// never actually detects anything in either environment. This script fakes
/// a detection event so you can test BookDatabase lookup, panel spawning,
/// image loading, and FaceCamera without a physical device.
///
/// Put this on an empty GameObject in a test scene (not your real QR marker
/// prefab). Press number keys 1-5 to simulate scanning each sample book.
/// Delete or disable this object before your final device build, it's a
/// dev-only shortcut, not part of the real detection path.
/// </summary>
public class MockQRTrigger : MonoBehaviour
{
    [Tooltip("Same prefab you assigned in QRAnnotationTrigger.")]
    [SerializeField] private GameObject annotationPanelPrefab;

    [Tooltip("Where the fake 'marker' sits in the scene, panel spawns relative to this.")]
    [SerializeField] private Vector3 spawnPosition = new Vector3(0f, 0f, 1f);

    [SerializeField] private Vector3 panelOffset = new Vector3(0.15f, 0.05f, 0f);

    private GameObject activePanel;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) Simulate("book_001");
        if (Input.GetKeyDown(KeyCode.Alpha2)) Simulate("book_002");
        if (Input.GetKeyDown(KeyCode.Alpha3)) Simulate("book_003");
        if (Input.GetKeyDown(KeyCode.Alpha4)) Simulate("book_004");
        if (Input.GetKeyDown(KeyCode.Alpha5)) Simulate("book_005");
        if (Input.GetKeyDown(KeyCode.Alpha0)) ClearPanel(); // simulate marker lost
    }

    private void Simulate(string bookId)
    {
        if (BookDatabase.Instance == null || !BookDatabase.Instance.IsReady)
        {
            Debug.LogWarning("MockQRTrigger: BookDatabase not ready yet, wait a frame after Play.");
            return;
        }

        if (!BookDatabase.Instance.TryGetBook(bookId, out BookAnnotation book))
        {
            Debug.LogWarning($"MockQRTrigger: no book with id '{bookId}' in books_data.json.");
            return;
        }

        ClearPanel();

        activePanel = Instantiate(annotationPanelPrefab, spawnPosition + panelOffset, Quaternion.identity);

        AnnotationPanelUI panelUI = activePanel.GetComponent<AnnotationPanelUI>();
        if (panelUI == null)
        {
            Debug.LogError("MockQRTrigger: annotationPanelPrefab has no AnnotationPanelUI component.");
            return;
        }

        panelUI.SetText(book);
        BookDatabase.Instance.LoadBookImage(book, texture =>
        {
            if (texture != null) panelUI.SetImage(texture);
        });

        Debug.Log($"MockQRTrigger: simulated scanning '{bookId}' -> {book.title}");
    }

    private void ClearPanel()
    {
        if (activePanel != null)
        {
            Destroy(activePanel);
            activePanel = null;
        }
    }
}
