using UnityEngine;

public abstract class Load<T> where T : Object
{
    public static T From(GameObject gameObject)
    {
        if (!gameObject.TryGetComponent<T>(out var loadedElement))
        {
            Debug.LogError($"Le composant de type {loadedElement} est manquant sur ce GameObject.");
        }

        return loadedElement;
    }
}