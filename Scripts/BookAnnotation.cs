using System;
using System.Collections.Generic;

/// <summary>
/// Plain data holder for a single book's annotation content.
/// Field names must match books_data.json exactly, JsonUtility maps by name.
/// </summary>
[Serializable]
public class BookAnnotation
{
    public string id;              // matches the string encoded in the QR code, e.g. "book_001"
    public string title;
    public string author;
    public string annotationText;
    public string imageFileName;   // file name only, looked up inside StreamingAssets/BookImages/
}

/// <summary>
/// Wrapper class because JsonUtility can't deserialize a top-level JSON array,
/// it needs an object with a field that holds the array.
/// </summary>
[Serializable]
public class BookAnnotationList
{
    public List<BookAnnotation> books;
}
