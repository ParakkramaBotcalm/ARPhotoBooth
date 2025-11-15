using UnityEngine;
using UnityEngine.UI;

public class FrameManager : MonoBehaviour
{
    [System.Serializable]
    public class FrameOption
    {
        public string id;
        public Color frameColor = Color.white;
    }
    
    [Header("Frame Options")]
    public FrameOption[] frames;
    
    [Header("Frame UI Parts")]
    public Image frameTop;
    public Image frameBottom;
    public Image frameLeft;
    public Image frameRight;
    
    void Start()
    {
        Debug.Log("FrameManager initialized with " + frames.Length + " frames");
        
        if (frameTop == null || frameBottom == null || frameLeft == null || frameRight == null)
        {
            Debug.LogError("Frame borders not assigned!");
        }
    }
    
    public void SetFrame(string frameId)
    {
        Debug.Log("FrameManager: Setting frame to '" + frameId + "'");
        
        // Find matching frame
        FrameOption selected = null;
        foreach (FrameOption option in frames)
        {
            if (option.id == frameId)
            {
                selected = option;
                break;
            }
        }
        
        if (selected == null)
        {
            Debug.LogWarning("Frame '" + frameId + "' not found! Hiding frames.");
            HideFrames();
            return;
        }
        
        // Show and color all borders
        ShowFrames();
        ApplyColor(selected.frameColor);
        
        Debug.Log("Frame '" + frameId + "' applied successfully!");
    }
    
    void ApplyColor(Color color)
    {
        if (frameTop != null) frameTop.color = color;
        if (frameBottom != null) frameBottom.color = color;
        if (frameLeft != null) frameLeft.color = color;
        if (frameRight != null) frameRight.color = color;
    }
    
    void ShowFrames()
    {
        if (frameTop != null) frameTop.gameObject.SetActive(true);
        if (frameBottom != null) frameBottom.gameObject.SetActive(true);
        if (frameLeft != null) frameLeft.gameObject.SetActive(true);
        if (frameRight != null) frameRight.gameObject.SetActive(true);
    }
    
    void HideFrames()
    {
        if (frameTop != null) frameTop.gameObject.SetActive(false);
        if (frameBottom != null) frameBottom.gameObject.SetActive(false);
        if (frameLeft != null) frameLeft.gameObject.SetActive(false);
        if (frameRight != null) frameRight.gameObject.SetActive(false);
    }
}
