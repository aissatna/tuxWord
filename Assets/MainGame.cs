using UnityEngine;

public class MainGame : MonoBehaviour
{
    [Header("Scene References")]
    public Transform worldRoot; 

    void Start()
    {
        Debug.Log("TuxWord started 🚀");

        if (worldRoot == null)
        {
            Debug.LogError("World Root is NOT assigned !");
            return;
        }
    }
}