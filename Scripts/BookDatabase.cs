using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Loads books_data.json and cover images from StreamingAssets at runtime.
/// Uses UnityWebRequest instead of System.IO.File because on UWP/HoloLens,
/// StreamingAssets is packaged content and plain File.ReadAllBytes is not
/// reliable across platforms, UnityWebRequest with a file:// URI is the
/// approach Microsoft/Unity recommend for UWP builds.
///
/// Folder layout expected under Assets/StreamingAssets/:
///   books_data.json
///   BookImages/book_001.jpg
///   BookImages/book_002.jpg
///   ...
/// </summary>
public class BookDatabase : MonoBehaviour
{
    public static BookDatabase Instance { get; private set; }

    public bool IsReady { get; private set; }
    public event Action OnReady;

    private Dictionary<string, BookAnnotation> books = new Dictionary<string, BookAnnotation>();
    private Dictionary<string, Texture2D> imageCache = new Dictionary<string, Texture2D>();

    private const string DataFileName = "books_data.json";
    private const string ImageSubfolder = "BookImages";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        StartCoroutine(LoadDatabase());
    }

    private IEnumerator LoadDatabase()
    {
        string path = Path.Combine(Application.streamingAssetsPath, DataFileName);

        using (UnityWebRequest request = UnityWebRequest.Get(path))
        {
            yield return request.SendWebRequest();

#if UNITY_2020_2_OR_NEWER
            bool failed = request.result != UnityWebRequest.Result.Success;
#else
            bool failed = request.isNetworkError || request.isHttpError;
#endif
            if (failed)
            {
                Debug.LogError($"BookDatabase: failed to load {path} - {request.error}");
                yield break;
            }

            string json = request.downloadHandler.text;
            BookAnnotationList list = JsonUtility.FromJson<BookAnnotationList>(json);

            if (list == null || list.books == null)
            {
                Debug.LogError("BookDatabase: books_data.json parsed but contained no books. Check the JSON structure.");
                yield break;
            }

            foreach (var book in list.books)
            {
                books[book.id] = book;
            }

            IsReady = true;
            Debug.Log($"BookDatabase: loaded {books.Count} books.");
            OnReady?.Invoke();
        }
    }

    public bool TryGetBook(string bookId, out BookAnnotation book)
    {
        return books.TryGetValue(bookId, out book);
    }

    /// <summary>
    /// Loads (and caches) the cover image for a book. Calls onLoaded with the
    /// texture, or null if the image could not be loaded. Safe to call
    /// repeatedly, subsequent calls for the same file return the cached copy
    /// immediately via a fresh coroutine tick.
    /// </summary>
    public void LoadBookImage(BookAnnotation book, Action<Texture2D> onLoaded)
    {
        if (book == null || string.IsNullOrEmpty(book.imageFileName))
        {
            onLoaded?.Invoke(null);
            return;
        }

        if (imageCache.TryGetValue(book.imageFileName, out Texture2D cached))
        {
            onLoaded?.Invoke(cached);
            return;
        }

        StartCoroutine(LoadImageCoroutine(book.imageFileName, onLoaded));
    }

    private IEnumerator LoadImageCoroutine(string fileName, Action<Texture2D> onLoaded)
    {
        string path = Path.Combine(Application.streamingAssetsPath, ImageSubfolder, fileName);

        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(path))
        {
            yield return request.SendWebRequest();

#if UNITY_2020_2_OR_NEWER
            bool failed = request.result != UnityWebRequest.Result.Success;
#else
            bool failed = request.isNetworkError || request.isHttpError;
#endif
            if (failed)
            {
                Debug.LogWarning($"BookDatabase: could not load image {path} - {request.error}");
                onLoaded?.Invoke(null);
                yield break;
            }

            Texture2D texture = DownloadHandlerTexture.GetContent(request);
            imageCache[fileName] = texture;
            onLoaded?.Invoke(texture);
        }
    }
}
