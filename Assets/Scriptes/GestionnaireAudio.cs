using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
// code inspiré et emprunté
// source: notes du cours https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/sons/?h=audio#utiliser-et-configurer-les-audiosource
// sections: Exposer les paramètres et les modifier avec un script 
// l'ia (chatgpt) m'a aidé à coder cette classe en expliquant AudioMixer, AudioSource et AudioClip ainsi les méthodes de l'AudioSource comme Play() stop() et PlayOneShot(AudioClip)
// en montrant des exemples d'utilisation 
public class GestionnaireAudio : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioSource sourceMusique; 
    [SerializeField] private AudioSource sourceEffets;  
    [SerializeField] private AudioSource sourceCourse;  
    [SerializeField] private AudioClip sonSaut;
    [SerializeField] private AudioClip sonPiece;
    [SerializeField] private AudioClip sonTeleportation;
    [SerializeField] private AudioClip sonVictoire;
    // Limites de l'échelle de décibels du mixer utilisés par la fonction des notes du cours
    [SerializeField] private float minVolumeDecibel = -80f;
    [SerializeField] private float maxVolumeDecibel = 0f;
    private bool joueurCourt = false;
    private bool victoireJouee;
    /// <summary>
    /// appelée une fois au début du jeu.
    /// <list type="bullet">
    ///   <item><description>Lance la musique de fond.</description></item>
    ///   <item><description>Abonne les méthodes aux événements du jeu : saut, course, pièce ramassée, téléportation et arrivée.</description></item>
    /// </list>
    /// </summary>
    private void Start()
    {
        sourceMusique.Play();
        PlayerController.OnSaut += JouerSaut;
        PlayerController.OnCourse += ChangerCourse;
        Piece.PieceRamassee += JouerPiece;
        Teleporte.TeleporteJoueur += JouerTeleportation;
        ParcourTerminie.OnEstArrive += JouerVictoire;
    }

    /// <summary>
    /// appelée quand le gestionnaire audio est détruit (par exemple quand on change de scène)
    /// <para>
    /// désabonne toutes les méthodes abonnées dans <see cref="Start"/>, pour que les événements static
    /// n'appellent pas les méthodes d'un objet qui n'existe plus.
    /// </para>
    /// </summary>
    private void OnDestroy()
    {
        PlayerController.OnSaut -= JouerSaut;
        PlayerController.OnCourse -= ChangerCourse;
        Piece.PieceRamassee -= JouerPiece;
        Teleporte.TeleporteJoueur -= JouerTeleportation;
        ParcourTerminie.OnEstArrive -= JouerVictoire;
    }

    /// <summary>
    /// appelée à chaque frame. Gère le son de course.
    /// <list type="bullet">
    ///   <item><description>si le joueur court et que le son ne joue pas on le lance</description></item>
    ///   <item><description>si le joueur ne court plus et que le son joue encore on l'arrête</description></item>
    /// </list>
    /// </summary>
    private void Update()
    {
        if (joueurCourt && !sourceCourse.isPlaying)
        {
            sourceCourse.Play();
        }
        else if (!joueurCourt && sourceCourse.isPlaying)
        {
            sourceCourse.Stop();
        }
    }

    /// <summary>
    /// garde en mémoire si le joueur court ou non (abonnée à <see cref="PlayerController.OnCourse"/>)
    /// </summary>
    /// <param name="enCourse"><c>true</c> si le joueur court, <c>false</c> sinon</param>
    private void ChangerCourse(bool enCourse)
    {
        joueurCourt = enCourse;
    }

    /// <summary>
    /// joue le son du saut (abonnée à <see cref="PlayerController.OnSaut"/>)
    /// </summary>
    private void JouerSaut()
    {
        sourceEffets.PlayOneShot(sonSaut);
    }

    /// <summary>
    /// joue le son de la pièce ramassée (abonnée à <see cref="Piece.PieceRamassee"/>)
    /// </summary>
    /// <param name="valeur">Valeur de la pièce (non utilisée ici, mais nécessaire pour s'abonner à l'événement)</param>
    private void JouerPiece(int valeur)
    {
        sourceEffets.PlayOneShot(sonPiece);
    }

    /// <summary>
    /// joue le son de la téléportation (abonnée à <see cref="Teleporte.TeleporteJoueur"/>)
    /// </summary>
    private void JouerTeleportation()
    {
        sourceEffets.PlayOneShot(sonTeleportation);
    }

    /// <summary>
    /// joue le son de victoire quand le joueur arrive à la fin du parcours (abonnée à <see cref="ParcourTerminie.OnEstArrive"/>).
    /// <list type="bullet">
    ///   <item><description>si le son de victoire a déjà été joué, il ne se passe rien</description></item>
    ///   <item><description>sinon, on joue le son et on note qu'il a été joué</description></item>
    ///   <item><description>on baisse le volume de la musique dans l'Audio Mixer pour qu'on entende mieux la victoire</description></item>
    /// </list>
    /// </summary>
    private void JouerVictoire()
    {
        if (victoireJouee) return;
        victoireJouee = true;
        sourceEffets.PlayOneShot(sonVictoire);
        audioMixer.SetFloat("VolumeMusique", ConvertirLineaireVersExponentiel(0.2f));
    }
    // code emprunte
    // source: notes du cours https://cours-alexandre-ouellet.github.io/jeux-3d/programmer/sons/?h=audio#utiliser-et-configurer-les-audiosource
    // section: Gérer l'intensité sonore
    /// <summary>
    /// Convertit le pourcentage linéaire du bouton vers le bon niveau de décibels afin que l'effet du contrôle
    /// corresponde au volume entendu.
    /// </summary>
    /// <param name="volumeLineaire">Le pourcentage de puissance sonore à affecter.</param>
    /// <returns>Le nombre de décibels qui correspond à cet effet.</returns>
    private float ConvertirLineaireVersExponentiel(float volumeLineaire)
    {
        float minDb = minVolumeDecibel / 10.0f - 12.0f;
        float maxDb = maxVolumeDecibel / 10.0f - 12.0f;
        float etenduDb = maxDb - minDb;
        float echelleExponentielle = Mathf.Lerp(1.0f, Mathf.Pow(3.321928f, etenduDb), volumeLineaire);
        float pourcentageLog = Mathf.Log(echelleExponentielle, 3.321928f) / etenduDb;
        float volumeDB = Mathf.Lerp(minVolumeDecibel, maxVolumeDecibel, pourcentageLog);

        return volumeDB;
    }
    // fin du code emprunte
}