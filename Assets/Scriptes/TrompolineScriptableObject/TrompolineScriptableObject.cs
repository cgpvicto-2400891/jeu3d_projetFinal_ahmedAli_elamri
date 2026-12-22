using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

[CreateAssetMenu(fileName = "TrompolineScriptableObject", menuName = "Scriptable Objects/TrompolineScriptableObject")]
public class TrompolineScriptableObject : ScriptableObject
{
    // nom de la trompoline
    [SerializeField] private string nom;
    // la puissance de la trompoline
    [SerializeField] private int puissance;
    // direction de la trompoline
    [SerializeField] private Direction direction;

    /// <summary>
    /// retourne la puissance de la trompoline
    /// </summary>
    /// <returns>valeur</returns>
    public int getPuisssance() { return puissance; }
    /// retourne le vecteur de direction dans lequel le joueur sera propulsé
    /// lorsqu'il entre dans la zone Trigger de la trampoline.
    /// La direction dépend du choix effectué dans le ScriptableObject
    /// <list type="bullet">
    /// <item></item>
    /// </list>
    /// </summary>
    /// <returns>Vector3</returns>
    public Vector3 getDirection() 
    {
        switch (direction) 
        {
            case Direction.haut:
                return Vector3.up;
            case Direction.droit:
                return Vector3.right;
            case Direction.gauche:
                return Vector3.left;
            default: return Vector3.zero;

        }
    }

}
/// <summary>
/// enum qui contient trois direction [haut, droit, gauche]
/// </summary>
public enum Direction
{
    haut,
    droit,
    gauche
}
