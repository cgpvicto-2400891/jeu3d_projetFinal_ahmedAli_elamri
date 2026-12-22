
using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// le code est partiellement inspiré de note du cours https://cours-alexandre-ouellet.github.io/jeux-3d/abc/gestion-camera/?h=d%C3%A9p#les-autres-mouvements
/// la structure du code et gestion de l'input system
/// </summary>
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Animator))]

public class PlayerController : MonoBehaviour
{
    // les evenements
    public static event Action<int> JoueurEstMort;
    public static event Action OnSaut;
    public static event Action<bool> OnCourse;

    [Header("Déplacement")]
    [SerializeField] private float vitesse = 5f;
    [SerializeField] private float vitesseRotation = 12f;

    [Header("Saut")]
    [SerializeField] private float vitesseSaut = 6f;
    [SerializeField] private float margeSol = 0.1f;
    [SerializeField] private LayerMask coucheSol;

    [Header("Caméra")]
    [SerializeField] private Transform pivotCamera;
    [SerializeField] private float hauteurCamera = 1.5f;
    [SerializeField] private float sensibiliteSouris = 0.1f;
    [Range(-10f, 60f)]
    [SerializeField] private float maxRotationY = 50f;
    [SerializeField] private float minRotationY = 5f;

    [Header("Téléportation")]
    [SerializeField] private Transform teleportationPosition;
    [SerializeField] private int pointDeVie = 5;

    private Rigidbody rb;
    private Collider joueurCollider;
    private Animator animator;

    private PlayerInput controles;
    private InputAction actionDeplacement;
    private InputAction actionRotation;
    private InputAction actionSaut;

    private Vector2 deplacement;
    private Vector2 rotationSouris;

    private float angleHorizontal;
    private float angleVertical;
    private float finPropulsion;

    private bool auSol;
    private bool enCourse;
    /// <summary>
    /// appelée une seule fois quand l'objet est créé
    /// </summary>
    private void Awake()
    {
        //récupère les composants du joueur
        rb = GetComponent<Rigidbody>();
        joueurCollider = GetComponent<Collider>();
        animator = GetComponent<Animator>();
        controles = GetComponent<PlayerInput>();
        //récupère les actions d'entrée
        actionDeplacement = controles.actions.FindAction("Move");
        actionRotation = controles.actions.FindAction("Rotate");
        actionSaut = controles.actions.FindAction("Jump");
    }
    /// <summary>
    /// appelée une fois au début du jeu après Awake()
    /// abonne les méthodes aux actions d'entrée et les méthodes aux événements
    /// </summary>
    private void Start()
    {
        EstMort();
        actionDeplacement.performed += CommencerDeplacement;
        actionDeplacement.canceled += TerminerDeplacement;
        actionRotation.performed += CommencerRotation;
        actionRotation.canceled += TerminerRotation;
        actionSaut.performed += Sauter;
        Teleporte.TeleporteJoueur += Teleporter;
        ChuteDetection.OnChute += Respawn;
    }
    /// <summary>
    /// appelée quand le joueur est détruit
    /// <para>
    /// désabonne toutes les méthodes abonnées dans <see cref="Start"/>.
    /// </para>
    /// </summary>
    private void OnDestroy()
    {
        actionDeplacement.performed -= CommencerDeplacement;
        actionDeplacement.canceled -= TerminerDeplacement;
        ChuteDetection.OnChute -= Respawn;
        actionRotation.performed -= CommencerRotation;
        actionRotation.canceled -= TerminerRotation;
        actionSaut.performed -= Sauter;
        Teleporte.TeleporteJoueur -= Teleporter;
    }
    /// <summary>
    /// Appelée à chaque frame.
    /// <list type="bullet">
    ///   <item><description>lancer la méthode <see cref="TournerCamera"/></description></item>
    ///   <item><description>envoie la vitesse du joueur à l'Animator pour passer en douceur de l'animation d'attente à celle de courir.</description></item>
    /// </list>
    /// </summary>
    private void Update()
    {
        TournerCamera();
      // cette ligne du code est inspiré d'une solution genéré par ia 
        animator.SetFloat("Speed", deplacement.magnitude, 0.1f, Time.deltaTime);
      // fin du code
    }
    /// <summary>
    /// appelée à chaque frame physique.
    /// <list type="number">
    ///   <item><description>vérifie si le joueur est au sol</description></item>
    ///   <item><description>déplace le joueur</description></item>
    ///   <item><description>détecte si le joueur court</description></item>
    /// </list>
    /// </summary>

