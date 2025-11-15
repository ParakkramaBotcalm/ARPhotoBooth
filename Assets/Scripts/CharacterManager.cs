using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    [System.Serializable]
    public class CharacterOption
    {
        public string id;
        public GameObject characterPrefab;
    }
    
    [Header("Character Options")]
    public CharacterOption[] characters;
    
    [Header("Spawn Settings")]
    public Vector3 spawnPosition = new Vector3(0, 0, -2);  // ← IN FRONT OF CAMERA
    public Vector3 spawnRotation = new Vector3(0, 180, 0);
    public Vector3 spawnScale = new Vector3(1, 1, 1);
    
    private GameObject currentCharacter;
    
    void Start()
    {
        Debug.Log("CharacterManager initialized with " + characters.Length + " characters");
    }
        
    public void SetCharacter(string characterId)
    {
        Debug.Log("CharacterManager: Setting character to '" + characterId + "'");
        
        // Destroy previous character
        if (currentCharacter != null)
        {
            Debug.Log("Destroying previous character");
            Destroy(currentCharacter);
        }
        
        // Find matching character
        CharacterOption selected = null;
        foreach (CharacterOption option in characters)
        {
            Debug.Log($"Checking character option: {option.id}");
            if (option.id == characterId)
            {
                selected = option;
                Debug.Log($"Match found: {option.id}");
                break;
            }
        }
        
        if (selected == null)
        {
            Debug.LogError($"Character '{characterId}' not found in characters array!");
            Debug.Log($"Available characters: {characters.Length}");
            for (int i = 0; i < characters.Length; i++)
            {
                Debug.Log($"  - {i}: {characters[i].id}");
            }
            return;
        }
        
        if (selected.characterPrefab == null)
        {
            Debug.LogError($"Character prefab for '{characterId}' is null!");
            return;
        }
        
        // Spawn character
        Debug.Log($"Spawning character at position: {spawnPosition}");
        currentCharacter = Instantiate(
            selected.characterPrefab, 
            spawnPosition, 
            Quaternion.Euler(spawnRotation)
        );
        
        currentCharacter.transform.localScale = spawnScale;
        currentCharacter.name = "Character_" + characterId;
        
        Debug.Log($"Character '{characterId}' spawned successfully at {currentCharacter.transform.position}!");
    }

}
