using UnityEngine;
using TMPro;
using DG.Tweening;

public class GameManager : MonoBehaviour
{
    public enum MatchMode { PlayerVsPlayer, PlayerVsAI }

    [Header("Scores")]
    public int PlayerScore;
    public int AIScore; 
    public TextMeshProUGUI PlayerScoreText;
    public TextMeshProUGUI AIScoreText;

    [Header("Config")]
    public int ScoreToWin;
    public GameObject endScreen;
    public TextMeshProUGUI endTitleText;

    [Header("Audios")]
    public AudioSource audioSource;
    public AudioClip scoreSfx;

    [Header("References")]
    public Ball ball;

    [Header("Match Mode")]
    public MatchMode matchMode = MatchMode.PlayerVsAI;

    [Tooltip("Se você usa um único GameObject com ambos os componentes (PlayerPaddle + IAPaddle), arraste-o aqui.")]
    public GameObject rightPaddle;

    [Tooltip("Se você tem 2 GameObjects separados, arraste aqui o GameObject do Player (ex: PaddlePlayer2).")]
    public GameObject rightPaddlePlayerObject;

    [Tooltip("Se você tem 2 GameObjects separados, arraste aqui o GameObject da IA (ex: PaddleIA).")]
    public GameObject rightPaddleAIObject;

    [Header("UI")]
    [Tooltip("Painel de menu inicial/seleção de modo")]
    public GameObject menuScreen;

    [Tooltip("Painel de seleção de dificuldade (Easy / Medium / Hard)")]
    public GameObject difficultyScreen;

    private bool gameEnded = false;
    private bool matchStarted = false;

    void Awake()
    {
        if (menuScreen != null)
            menuScreen.SetActive(true);

        if (difficultyScreen != null)
            difficultyScreen.SetActive(false);

        Time.timeScale = 0f;
        ApplyMatchMode();
    }

    public void SetMatchModePlayer()
    {
        matchMode = MatchMode.PlayerVsPlayer;
        ApplyMatchMode();
        StartMatch();
    }

    // Agora mostra a tela de dificuldade antes de iniciar a partida contra a IA
    public void SetMatchModeAI()
    {
        matchMode = MatchMode.PlayerVsAI;
        ApplyMatchMode();

        if (difficultyScreen != null)
        {
            if (menuScreen != null) menuScreen.SetActive(false);
            difficultyScreen.SetActive(true);
        }
        else
        {
            // fallback: se não houver tela de dificuldade configurada, inicia o jogo imediatamente
            StartMatch();
        }
    }

    void ApplyMatchMode()
    {
        // Caso o usuário tenha um único GameObject (componentes no mesmo objeto)
        if (rightPaddle != null)
        {
            var playerComp = rightPaddle.GetComponent<PlayerPaddle>();
            var aiComp = rightPaddle.GetComponent<IAPaddle>();

            if (playerComp != null)
                playerComp.enabled = (matchMode == MatchMode.PlayerVsPlayer);

            if (aiComp != null)
                aiComp.enabled = (matchMode == MatchMode.PlayerVsAI);

            return;
        }

        // Caso o usuário tenha dois GameObjects separados (Player e IA)
        if (rightPaddlePlayerObject != null || rightPaddleAIObject != null)
        {
            if (rightPaddlePlayerObject != null)
                rightPaddlePlayerObject.SetActive(matchMode == MatchMode.PlayerVsPlayer);

            if (rightPaddleAIObject != null)
                rightPaddleAIObject.SetActive(matchMode == MatchMode.PlayerVsAI);
        }
    }

    public void StartMatch()
    {
        if (matchStarted) return;
        matchStarted = true;

        if (menuScreen != null)
            menuScreen.SetActive(false);

        if (difficultyScreen != null)
            difficultyScreen.SetActive(false);

        Time.timeScale = 1f;

        PlayerScore = 0;
        AIScore = 0;
        if (PlayerScoreText != null) PlayerScoreText.text = PlayerScore.ToString();
        if (AIScoreText != null) AIScoreText.text = AIScore.ToString();
        if (endScreen != null) endScreen.SetActive(false);

        ApplyMatchMode();

        if (ball == null)
            ball = UnityEngine.Object.FindAnyObjectByType<Ball>();

        if (ball != null)
        {
            ball.ResetBall();
        }
        else { Debug.LogWarning("Ball not found in scene!"); }

        gameEnded = false;
    }

