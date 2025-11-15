using UnityEngine;
using System;
using System.Collections.Generic;

public class URLParameterReader : MonoBehaviour
{
    [Header("Managers")]
    public CharacterManager characterManager;
    public FrameManager frameManager;
    
    [Header("Editor Testing")]
    public bool testInEditor = true;
    public string testCharacter = "robot";
    public string testFrame = "gold";
    
    void Start()
    {
        Debug.Log("=== URL Parameter Reader Started ===");
        ReadParameters();
    }
    
    void ReadParameters()
    {
        Dictionary<string, string> parameters = GetURLParameters();
        
        Debug.Log("Total parameters received: " + parameters.Count);
        
        // Apply character
        if (parameters.ContainsKey("character"))
        {
            string charId = parameters["character"];
            Debug.Log("Applying character: " + charId);
            if (characterManager != null)
            {
                characterManager.SetCharacter(charId);
            }
        }
        
        // Apply frame
        if (parameters.ContainsKey("frame"))
        {
            string frameId = parameters["frame"];
            Debug.Log("Applying frame: " + frameId);
            if (frameManager != null)
            {
                frameManager.SetFrame(frameId);
            }
        }
        
        Debug.Log("=== Parameter Reading Complete ===");
    }
    
    Dictionary<string, string> GetURLParameters()
    {
        Dictionary<string, string> parameters = new Dictionary<string, string>();
        
        #if UNITY_WEBGL && !UNITY_EDITOR
        
        string url = Application.absoluteURL;
        Debug.Log("Full URL: " + url);
        
        if (!string.IsNullOrEmpty(url))
        {
            try
            {
                Uri uri = new Uri(url);
                string query = uri.Query;
                
                if (query.Length > 1)
                {
                    query = query.Substring(1);
                    Debug.Log("Query string: " + query);
                    
                    string[] pairs = query.Split('&');
                    
                    foreach (string pair in pairs)
                    {
                        string[] keyValue = pair.Split('=');
                        if (keyValue.Length == 2)
                        {
                            string key = Uri.UnescapeDataString(keyValue[0]);
                            string value = Uri.UnescapeDataString(keyValue[1]);
                            parameters[key] = value;
                            Debug.Log("Parameter: " + key + " = " + value);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Error parsing URL: " + e.Message);
            }
        }
        
        #else
        
        if (testInEditor)
        {
            Debug.Log("EDITOR MODE - Using test values");
            parameters["character"] = testCharacter;
            parameters["frame"] = testFrame;
        }
        
        #endif
        
        return parameters;
    }
}
