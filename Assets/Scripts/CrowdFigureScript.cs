using UnityEngine;

public class CrowdFigureScript : MonoBehaviour
{//script used to automatically assign a random crowd character sprite to the SilhouetteFigure prefabs in the Runway scene. 
    [SerializeField] private Transform centerEye;
    [SerializeField] private Sprite[] figures;
    [SerializeField] private float targetHeight = 1f; // Target height for all figures
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = figures[Random.Range(0, figures.Length)];
        
        // Scale the sprite to maintain consistent height
        NormalizeHeight();
    }

    private void NormalizeHeight() //ensure all sprites have same height regardless of image size.
    {
        if (spriteRenderer.sprite == null) return;
        
        // Get the actual height of the sprite in world units
        float spriteHeight = spriteRenderer.sprite.bounds.size.y;
        
        // Calculate the scale factor needed to reach target height
        float scaleFactor = targetHeight / spriteHeight;
        
        // Apply uniform scaling to maintain aspect ratio
        transform.localScale = new Vector3(scaleFactor, scaleFactor, scaleFactor);
    }

    void Update() //billboard effect here
    {
        if (!centerEye) return;

        // Calculate direction to camera, but only use horizontal components
        Vector3 toCamera = centerEye.position - transform.position;
        
        // Project onto the horizontal plane (ignore Y difference)
        toCamera.y = 0;
        
        // Only rotate if there's a meaningful horizontal distance
        if (toCamera.sqrMagnitude > 0.001f)
        {
            // Look at the camera position, but only rotate around Y axis
            Quaternion targetRotation = Quaternion.LookRotation(-toCamera.normalized);
            
            // Keep only the Y rotation
            Vector3 eulerAngles = targetRotation.eulerAngles;
            transform.rotation = Quaternion.Euler(0, eulerAngles.y, 0);
        }
    }
}
