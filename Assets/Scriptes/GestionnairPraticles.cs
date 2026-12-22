using UnityEngine;

public class GestionnairPraticles : MonoBehaviour
{
    [SerializeField] private ParticleSystem particules;
    /// <summary>
    /// appelée une fois aprés créatin de l'objet
    /// récupération de composant particlesystem pour que je puisse le démarrer ou l'arréter
    /// </summary>
    private void Awake()
    {
        particules = GetComponent<ParticleSystem>();
        particules.Stop(); // j'arréte
    }
    private void Start()
    {
        ParcourTerminie.OnEstArrive += StartCelebration;
    }
    private void OnDestroy()
    {
        ParcourTerminie.OnEstArrive -= StartCelebration;
    }
    /// <summary>
    /// fonctionne abonner à l'événement <see cref="ParcourTerminie.OnEstArrive"/>
    /// quand le joueur arrive au finle jouer les particeles 
    /// </summary>
    private void StartCelebration()
    {
        particules.Play();
    }
}
