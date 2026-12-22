using UnityEngine;

public class Trompoline : MonoBehaviour
{
    [SerializeField] private TrompolineScriptableObject trompline;
    private float dureeBlocage = 0.5f;
    /// <summary>
    /// appelée automatiquement quand un objet en collision avec l'objet trompoline
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter(Collision collision)
    {
        //vérifier si l'objet en collision est un joueur
        if (collision.collider.CompareTag("Player"))
        {
            //vérifier si le rb de joueur est récupètable
            if (collision.collider.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                // si oui faire sauter le joueur
                rb.AddForce(trompline.getDirection() * trompline.getPuisssance(), ForceMode.Impulse);
                if (collision.collider.TryGetComponent<PlayerController>(out PlayerController joueur))
                {
                    // bloquer le mouvement de joueur temporairement
                    joueur.BloquerMouvement(dureeBlocage);
                }
            }
        }
    }
}
