using System.Xml.Serialization;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Gestionnaire principal des caméras Cinemachine pour le jeu
/// Gère le basculement entre les différentes caméras virtuelles
/// </summary>
public class CameraManager : MonoBehaviour
{
    /// <summary>
    /// Instance singleton pour un accès global
    /// </summary>
    public static CameraManager instance;

    [Header("Parametres")]
    [SerializeField] private CinemachineCamera[] allVirtualCameras; // Toutes les caméras virtuelles disponibles

    /// <summary>
    /// Obtient la caméra virtuelle actuellement active.
    /// </summary>
    public CinemachineCamera currentCamera { get; private set; }
    /// <summary>
    /// Obtient le compositeur de cadrage de la caméra virtuelle actuellement active.
    /// </summary>
    public CinemachinePositionComposer currentFramingTransposer { get; private set; }

    protected void Awake()
    {
        // Implémentation singleton thread-safe
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        // Initialisation des caméras et persistance de scène
        InitializeCameras();
        DontDestroyOnLoad(gameObject);
    }

    // Initialise les caméras virtuelles et active la première caméra trouvée
    private void InitializeCameras()
    {
        if (allVirtualCameras == null || allVirtualCameras.Length == 0)
        {
            Debug.LogError("Aucune caméra virtuelle assignée au CameraManager!");
            return;
        }

        // Rechercher et activer la première caméra active
        foreach (var camera in allVirtualCameras)
        {
            if (camera != null && camera.enabled)
            {
                SetCurrentCamera(camera);
            }
        }
    }

    /// <summary>
    /// Échange les caméras virtuelles
    /// </summary>
    public void SwapCamera(CinemachineCamera oldCamera, CinemachineCamera newCamera)
    {
        if (oldCamera == null || newCamera == null)
        {
            Debug.LogError("Caméras nulles passées à SwapCamera!");
            return;
        }

        // Vérifier si l'ancienne caméra est la caméra actuelle
        if (currentCamera == oldCamera)
        {
            oldCamera.enabled = false;
            newCamera.enabled = true;
            SetCurrentCamera(newCamera);
        }
    }

    // Définit la caméra actuelle
    private void SetCurrentCamera(CinemachineCamera camera)
    {
        currentCamera = camera;
        currentFramingTransposer = currentCamera?.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachinePositionComposer;
        Debug.Log(this.ToString());
    }

    /// <summary>
    /// Méthode utilitaire pour déboguer la caméra active
    /// </summary>
    public override string ToString() => $"CameraManager(CaméraActuelle: {currentCamera?.name ?? "Aucune"})";
}
