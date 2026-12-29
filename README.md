# HoloLens Book Annotations (public snippet)

> **This is a public snippet.** The full code is private to the American University in Cairo (AUC).

Scripts from a HoloLens app for AUC Special Collections. Scanning the QR code on a book opens a floating panel with its title, author, notes and cover image.

## How it works

1. The HoloLens detects a QR code and reads the book ID stored in it.
2. The app looks up that ID in a JSON list of books.
3. A panel opens beside the book and turns to face the person wearing the headset.

## What is here

| File | What it does |
|---|---|
| [`QRAnnotationTrigger.cs`](Scripts/QRAnnotationTrigger.cs) | Opens the panel when a QR code is detected |
| [`BookDatabase.cs`](Scripts/BookDatabase.cs) | Loads the book list and cover images, and caches the images |
| [`BookAnnotation.cs`](Scripts/BookAnnotation.cs) | Defines the data stored for each book |
| [`AnnotationPanelUI.cs`](Scripts/AnnotationPanelUI.cs) | Fills in the panel's text and cover |
| [`FaceCamera.cs`](Scripts/FaceCamera.cs) | Keeps the panel facing the wearer |
| [`MockQRTrigger.cs`](Scripts/MockQRTrigger.cs) | Simulates a QR scan, for testing without a headset |
| [`books_data.sample.json`](books_data.sample.json) | Placeholder data showing the format |

The snippet does not run on its own. It leaves out the Unity scenes, prefabs, images and real book content.

**Built with:** Unity 2022.3, C#, Mixed Reality OpenXR

Hoda Hussein, AR/VR Technology Assistant, AUC, 2026
