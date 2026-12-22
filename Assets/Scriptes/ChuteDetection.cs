using System;
using Unity.VisualScripting;
using UnityEngine;

public class ChuteDetection : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Transform pointRespawn;
    public static event Action<Transform> OnChute;

    /// <summary>
    /// appelée automatiquement quand un objet rentré dans la zone de chute
    /// si c'est le joueur déclenche l'événement <see cref="OnChute"/> avec le point de réapparition qui va être récupéré par <see cref="PlayerController.Respawn(Transform)"/>
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnChute?.Invoke(pointRespawn);
        }
    }
}
