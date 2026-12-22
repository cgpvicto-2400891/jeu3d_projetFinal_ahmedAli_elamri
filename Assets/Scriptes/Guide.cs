using System;
using UnityEngine;
using UnityEngine.Rendering;

public class Guide : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static event Action<bool> OuvreGuid;

    // code emprunte
    // source: notes du cours https://cours-alexandre-ouellet.github.io/jeux-3d/abc/placer-tour/?h=late
    [SerializeField, Tooltip("La caméra à regarder")]
    private Camera cameraARegarder;

    private void Start()
    {
        if (cameraARegarder == null)
        {
            cameraARegarder = Camera.main;
        }
    }

    private void LateUpdate()
    {
        transform.LookAt(cameraARegarder.transform, Vector3.up);
    }
    // fin du code emprunte
    /// <summary>
    /// Appelée automatiquement quand un objet entre dans la zone (trigger) d'objet (point d'intérrogation).
    ///  <list type="bullet">
    ///   <item><description>Si l'objet n'est pas le joueur (tag « Player »), il ne se passe rien.</description></item>
    ///   <item><description>Sinon, on lance l'événement <see cref="OuvreGuid"/> pour déclencher la méthode abonnée <see cref="GestionnaireUi.OuvreGuidPanel"/>pour afficher le panneau <see cref="GestionnaireUi.guidPanel"/>.</description></item>
    /// </list>
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // je passe true pour ouvre le panneau
            OuvreGuid?.Invoke(true);
        }
    }
    /// <summary>
    /// Appelée automatiquement quand un objet sort de la zone (trigger) d'objet (point d'intérrogation).
    ///  <list type="bullet">
    ///   <item><description>Si l'objet n'est pas le joueur (tag « Player »), il ne se passe rien.</description></item>
    ///   <item><description>Sinon, on lance l'événement <see cref="OuvreGuid"/> pour déclencher la méthode abonnée <see cref="GestionnaireUi.OuvreGuidPanel"/>pour fermer le panneau <see cref="GestionnaireUi.guidPanel"/>.</description></item>
    /// </list>
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //je passe false pour fermer le panneau
            OuvreGuid?.Invoke(false);
        }
    }
}
