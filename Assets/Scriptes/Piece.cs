
using System;
using UnityEngine;

public class Piece : MonoBehaviour
{
    public static event Action<int> PieceRamassee;

    [SerializeField] private TypePiece typePiece; // objet de scriptable object

    /// <summary>
    /// appelée une fois au début du jeu.
    /// <para>
    /// applique le matériau du type de pièce au Renderer pour que la pièce ait la bonne couleur
    /// on vérifie d'abord que le renderer et le type de pièce existent pour éviter une erreur
    /// </para>
    /// </summary>
    private void Start()
    {
        Renderer renderer = GetComponent<Renderer>();

        if (renderer != null && typePiece != null)
        {
            renderer.material = typePiece.getMaterial();
        }
    }
    /// <summary>
    /// appelée automatiquement quand un objet entre dans la zone (trigger) de la pièce
    /// <list type="bullet">
    ///   <item><description>si l'objet n'est pas le joueur (tag « Player »), il ne se passe rien.</description></item>
    ///   <item><description>si c'est le joueur, on lance l'événement <see cref="PieceRamassee"/> avec la valeur de la pièce qui va etre récupérer par <seealso cref="GestionnaireJeu.Incrementer(int)"/></description></item>
    ///   <item><description>ensuite, on détruit la pièce pour qu'elle disparaisse de la scène</description></item>
    /// </list>
    /// </summary>
    /// <param name="other">Le collider de l'objet qui vient d'entrer dans la zone.</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PieceRamassee?.Invoke(typePiece.getValeur());
            Destroy(gameObject);
        }
    }
}
