using UnityEngine;
using System.Collections;

public class WebcamController : MonoBehaviour
{
    [Header("Webcam Settings")]
    public int requestedWidth = 1920;
    public int requestedHeight = 1080;
    public int requestedFPS = 30;
    
    [Header("Display")]
    public Renderer displayRenderer;
    
    [Header("Auto-Scaling")]
    public bool autoFitToScreen = true;
    public float paddingPercent = 0.026f; // Padding for frame borders
    
    private WebCamTexture webcamTexture;
    private Camera mainCamera;
    
    void Start()
    {
        Debug.Log("Starting Webcam Controller...");
        mainCamera = Camera.main;
        InitializeWebcam();
    }
    
    void InitializeWebcam()
    {
        if (displayRenderer == null)
        {
            Debug.LogError("Display renderer not assigned!");
            return;
        }
        
        // List all webcams
        WebCamDevice[] devices = WebCamTexture.devices;
        Debug.Log("Found " + devices.Length + " webcam(s)");
        
        foreach (WebCamDevice device in devices)
        {
            Debug.Log("Webcam: " + device.name);
        }
        
        // Create webcam texture
        webcamTexture = new WebCamTexture(requestedWidth, requestedHeight, requestedFPS);
        
        // Apply to display
        displayRenderer.material.mainTexture = webcamTexture;
        
        // Start webcam
        webcamTexture.Play();
        
        Debug.Log("Webcam started!");
        
        // Scale to fit screen
        StartCoroutine(ScaleToFitScreen());
    }
    
    IEnumerator ScaleToFitScreen()
    {
        // Wait for webcam to initialize
        yield return new WaitForSeconds(0.5f);
        
        if (autoFitToScreen && mainCamera != null)
        {
            FitQuadToCamera();
        }
    }
    
    void FitQuadToCamera()
    {
        if (mainCamera == null || displayRenderer == null)
            return;
        
        // Calculate camera frustum size at quad's Z position
        float distance = Mathf.Abs(transform.position.z - mainCamera.transform.position.z);
        float frustumHeight = 2.0f * distance * Mathf.Tan(mainCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float frustumWidth = frustumHeight * mainCamera.aspect;
        
        // Apply padding for frame
        float paddedWidth = frustumWidth * (1f - paddingPercent * 2f);
        float paddedHeight = frustumHeight * (1f - paddingPercent * 2f);
        
        // Get webcam aspect ratio
        float webcamAspect = 16f / 9f; // Default
        if (webcamTexture != null && webcamTexture.width > 0)
        {
            webcamAspect = (float)webcamTexture.width / (float)webcamTexture.height;
        }
        
        float screenAspect = paddedWidth / paddedHeight;
        
        float scaleX, scaleY;
        
        // Fill screen - cover mode
        if (webcamAspect > screenAspect)
        {
            // Webcam is wider - fit to height
            scaleY = paddedHeight;
            scaleX = paddedHeight * webcamAspect;
        }
        else
        {
            // Webcam is taller - fit to width
            scaleX = paddedWidth;
            scaleY = paddedWidth / webcamAspect;
        }
        
        // Apply scale to the quad
        transform.localScale = new Vector3(scaleX, scaleY, 1f);
        
        Debug.Log($"WebcamDisplay scaled to: {scaleX:F2} x {scaleY:F2}");
        Debug.Log($"Camera frustum: {frustumWidth:F2} x {frustumHeight:F2}");
        Debug.Log($"Webcam aspect: {webcamAspect:F2}, Screen aspect: {screenAspect:F2}");
    }
    
    void OnDestroy()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
        {
            webcamTexture.Stop();
        }
    }
    
    // Call this to refresh scale if needed
    public void RefreshScale()
    {
        FitQuadToCamera();
    }
}
