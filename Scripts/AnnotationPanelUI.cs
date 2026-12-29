using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Put this on the annotation panel prefab (a World Space Canvas). Wire the
/// four fields below to the matching UI elements in the Inspector.
/// </summary>
public class AnnotationPanelUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI authorText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private RawImage coverImage;

    public void SetText(BookAnnotation book)
    {
        if (titleText != null) titleText.text = book.title;
        if (authorText != null) authorText.text = book.author;
        if (bodyText != null) bodyText.text = book.annotationText;
    }

    public void SetImage(Texture2D texture)
    {
        if (coverImage == null || texture == null)
        {
            return;
        }
        coverImage.texture = texture;
        coverImage.gameObject.SetActive(true);
    }
}
