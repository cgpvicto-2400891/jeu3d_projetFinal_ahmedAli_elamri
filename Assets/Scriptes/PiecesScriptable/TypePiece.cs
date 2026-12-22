using UnityEngine;

[CreateAssetMenu(fileName = "TypePiece", menuName = "Scriptable Objects/TypePiece")]
public class TypePiece : ScriptableObject
{
    // nom de la piéce
    [SerializeField] private string nom;
    // la valeur de la piéce
    [SerializeField] private int valeur;
    // le materiel de la piéce
    [SerializeField] private Material material;
    /// <summary>
    /// retourne le nom de la piéce
    /// </summary>
    /// <returns>nom</returns>
    public string getNom() { return nom; }
    /// <summary>
    /// retourne la valeur de la piéce
    /// </summary>
    /// <returns>valeur</returns>
    public int getValeur() { return valeur; }
    /// <summary>
    /// retoune le materiél de la piéce
    /// </summary>
    /// <returns>materiél</returns>
    public Material getMaterial() { return material; }
}
