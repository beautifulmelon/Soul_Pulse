using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Slider hpSlider;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public GameObject GamveOverUI;
    public GameObject VictoryUI;
    public GameObject RestartButton;

    void Start()
    {
        GamveOverUI.SetActive(false);
        VictoryUI.SetActive(false);
        RestartButton.SetActive(false);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    public void RestartGame()
    {

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        
        GamveOverUI.SetActive(false);
        VictoryUI.SetActive(false);
        RestartButton.SetActive(false);
    }
    public void GameOver()
    {
        GamveOverUI.SetActive(true);
        RestartButton.SetActive(true);
    }
    public void Victory()
    {
        VictoryUI.SetActive(true);
        RestartButton.SetActive(true);
    }
    public void SetHPBar(float hpPercent)
    {
        hpSlider.value = hpPercent;
    }
}