    private void FixedUpdate()
    {   
        VerifierSol();
        if (Time.time >= finPropulsion) // si la propulsion est terminé
        {
            Deplacer();                 // appelle la méthode déplacer 
        }
        DetecterCourse();
    }
    /// <summary>
    /// Appelée à chaque frame, après tous les Update().
    /// </summary>
    private void LateUpdate()
    {
        //place le pivot de la caméra au-dessus du joueur une fois que le joueur a fini de bouger pour cette frame
        pivotCamera.position = transform.position + Vector3.up * hauteurCamera;
    }

    /// <summary>
    /// récupération les valeurs des touches (awsd)
    /// </summary>
    /// <param name="contexte"></param>

    private void CommencerDeplacement(InputAction.CallbackContext contexte)
    {
        deplacement = contexte.ReadValue<Vector2>();
    }
    /// <summary>
    /// remet la variable à zero
    /// </summary>
    /// <param name="contexte"></param>
    private void TerminerDeplacement(InputAction.CallbackContext contexte)
    {
        deplacement = Vector2.zero;
    }
    /// <summary>
    /// cette méthode permet de deplacer le joueur selon la direction de la caméra et le fait pivoter vers son mouvement
    /// <explication>
    ///   premiérement je convertis les angles en degrés <strong>(en quaternion) grâce à Quaternion.Euler()</strong>, puis transfrome l'entree du joueur en direction 3d <strong>alignée avec l'angle de la camera</strong>
    ///   puis j'applique la vitesse en x et z je garde la vitesse en y pour le saut et gravité
    ///   ensuite je verifie si le joueur bouge si oui je le pivote avec fluidité vers la cible
    /// </explication>
    /// </summary>
    /// cette méthode est codée avec l'aide de l'ia (model utilisé: chatgpt) , je lui pose des questions il m'explique en montrant des exemples.

