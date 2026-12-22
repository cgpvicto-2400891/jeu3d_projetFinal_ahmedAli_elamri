using System;
using System.Collections;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class GestionnaireUi : MonoBehaviour
{
    //événements
    public static event Action onRecommence;
    public static event Action onQuitte;
    public static event Action DemarreJeu;

    [Header("les texte")]
    [SerializeField] private TextMeshProUGUI pieceText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI orPieceText;
    [SerializeField] private TextMeshProUGUI rougePieceText;
    [SerializeField] private TextMeshProUGUI bleuPieceText;
    [SerializeField] private TextMeshProUGUI MessageDeVictoire;
    [SerializeField] private TextMeshProUGUI messageError;
    [SerializeField] private TextMeshProUGUI pointDeVie;

    [Header("un champs de texte")]
    [SerializeField] private TMP_InputField inputNom;

    [Header("les objets de scrptable object")]
    [SerializeField] private TypePiece orPiecevalue;
    [SerializeField] private TypePiece rougePiecevalue;
    [SerializeField] private TypePiece bleuPiecevalue;

    [Header("les panneaux")]
    [SerializeField] private GameObject guidPanel;
    [SerializeField] private GameObject teleportePanel;
    [SerializeField] private GameObject victoirePanel;
    [SerializeField] private GameObject infoTeleportationpanel;
    [SerializeField] private GameObject bienvenuPanel;
    [SerializeField] private GameObject gameOverPanel;

    private string joueurNom = "";
    private float dureeTeleportation = 3f;
    private float delaiVictoirPanel = 3f;

    /// <summary>
    /// appelée une seule fois quand l'objet est créé
    /// <para>
    /// ferme tous les panneaux, puis affiche seulement le panneau de bienvenue
    /// </para>
    /// </summary>
    private void Awake()
    {
        FermerTousPanel();
        bienvenuPanel.SetActive(true);
    }

    /// <summary>
    /// appelée une fois au début du jeu
    /// <list type="bullet">
    ///   <item><description>affiche les données de départ (pièces, score, points de vie)</description></item>
    ///   <item><description>affiche la valeur de chaque type de pièce (or, rouge, bleu)</description></item>
    ///   <item><description>abonne les méthodes aux événements du jeu pour ouvrir les bons panneaux au bon moment</description></item>
    /// </list>
    /// </summary>
    void Start()
    {
        Actualiser();
        orPieceText.text = $"vaut {orPiecevalue.getValeur()} point";
        rougePieceText.text = $"vaut {rougePiecevalue.getValeur()} points";
        bleuPieceText.text = $"vaut  {bleuPiecevalue.getValeur()} points ";
        GestionnaireJeu.OnJeuPerdu += GameOver;
        Teleporte.OuvreInfoPanel += OuvreInfoTeleportationPanel;
        ParcourTerminie.OnEstArrive += OuvreVictoirePanel;
        GestionnaireJeu.DonneesModifier += Actualiser;
        Guide.OuvreGuid += OuvreGuidPanel;
        Teleporte.TeleporteJoueur += TeleportePanel;
    }

    /// <summary>
    /// désabonne toutes les méthodes abonnées dans <see cref="Start"/>
    /// </summary>
    private void OnDestroy()
    {
        GestionnaireJeu.OnJeuPerdu -= GameOver;
        Teleporte.OuvreInfoPanel -= OuvreInfoTeleportationPanel;
        ParcourTerminie.OnEstArrive -= OuvreVictoirePanel;
        GestionnaireJeu.DonneesModifier -= Actualiser;
        Guide.OuvreGuid -= OuvreGuidPanel;
        Teleporte.TeleporteJoueur -= TeleportePanel;
    }

    /// <summary>
    /// met à jour les textes de l'interface avec les données du <see cref="GestionnaireJeu"/> :
    /// progression des pièces, score et points de vie
    /// <para>
    /// appelée au début, puis à chaque fois que l'événement <see cref="GestionnaireJeu.DonneesModifier"/> est lancé
    /// </para>
    /// </summary>
    private void Actualiser()
    {
        pieceText.text = GestionnaireJeu.Instance.ObtenirProgressionPieces();
        scoreText.text = GestionnaireJeu.Instance.ObtenireScore();
        pointDeVie.text = GestionnaireJeu.Instance.ObtenirPointDevie();
    }

    /// <summary>
    /// uuvre ou ferme le panneau du guide (abonnée à <see cref="Guide.OuvreGuid"/>)
    /// </summary>
    /// <param name="onOuvre"><c>true</c> pour ouvrir le panneau <c>false</c> pour le fermer</param>
    private void OuvreGuidPanel(bool onOuvre)
    {
        guidPanel.SetActive(onOuvre);
    }

    /// <summary>
    /// lance la coroutine qui affiche le panneau de téléportation (abonnée à <see cref="Teleporte.TeleporteJoueur"/>).
    /// </summary>
    private void TeleportePanel()
    {
        StartCoroutine(CouroutineTeleportePanel());
    }

    /// <summary>
    /// affiche le panneau de téléportation pendant quelques secondes, en mettant le jeu en pause.
    /// <list type="number">
    ///   <item><description>affiche le panneau et met le jeu en pause</description></item>
    ///   <item><description>attend <c>dureeTeleportation</c> secondes en temps réel</description></item>
    ///   <item><description>remet le jeu à vitesse normale et cache le panneau</description></item>
    /// </list>
    /// <para>
    /// on utilise <c>WaitForSecondsRealtime</c> parce que le jeu est en pause (<c>Time.timeScale = 0</c>) :
    /// <c>WaitForSeconds</c> attendrait pour toujours.
    /// </para>
    /// </summary>
    private IEnumerator CouroutineTeleportePanel()
    {
        teleportePanel.SetActive(true);
        Time.timeScale = 0f;
        // inspiré d'une solution généré par ia (model: chatgpt)
        yield return new WaitForSecondsRealtime(dureeTeleportation);
        Time.timeScale = 1f;
        teleportePanel.SetActive(false);
    }

    /// <summary>
    /// appelée par le bouton « Recommencer ». Lance l'événement <see cref="onRecommence"/> pour prévenir les autres scripts
    /// </summary>
    public void Recommencer()
    {
        onRecommence?.Invoke();
    }

    /// <summary>
    /// appelée par le bouton « Quitter ». Lance l'événement <see cref="onQuitte"/> pour prévenir les autres scripts
    /// </summary>
    public void Quitter()
    {
        onQuitte?.Invoke();
    }

    /// <summary>
    /// lance la coroutine qui affiche le panneau de victoire (abonnée à <see cref="ParcourTerminie.OnEstArrive"/>)
    /// </summary>
    private void OuvreVictoirePanel()
    {
        StartCoroutine(CoroutineVictoirPanel());
    }

    /// <summary>
    /// affiche le panneau de victoire après un petit délai.
    /// <list type="number">
    ///   <item><description>attend <c>delaiVictoirPanel</c> secondes, pour laisser le temps d'entendre le son de victoire.</description></item>
    ///   <item><description>affiche le panneau de victoire et met le jeu en pause.</description></item>
    ///   <item><description>libère le curseur pour pouvoir cliquer sur les boutons.</description></item>
    /// </list>
    /// </summary>
    private IEnumerator CoroutineVictoirPanel()
    {
        yield return new WaitForSeconds(delaiVictoirPanel);
        victoirePanel.SetActive(true);
        Time.timeScale = 0f;
        GestionnaireJeu.Instance.LibererCursor(true);
    }

    /// <summary>
    /// affiche le panneau de fin de partie quand le joueur n'a plus de points de vie (abonnée à <see cref="GestionnaireJeu.OnJeuPerdu"/>)
    /// <para>
    /// met le jeu en pause et libère le curseur pour pouvoir cliquer sur les boutons
    /// </para>
    /// </summary>
    private void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
        GestionnaireJeu.Instance.LibererCursor(true);
    }

    /// <summary>
    /// cache tous les panneaux de l'interface
    /// </summary>
    private void FermerTousPanel()
    {
        victoirePanel.SetActive(false);
        guidPanel.SetActive(false);
        teleportePanel.SetActive(false);
        infoTeleportationpanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    /// <summary>
    /// ouvre ou ferme le panneau qui dit au joueur de ramasser toutes les pièces avant de se téléporter
    /// (abonnée à <see cref="Teleporte.OuvreInfoPanel"/>).
    /// </summary>
    /// <param name="onOuvre"><c>true</c> pour ouvrir le panneau, <c>false</c> pour le fermer</param>
    private void OuvreInfoTeleportationPanel(bool onOuvre)
    {
        infoTeleportationpanel.SetActive(onOuvre);
    }

    /// <summary>
    /// qppelée par le bouton pour commencer la partie
    /// <list type="bullet">
    ///   <item><description>si le joueur n'a pas écrit son nom on affiche un message d'erreur</description></item>
    ///   <item><description>sinon on lance l'événement <see cref="DemarreJeu"/> on garde le nom on cache le panneau de bienvenue
    ///   et on prépare le message de victoire avec le nom du joueur</description></item>
    /// </list>
    /// </summary>
    public void CommencerJeu()
    {
        if (inputNom.text == "")
        {
            messageError.text = "il manque le nom du joueur";
        }
        else
        {
            DemarreJeu?.Invoke();
            joueurNom = inputNom.text;
            bienvenuPanel.SetActive(false);
            MessageDeVictoire.text = $"Félicitations {joueurNom} Vous avez surmonté tous les obstacles";
        }
    }

}
