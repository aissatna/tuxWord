using UnityEngine;

public class Ground : MonoBehaviour
{
    [Header("Ground settings")]
    public float width = 80f;
    public float depth = 100f;

    private void Awake()
    {
        Debug.Log("Ground initialized 🌱");
        ResizeGround();
    }

    private void ResizeGround()
    {
        // On adapte l’échelle du sol
        transform.localScale = new Vector3(width / 10f, 1f, depth / 10f);
    }
}
