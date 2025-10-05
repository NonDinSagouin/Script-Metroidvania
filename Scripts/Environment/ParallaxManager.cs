using System.Collections.Generic;
using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    [Header("Parallax Settings")]
    [SerializeField] private bool isActive = true;
    [SerializeField] private bool isInfinite = false;
    [SerializeField] private bool isCentered = false;

    [Header("Effect Settings")]
    [Tooltip("Effet de parallaxe appliqué à chaque couche")]
    [SerializeField] private float parallaxEffectPerLayer = 0.1f;

    [Header("Limits")]
    [SerializeField] private float minLimit = float.NegativeInfinity;
    [SerializeField] private float maxLimit = float.PositiveInfinity;

    [Header("Camera Reference")]
    [SerializeField] private Camera targetCamera;

    private List<ParallaxLayer> parallaxLayers = new List<ParallaxLayer>();
    private Transform cameraTransform;

    void Start()
    {
        InitializeCamera();
        InitializeLayers();
    }

    void FixedUpdate()
    {
        if (!isActive || cameraTransform == null) return;

        UpdateParallaxLayers();
    }

    // S'assure que les couches sont mises à jour dans l'éditeur quand les propriétés changent
    void OnValidate()
    {
        if (parallaxLayers != null && parallaxLayers.Count > 0)
        {
            foreach (var layer in parallaxLayers)
            {
                if (layer != null)
                    ConfigureLayer(layer);
            }
        }
    }

    // Initialise la référence de caméra
    private void InitializeCamera()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera != null)
            cameraTransform = targetCamera.transform;
        else
            Debug.LogError("Aucune caméra trouvée pour ParallaxManager!");
    }

    // Initialise et configure les couches de parallaxe
    private void InitializeLayers()
    {
        parallaxLayers.Clear();

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.TryGetComponent<ParallaxLayer>(out var layer))
            {
                parallaxLayers.Add(layer);
                ConfigureLayer(layer);
            }
        }

        Debug.Log($"ParallaxManager initialisé avec {parallaxLayers.Count} couches");
    }

    // Met à jour chaque couche de parallaxe
    private void UpdateParallaxLayers()
    {
        float currentParallaxEffect = 0f;

        foreach (ParallaxLayer layer in parallaxLayers)
        {
            // Met à jour les paramètres si changés dans l'éditeur
            layer.IsCentered = isCentered;
            layer.MinLimit = minLimit;
            layer.MaxLimit = maxLimit;

            layer.UpdateParallax(cameraTransform, currentParallaxEffect);

            if (isInfinite)
            {
                layer.HandleInfinite();
            }

            currentParallaxEffect += parallaxEffectPerLayer;
        }
    }

    // Configure les paramètres de couche individuelle
    private void ConfigureLayer(ParallaxLayer layer)
    {
        layer.IsCentered = isCentered;
        layer.MinLimit = minLimit;
        layer.MaxLimit = maxLimit;
        layer.disableInfiniteScrolling = !isInfinite;
    }
    
    /// <summary>
    /// Définit l'état actif de l'effet de parallaxe.
    /// </summary>
    public void SetActive(bool active) => isActive = active;
    
    /// <summary>
    /// Définit l'état infini de l'effet de parallaxe.
    /// </summary>
    public void SetInfinite(bool infinite) => isInfinite = infinite;
    
    /// <summary>
    /// Définit si l'effet de parallaxe est centré.
    /// </summary>
    public void SetCentered(bool centered) => isCentered = centered;
    
    /// <summary>
    /// Définit l'effet de parallaxe par couche.
    /// </summary>
    public void RefreshLayers() => InitializeLayers();
}