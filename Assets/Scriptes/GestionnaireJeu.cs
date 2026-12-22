using Mono.Cecil.Cil;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GestionnaireJeu : MonoBehaviour
{
    //événements
    public static event Action DonneesModifier;
    public static event Action ToutesPiecesRamasse;
    public static event Action OnJeuPerdu;
    //instance
    public static GestionnaireJeu Instance { get; private set; }
    // données afficher dans le UI
    private int piece = 0;
    private int score = 0;
    private int pointDeVieRestant;
    private int totalPieceExist;
    /// <summary>
    ///  appelée une seule fois quand l'objet est créé
    /// </summary>
    private void Awake()
    {
        Instance = this;
        // FindObjectsByType<Piece>().Length; Code inspiré. source: ia model: chatgpt
        totalPieceExist = FindObjectsByType<Piece>().Length;// récupérer le totale de piéce qui sont dans la scéne
        LibererCursor(true);//curseur est libre au début pour que utilisateur puisse cliquer sur commancer
        PlayerController.JoueurEstMort += ReloadJeu; // la fonctionne est abonnée dans awake pour récuperer le nombre de point de vie (j'ai essayé sur start je ne récupére pas le nombre de point de vie au lancement de jeu parcontre quand estMort relancer apéres une chute je récupére point de vie restant) cette solution a été suggéré par ia (chatgpt)
    }
    /// <summary>
    /// appelée une fois au début du jeu après Awake()
    /// abonne les méthodes aux événements
    /// </summary>
    void Start()
    {
        Time.timeScale = 0;// jeu en pause
        GestionnaireUi.onQuitte += QuitterJeu; // quitter le jeu
        GestionnaireUi.onRecommence += ReloadJeu; // recommencer le jeu
        GestionnaireUi.DemarreJeu += DemarrerJeu;//lancer le jeu
        PlayerController.JoueurEstMort += ReloadJeu;//relancer le jeu quand il n'y'a plus de point de vie
        Piece.PieceRamassee += Incrementer; // incrementer le nombre de peice et le score
        
    }
    /// <summary>
    /// désabonne toutes les méthodes abonnées dans <see cref="Start"/>.
    /// </summary>
    private void OnDestroy()
    {
        GestionnaireUi.onQuitte -= QuitterJeu;
        GestionnaireUi.onRecommence -= ReloadJeu;
        GestionnaireUi.DemarreJeu -= DemarrerJeu;
        PlayerController.JoueurEstMort -= ReloadJeu;
        Piece.PieceRamassee -= Incrementer;
    }
    /// <summary>
    /// retourne une chaîne de caractères qui contient le nombre de pièces ramassées par rapport au nombre total de pièces.
    /// </summary>
    /// <returns>la progression sous la forme « ramassées/total » par exemple <b>"3/35"</b></returns>
    public string ObtenirProgressionPieces()
    {
        return $"{piece}/{totalPieceExist}";
    }
    /// <summary>
    /// retourne une chaîne de caractères qui contient le score
    /// </summary>
    /// <returns>score</returns>
    public string ObtenireScore()
    {
        return $"point: {score}";
    }
    /// <summary>
    /// retourne une chaîne de caractères qui contient le nombre de point de vie
    /// </summary>
    /// <returns></returns>
    public string ObtenirPointDevie()
    {
        return $"{pointDeVieRestant}";
    }
    /// <summary>
    /// appelée quand le joueur ramasse une pièce (abonnée à l'événement <see cref="Piece.PieceRamassee"/>).
    /// <list type="bullet">
    ///   <item><description>ajoute 1 au nombre de pièces ramassées.</description></item>
    ///   <item><description>ajoute la valeur de la pièce au score.</description></item>
    ///   <item><description>lance l'événement <see cref="DonneesModifier"/> pour mettre à jour l'interface en declanchant la fonctionne abonnée <see cref="GestionnaireUi.Actualiser"/></description></item>
    ///   <item><description>Appelle <see cref="PiecesRamasser"/> pour vérifier si toutes les pièces sont ramassées.</description></item>
    /// </list>
    /// </summary>
    /// <param name="valeur">Valeur de la pièce ramassée, ajoutée au score.</param>
    private void Incrementer(int valeur)
    {
        piece++;
        score += valeur;
        DonneesModifier?.Invoke();
        PiecesRamasser();
    }
    /// <summary>
    /// charger la scene et remettre le temps à la vitesse normale 
    /// </summary>
    private void ReloadJeu()
    {
        // code inspiré d'une solution générer par ia model : chatgpt
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // rechrger la scéne
        Time.timeScale = 1; // remet le jeu a la vitesse normale
        // fin du code emprunte
    }
    /// <summary>
    /// appelée quand les points de vie du joueur changent (abonnée à l'événement <see cref="PlayerController.JoueurEstMort"/>).
    /// <list type="bullet">
    ///   <item><description>mettre à jour les points de vie restants.</description></item>
    ///   <item><description>lance l'événement <see cref="DonneesModifier"/> pour mettre à jour l'interface.</description></item>
    ///   <item><description>si le joueur n'a plus de points de vie lance l'événement <see cref="OnJeuPerdu"/> pour lancer <see cref="GestionnaireUi.GameOver"/> </description></item>
    /// </list>
    /// </summary>
    /// <param name="pointDeVie">Points de vie restants du joueur.</param>
    private void ReloadJeu(int pointDeVie)
    {
        pointDeVieRestant = pointDeVie;
        DonneesModifier?.Invoke();
        if (pointDeVie <= 0)
        {
            OnJeuPerdu?.Invoke();
           
        }
    }
    /// <summary>
    /// appelée quand utilisateur clique sur quitter (abonnée à l'événement <see cref="GestionnaireUi.onQuitte"/>).
    /// </summary>
    /// ça fonctionne uniquement quand le jeu est compilé
    private void QuitterJeu()
    {
        //code emprunte source: ia model: chatgpt
        Application.Quit();
        //fin du code emprunte
    }
    /// <summary>
    /// vérifie si le joueur a ramassé toutes les pièces
    /// si le nombre de pièces ramassées est égal au nombre total de pièces on lance l'événement <see cref="ToutesPiecesRamasse"/> pour activer la téléportation
    /// </para>
    /// </summary>
    private void PiecesRamasser()
    {
        if (piece == totalPieceExist)
        {
            ToutesPiecesRamasse?.Invoke();
        }
    }
    /// <summary>
    /// quand utilisateur clique sur commencer  (abonnée au <see cref="GestionnaireUi.CommencerJeu"/> )
    /// mettre le temps à la vitesse normale
    /// lock le curseur
    /// </summary>
    private void DemarrerJeu()
    {
        Time.timeScale = 1;
        LibererCursor(false);

    }
    /// <summary>
    /// libère ou bloque le curseur de la souris.
    /// <list type="bullet">
    ///   <item><description>true : le curseur est visible et peut bouger partout (pour cliquer dans les menus)</description></item>
    ///   <item><description>false : le curseur est caché et reste au centre de l'écran (pour tourner la caméra pendant le jeu)</description></item>
    /// </list>
    /// </summary>
    /// <param name="estLibre"><c>true</c> pour libérer le curseur, <c>false</c> pour le bloquer.</param>
    /// cette méthode est développée avec ia en lui demandant comment liberer le curseur comment le cacher pendant le jeu etc
    public void LibererCursor(bool estLibre)
    {
        if (estLibre)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        
    }
    
}
