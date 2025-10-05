using UnityEngine;

public class CameraTracker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject player;
    private Transform playerTransform;

    [Header("Parametres")]
    [SerializeField] private float flipRotationTime = 0.5f;

    private bool isInitialized = false;

    void Start()
    {
        if (!ValidateReferences())
            return;

        InitializeCamera();
        isInitialized = true;
    }

    // Valide que toutes les références nécessaires sont assignées
    private bool ValidateReferences()
    {
        if (player == null)
        {
            Debug.LogError($"Player non assigné sur {gameObject.name}");
            return false;
        }

        if (CameraManager.instance == null)
        {
            Debug.LogError("CameraManager.instance est null !");
            return false;
        }

        return true;
    }

    // Initialise la position de la caméra et les références
    private void InitializeCamera()
    {
        playerTransform = player.transform;
        transform.position = playerTransform.position;
    }

    void Update()
    {
        if (!isInitialized || playerTransform == null)
            return;

        Vector3 playerPos = playerTransform.position;
        if (transform.position != playerPos)
        {
            transform.position = playerPos;
        }
    }

    /// <summary>
    /// Fait tourner la caméra autour de l'axe Y.
    /// </summary>
    public void Turn(float rotationY)
    {
        if (!isInitialized)
            return;

        LeanTween.cancel(gameObject);
        LeanTween.rotateY(gameObject, rotationY, flipRotationTime).setEaseOutCirc();
    }
}