    // Métodos públicos que os botões da UI de dificuldade chamarão:
    public void SetAIDifficultyEasy()   => SetAIDifficulty(6f);   // velocidade baixa
    public void SetAIDifficultyMedium() => SetAIDifficulty(9f);   // velocidade média
    public void SetAIDifficultyHard()   => SetAIDifficulty(12f);  // velocidade alta

    // Ajusta a velocidade do componente IAPaddle e inicia o jogo
    void SetAIDifficulty(float aiSpeed)
    {
        IAPaddle ia = null;

        if (rightPaddle != null) ia = rightPaddle.GetComponent<IAPaddle>();
        if (ia == null && rightPaddleAIObject != null) ia = rightPaddleAIObject.GetComponent<IAPaddle>();
        if (ia == null && rightPaddlePlayerObject != null) ia = rightPaddlePlayerObject.GetComponent<IAPaddle>();

        if (ia != null)
        {
            ia.speed = aiSpeed;
        }
        else
        {
            Debug.LogWarning("IAPaddle not found to set difficulty. Configure rightPaddle / rightPaddleAIObject in inspector.");
        }

        if (difficultyScreen != null)
            difficultyScreen.SetActive(false);

        StartMatch();
    }

    public void PlayerPoint()
    {
        if (gameEnded) return;

        JuiceText(PlayerScoreText);

        PlayerScore++;
        PlayerScoreText.text = PlayerScore.ToString();

        if (PlayerScore >= ScoreToWin)
        {
            PlayerWin();
        }
    }

    public void AIPoint()
    {
        if (gameEnded) return;

        JuiceText(AIScoreText);

        AIScore++;
        AIScoreText.text = AIScore.ToString();

        if (AIScore >= ScoreToWin)
        {
            AIWin();
        }
    }

    void JuiceText(TextMeshProUGUI text)
    {
        if (audioSource != null && scoreSfx != null)
            audioSource.PlayOneShot(scoreSfx);

        if (text == null) return;

        text.transform.DOKill();
        text.transform.localScale = Vector3.one;
        text.transform.DOScale(1.5f, 0.5f).SetLoops(2, LoopType.Yoyo);

        text.DOColor(Color.green, 0.5f).SetLoops(2, LoopType.Yoyo);
    }

    void PlayerWin()
    {
        EndGame("Player1 Venceu!");
    }

    void AIWin()
    {
        EndGame("Player2 Venceu!");
    }

    void EndGame(string title)
    {
        gameEnded = true;

        if (endTitleText != null)
            endTitleText.text = title;

        if (endScreen != null)
        {
            RectTransform rt = endScreen.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.localScale = Vector3.one;      
                rt.anchoredPosition = Vector2.zero;
            }

            Canvas parentCanvas = endScreen.GetComponentInParent<Canvas>();
            if (parentCanvas != null)
            {
                parentCanvas.overrideSorting = true;
                parentCanvas.sortingOrder = 1000;
            }

            CanvasGroup cg = endScreen.GetComponent<CanvasGroup>();
            if (cg == null) cg = endScreen.AddComponent<CanvasGroup>();
            cg.interactable = true;
            cg.blocksRaycasts = true;

            endScreen.transform.SetAsLastSibling();

            endScreen.SetActive(true);
        }

        DOTween.KillAll();
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 0f;
        DOTween.KillAll();

        PlayerScore = 0;
        AIScore = 0;
        if (PlayerScoreText != null) PlayerScoreText.text = PlayerScore.ToString();
        if (AIScoreText != null) AIScoreText.text = AIScore.ToString();

        if (endScreen != null) endScreen.SetActive(false);

        if (menuScreen != null)
            menuScreen.SetActive(true);

        if (difficultyScreen != null)
            difficultyScreen.SetActive(false);

        if (ball == null)
            ball = UnityEngine.Object.FindAnyObjectByType<Ball>();

        if (ball != null)
        {
            // usa PauseBall para garantir que a bola não se mova enquanto o menu está aberto
            ball.PauseBall();
        }

        gameEnded = false;
        matchStarted = false;
    }

    public void OpenAIDifficultyMenu()
    {
        matchMode = MatchMode.PlayerVsAI;
        ApplyMatchMode();

        if (menuScreen != null) menuScreen.SetActive(false);
        if (difficultyScreen != null) difficultyScreen.SetActive(true);
    }
}
