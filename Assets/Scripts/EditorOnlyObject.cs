using UnityEngine;

public class EditorOnlyObject : MonoBehaviour
{
    // Destroys this object when running on a real device
    // Keeps it alive only in the Unity Editor
    void Awake()
    {
        #if !UNITY_EDITOR
        Destroy(gameObject);
        #endif
    }
}