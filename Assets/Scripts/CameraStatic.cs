using UnityEngine;

public class CameraStatic : MonoBehaviour
{
    public static Camera get;

    void Awake()
    {
        get = GetComponent<Camera>();
    }
}
