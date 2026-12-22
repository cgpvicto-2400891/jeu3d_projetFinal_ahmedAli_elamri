using UnityEngine;

public class Plateforme : MonoBehaviour
{
    /// <summary>
    /// appelée quand un objet touche la plateforme
    /// <para>
    /// Si c'est le joueur il devient enfant de la plateforme pour se déplacer avec elle
    /// </para>
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // cette ligne du code est inspiré d'un exemple de note du cours: https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/pool-objets/?h=SetPare section: Structurer les objets du pool .
            collision.transform.SetParent(transform);
        }
    }
    /// <summary>
    /// appelée quand un objet arrête de toucher la plateforme.
    /// <para>
    /// si c'est le joueur il n'est plus enfant de la plateforme et se déplace de nouveau librement.
    /// </para>
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