    private void Deplacer()
    {
        Quaternion rotationCamera = Quaternion.Euler(0f, angleHorizontal, 0f);
        Vector3 direction =  rotationCamera * new Vector3(deplacement.x, 0f, deplacement.y);
        rb.linearVelocity = new Vector3(direction.x * vitesse , rb.linearVelocity.y , direction.z * vitesse);
        if (direction.sqrMagnitude > 0.01f)
        {
            // rotation qui fait regarder le joueur dans la direction du mouvement
            Quaternion cible = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, cible, vitesseRotation * Time.fixedDeltaTime));
        }
    }

    /// <summary>
    /// récupération le mouvement de la souris pour faire tourner la camera
    /// </summary>
    /// <param name="contexte"></param>

    private void CommencerRotation(InputAction.CallbackContext contexte)
    {
        rotationSouris = contexte.ReadValue<Vector2>();
    }

    private void TerminerRotation(InputAction.CallbackContext contexte)
    {
        rotationSouris = Vector2.zero;
    }
    /// <summary>
    /// cette méthode fait tourner  ou plus précisément le GameObject (pivotCamera) la cible de la cinemchinecaméra.
    /// <para>
    /// La caméra tourne horizontalement ainsi verticalement selon le mouvement de la souris.
    /// </para>
    /// </summary>
    private void TournerCamera()
    {
        angleHorizontal += rotationSouris.x * sensibiliteSouris;
        //limite l'angle vertical pour éviter que la caméra se retourne ou passer sous le sol
        angleVertical = Mathf.Clamp(angleVertical - rotationSouris.y * sensibiliteSouris, minRotationY, maxRotationY);
        //faire tourner la caméra
        pivotCamera.rotation = Quaternion.Euler(angleVertical, angleHorizontal, 0f);
    }

    /// <summary>
    /// Permet au joueur de sauter quand il appuie sur Espace (action Jump).
    /// <list type="bullet">
    ///   <item><description>Premièrement, on vérifie si le joueur est au sol. Sinon, il ne se passe rien.</description></item>
    ///   <item><description>Si le joueur est au sol, on applique une vitesse verticale au Rigidbody.</description></item>
    ///   <item><description>On met <c>auSol</c> à false pour empêcher un deuxième saut avant la prochaine vérification du sol.</description></item>
    ///   <item><description>On active l'animation « Sauter ».</description></item>
    ///   <item><description>On lance l'événement <see cref="OnSaut"/> pour déclencher la méthode qui joue le son du saut (<see cref="GestionnaireAudio.JouerSaut"/>).</description></item>
    /// </list>
    /// </summary>
    /// <param name="contexte">Informations de l'action Jump (non utilisées ici).</param>
    /// <seealso cref="GestionnaireAudio.JouerSaut"/>

    private void Sauter(InputAction.CallbackContext contexte)
    {
        if (!auSol) return;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x,vitesseSaut,rb.linearVelocity.z);
        auSol = false;
        animator.SetTrigger("Sauter");
        OnSaut?.Invoke();
    }

    /// <summary>
    /// cette méthode sert à vérifier si le joueur est au sol grâce à <see cref="Physics.Raycast(Ray)"/>
    /// </summary>

    private void VerifierSol()
    {
        // longueur du rayon du centre du joueur jusqu'à ses pieds plus une petite marge
        float distance = joueurCollider.bounds.extents.y + margeSol;
        // point de depart (le centre du joueur)
        Vector3 origine = joueurCollider.bounds.center;
        // lance un rayon vers le bas 
        auSol = Physics.Raycast(origine, Vector3.down, distance, coucheSol);
        //lance animation
        animator.SetBool("EstAuSol", auSol);
    }
    /// <summary>
    /// cette fontionne sert à invoker event <see cref="OnCourse"/> pour lancer le son du course quand le joueur est en train de courir en declanchant la fonctionne 
    /// <seealso cref="GestionnaireAudio.ChangerCourse(bool)"/>
    /// </summary>
    /// 

    private void DetecterCourse()
    {
        bool court = auSol && deplacement.sqrMagnitude > 0.01f;
        if (court != enCourse)
        {
            enCourse = court;
            OnCourse?.Invoke(enCourse);
        }
    }

    /// <summary>
    /// cette fonctionne teleporte le joueur en lui donnant la position d'un gameObject
    /// </summary>
    private void Teleporter()
    {
        rb.position = teleportationPosition.position;
    }
    /// <summary>
    /// cette fonction sert à reinitialiser la position du joueur en lui donnant la position du départ
    /// </summary>
    /// <param name="pointRespawn">param envoyé à travers event de <see cref="ChuteDetection.OnChute"/></param>
    private void Respawn(Transform pointRespawn)
    {
        pointDeVie -= 1;
        EstMort();
        rb.position = pointRespawn.position;
    }
    /// <summary>
    /// fontionne qui invoke <see cref="JoueurEstMort"/> 
    /// pour lancer la fonctionne <seealso cref="GestionnaireJeu.ReloadJeu(int)"/> 
    /// qui reçoit les point de vie pour mettre à jour  <see cref="GestionnaireJeu.pointDeVieRestant"/> pour mettre à jour l'interface
    /// </summary>
    private void EstMort()
    {
        // déclencher 
       JoueurEstMort?.Invoke(pointDeVie);   
    }
    /// <summary>
    /// cette méthode est inspiré d'une solution généré par ia model chatgpt
    /// suspend le déplacement temporairement pour laisser la trampoline propulser le joueur
    /// </summary>
    /// <param name="duree">la duree de blockage du mouvement</param>
    /// au début j'avais un probléme quand le joueur rentre dans la zone trigger de trompoline celle de gauche ou droit le joueur ne se propulse pas
    /// donc j'ai demandé chat gpt il m'a expliqué le probléme vient de cette line de code <remarks>rb.linearVelocity = new Vector3(direction.x * vitesse , rb.linearVelocity.y , direction.z * vitesse);</remarks>
    /// de la methode <see cref="Deplacer"/> elle garde la vitesse de y normale (trompline haut fonctionne sans probléme) mais elle ècrase x et z à chaque frame 
    /// c'est pour ça la poussée à gauche ou à droite est donc annulée presque immédiatement
    public void BloquerMouvement(float duree)
    {
        finPropulsion = Time.time + duree;
    }
   
}
