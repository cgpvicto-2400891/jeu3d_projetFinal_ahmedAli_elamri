using System;
using UnityEngine;

public class Teleporte : MonoBehaviour
{
    // les evenements
    public static event Action TeleporteJoueur;
    public static event Action<bool> OuvreInfoPanel;
    [SerializeField] private bool ToutesPiecesRamasse = false;
    /// <summary>
    /// appelée une fois au début du jeu après Awake()
    /// abonne  la méthode <see cref="ToutRamasser"/> à l'événement <seealso cref="GestionnaireJeu.ToutesPiecesRamasse"/> 
    /// </summary>
    private void Start()
    {
        GestionnaireJeu.ToutesPiecesRamasse += ToutRamasser;
    }
    /// <summary>
    /// désabonne la méthode <see cref="ToutRamasser"/> abonnées dans <see cref="Start"/>.
    /// </summary>
    private void OnDestroy()
    {
        GestionnaireJeu.ToutesPiecesRamasse -= ToutRamasser;
    }
    /// <summary>
    /// appelée automatiquement quand un objet entre dans la zone (trigger) du cube de téléportation.
    /// <list type="bullet">
    ///   <item><description>Si l'objet n'est pas le joueur (tag « Player »), il ne se passe rien.</description></item>
    ///   <item><description>Si toutes les pièces sont ramassées, on lance l'événement <see cref="TeleporteJoueur"/> pour téléporter le joueur.</description></item>
    ///   <item><description>Sinon, on lance l'événement <see cref="OuvreInfoPanel"/> pour afficher le panneau <see cref="GestionnaireUi.infoTeleportationpanel"/>.</description></item>
    /// </list>
    /// </summary>
    /// <param name="other">Le collider de l'objet qui vient d'entrer dans la zone.</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (ToutesPiecesRamasse)
            {
               TeleporteJoueur?.Invoke();
            }
            else
            {
                OuvreInfoPanel?.Invoke(true);
            }
        }
    }
    /// <summary>
    /// Appelée automatiquement quand un objet sort de la zone (trigger) du cube de téléportation.
    /// <list type="bullet">
    ///   <item><description>Si l'objet n'est pas le joueur (tag « Player »), il ne se passe rien.</description></item>
    ///   <item><description>Sinon, on lance l'événement <see cref="OuvreInfoPanel"/> pour fermer le panneau <see cref="GestionnaireUi.infoTeleportationpanel"/>.</description></item>
    /// </list>
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            OuvreInfoPanel?.Invoke(false);
        }
    }
    /// <summary>
    /// met <see cref="ToutesPiecesRamasse"/> à true
    /// </summary>
    private void ToutRamasser()
    {
        ToutesPiecesRamasse = true;
    }
   
}
