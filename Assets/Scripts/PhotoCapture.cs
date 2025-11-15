using UnityEngine;
using System.Collections;
using System.IO;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Text;
using TMPro; // Add this for TextMesh Pro support

public class PhotoCapture : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI countdownText; // Changed to TMP
    public GameObject flashPanel;
    public GameObject actionPanel;
    public GameObject captureButton;
    
    [Header("Capture Settings")]
    public Camera mainCamera;
    public Canvas canvas;
    public int captureWidth = 1920;
    public int captureHeight = 1080;
    
    [Header("Frame References")]
    public Image frameTop;
    public Image frameBottom;
    public Image frameLeft;
    public Image frameRight;
    
    [Header("Settings")]
    public int countdownSeconds = 3;
    
    [Header("Cloud Upload Settings")]
    public string cloudinaryCloudName = "YOUR_CLOUD_NAME"; // Get from cloudinary.com
    public string cloudinaryUploadPreset = "YOUR_UPLOAD_PRESET"; // Get from cloudinary.com
    
    [Header("QR Display")]
    public RawImage qrCodeDisplay; // UI element to show QR code
    public GameObject qrPanel; // Panel containing QR code
    public TextMeshProUGUI shareURLText; // Changed to TMP
    
    private string lastPhotoPath;
    private string lastPhotoURL; // Cloud URL of last photo
    private Texture2D currentQRCode;
    
    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        if (canvas == null)
        {
            canvas = FindObjectOfType<Canvas>();
        }
        
        // Ensure Canvas is in Overlay mode
        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Debug.Log("Canvas set to Screen Space Overlay");
        }
        
        // Hide QR panel initially
        if (qrPanel != null)
        {
            qrPanel.SetActive(false);
        }
    }
    
    public void TakePhoto()
    {
        StartCoroutine(CapturePhotoRoutine());
    }
    
    IEnumerator CapturePhotoRoutine()
    {
        Debug.Log("Starting photo capture...");
        
        // Countdown (button stays visible during countdown)
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);
            
            for (int i = countdownSeconds; i > 0; i--)
            {
                countdownText.text = i.ToString();
                yield return new WaitForSeconds(1f);
            }
            
            countdownText.text = "Smile! 📸";
            yield return new WaitForSeconds(0.3f);
            countdownText.gameObject.SetActive(false);
        }
        
        // NOW hide button just before capture
        bool buttonWasActive = false;
        if (captureButton != null)
        {
            buttonWasActive = captureButton.activeSelf;
            captureButton.SetActive(false);
        }
        
        // Flash effect
        if (flashPanel != null)
        {
            flashPanel.SetActive(true);
            yield return new WaitForSeconds(0.1f);
            flashPanel.SetActive(false);
        }
        
        // Wait for rendering
        yield return new WaitForEndOfFrame();
        
        // Capture with frame overlay
        Texture2D screenshot = CaptureWithFrameOverlay();
        
        // Restore button visibility
        if (captureButton != null && buttonWasActive)
        {
            captureButton.SetActive(true);
        }
        
        if (screenshot != null)
        {
            lastPhotoPath = SavePhoto(screenshot);
            Debug.Log("Photo saved: " + lastPhotoPath);
            
            if (actionPanel != null)
            {
                actionPanel.SetActive(true);
            }
        }
        else
        {
            Debug.LogError("Screenshot capture failed!");
        }
    }
    
    Texture2D CaptureWithFrameOverlay()
    {
        try
        {
            // Capture camera view (webcam + character)
            RenderTexture rt = new RenderTexture(captureWidth, captureHeight, 24);
            RenderTexture previousRT = RenderTexture.active;
            RenderTexture previousTarget = mainCamera.targetTexture;
            
            mainCamera.targetTexture = rt;
            mainCamera.Render();
            
            RenderTexture.active = rt;
            Texture2D cameraCapture = new Texture2D(captureWidth, captureHeight, TextureFormat.RGB24, false);
            cameraCapture.ReadPixels(new Rect(0, 0, captureWidth, captureHeight), 0, 0);
            cameraCapture.Apply();
            
            mainCamera.targetTexture = previousTarget;
            RenderTexture.active = previousRT;
            Destroy(rt);
            
            // Create composite texture
            Texture2D composite = new Texture2D(captureWidth, captureHeight, TextureFormat.RGB24, false);
            Color[] cameraPixels = cameraCapture.GetPixels();
            composite.SetPixels(cameraPixels);
            
            // Draw frame overlay
            DrawFrameOverlay(composite);
            
            composite.Apply();
            
            Debug.Log("Screenshot captured with frame overlay!");
            return composite;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Capture failed: " + e.Message);
            return null;
        }
    }
    
    void DrawFrameOverlay(Texture2D texture)
    {
        int width = texture.width;
        int height = texture.height;
        
        // Frame thickness (proportional to image size)
        int frameThickness = Mathf.RoundToInt(width * 0.026f);
        
        // Get frame color
        Color frameColor = Color.yellow; // Default gold
        if (frameTop != null && frameTop.gameObject.activeSelf)
        {
            frameColor = frameTop.color;
        }
        
        // Draw top border
        for (int y = height - frameThickness; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                texture.SetPixel(x, y, frameColor);
            }
        }
        
        // Draw bottom border
        for (int y = 0; y < frameThickness; y++)
        {
            for (int x = 0; x < width; x++)
            {
                texture.SetPixel(x, y, frameColor);
            }
        }
        
        // Draw left border
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < frameThickness; x++)
            {
                texture.SetPixel(x, y, frameColor);
            }
        }
        
        // Draw right border
        for (int y = 0; y < height; y++)
        {
            for (int x = width - frameThickness; x < width; x++)
            {
                texture.SetPixel(x, y, frameColor);
            }
        }
    }
    
    string SavePhoto(Texture2D texture)
    {
        string folderPath = Path.Combine(Application.persistentDataPath, "Photos");
        
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
        
        string filename = $"Photo_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
        string fullPath = Path.Combine(folderPath, filename);
        
        byte[] bytes = texture.EncodeToPNG();
        File.WriteAllBytes(fullPath, bytes);
        
        return fullPath;
    }
    
    // ============================================
    // SHARE FUNCTIONALITY
    // ============================================
    
    public void SharePhoto()
    {
        if (string.IsNullOrEmpty(lastPhotoPath))
        {
            Debug.LogWarning("No photo to share!");
            return;
        }
        
        Debug.Log("Uploading and sharing photo...");
        StartCoroutine(UploadAndShare());
    }
    
    IEnumerator UploadAndShare()
    {
        // Show loading message
        if (shareURLText != null)
        {
            shareURLText.text = "Uploading...";
        }
        
        // Show QR panel with loading state
        if (qrPanel != null)
        {
            qrPanel.SetActive(true);
        }
        
        // Read photo file
        byte[] photoBytes = File.ReadAllBytes(lastPhotoPath);
        
        // Upload to cloud
        yield return StartCoroutine(UploadToCloudinary(photoBytes));
        
        if (!string.IsNullOrEmpty(lastPhotoURL))
        {
            // Generate QR code
            yield return StartCoroutine(GenerateQRCode(lastPhotoURL));
            
            // Display URL
            if (shareURLText != null)
            {
                shareURLText.text = "Scan QR code to download!\n\n" + lastPhotoURL;
            }
            
            Debug.Log("Photo ready to share: " + lastPhotoURL);
        }
        else
        {
            Debug.LogError("Upload failed!");
            if (shareURLText != null)
            {
                shareURLText.text = "Upload failed. Please try again.";
            }
        }
        
        // Hide action panel
        if (actionPanel != null)
        {
            actionPanel.SetActive(false);
        }
    }
    
    IEnumerator UploadToCloudinary(byte[] imageBytes)
    {
        // Cloudinary upload URL
        string url = $"https://api.cloudinary.com/v1_1/{cloudinaryCloudName}/image/upload";
        
        // Create form data
        WWWForm form = new WWWForm();
        form.AddField("upload_preset", cloudinaryUploadPreset);
        form.AddBinaryData("file", imageBytes, "photo.png", "image/png");
        
        // Send request
        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();
            
            if (www.result == UnityWebRequest.Result.Success)
            {
                // Parse response
                string response = www.downloadHandler.text;
                Debug.Log("Upload response: " + response);
                
                // Extract URL from JSON response
                lastPhotoURL = ParseCloudinaryURL(response);
                Debug.Log("Photo uploaded to: " + lastPhotoURL);
            }
            else
            {
                Debug.LogError("Upload error: " + www.error);
                lastPhotoURL = null;
            }
        }
    }
    
    string ParseCloudinaryURL(string json)
    {
        // Simple JSON parsing to get secure_url
        int urlStart = json.IndexOf("\"secure_url\":\"") + 14;
        int urlEnd = json.IndexOf("\"", urlStart);
        
        if (urlStart > 13 && urlEnd > urlStart)
        {
            return json.Substring(urlStart, urlEnd - urlStart);
        }
        
        return null;
    }
    
    IEnumerator GenerateQRCode(string data)
    {
        // Use QR Code API to generate QR image
        string qrAPI = $"https://api.qrserver.com/v1/create-qr-code/?size=512x512&data={UnityWebRequest.EscapeURL(data)}";
        
        using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(qrAPI))
        {
            yield return www.SendWebRequest();
            
            if (www.result == UnityWebRequest.Result.Success)
            {
                currentQRCode = DownloadHandlerTexture.GetContent(www);
                
                // Display QR code
                if (qrCodeDisplay != null)
                {
                    qrCodeDisplay.texture = currentQRCode;
                }
                
                Debug.Log("QR Code generated!");
            }
            else
            {
                Debug.LogError("QR generation error: " + www.error);
            }
        }
    }
    
    // ============================================
    // PRINT FUNCTIONALITY
    // ============================================
    
    public void PrintPhoto()
    {
        if (string.IsNullOrEmpty(lastPhotoPath))
        {
            Debug.LogWarning("No photo to print!");
            return;
        }
        
        Debug.Log("Printing photo...");
        
        if (!string.IsNullOrEmpty(lastPhotoURL))
        {
            // Photo already uploaded, open it
            Application.OpenURL(lastPhotoURL);
        }
        else
        {
            // Upload first, then print
            Debug.Log("Uploading photo first...");
            StartCoroutine(UploadThenPrint());
        }
        
        if (actionPanel != null)
        {
            actionPanel.SetActive(false);
        }
    }
    
    IEnumerator UploadThenPrint()
    {
        // Read photo file
        byte[] photoBytes = File.ReadAllBytes(lastPhotoPath);
        
        // Upload to cloud
        yield return StartCoroutine(UploadToCloudinary(photoBytes));
        
        if (!string.IsNullOrEmpty(lastPhotoURL))
        {
            // Open for printing
            Application.OpenURL(lastPhotoURL);
            Debug.Log("Opening photo for printing: " + lastPhotoURL);
        }
        else
        {
            Debug.LogError("Upload failed, cannot print");
        }
    }
    
    // ============================================
    // UI CONTROLS
    // ============================================
    
    public void CloseQRPanel()
    {
        if (qrPanel != null)
        {
            qrPanel.SetActive(false);
        }
    }
    
    public void TakeAnother()
    {
        if (actionPanel != null)
        {
            actionPanel.SetActive(false);
        }
        
        if (qrPanel != null)
        {
            qrPanel.SetActive(false);
        }
        
        Debug.Log("Ready for next photo");
    }
}
