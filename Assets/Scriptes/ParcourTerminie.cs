using System;
using UnityEngine;

public class ParcourTerminie : MonoBehaviour
{
    // événement
    public static event Action OnEstArrive;
    /// <summary>
    /// appelée automatiquement quand un objet entre dans la zone de finDuParcour
    /// si c'est le joueur déclenche événement <see cref="OnEstArrive"/> pour jouer le son de victoire  <see cref="GestionnaireAudio.JouerVictoire"/>
    /// et pour ouvrir le panneau de victoire <see cref="GestionnaireUi.OuvreVictoirePanel"/>
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            OnEstArrive?.Invoke();
        }
    }

}
