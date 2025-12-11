using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private bool showFPS = true;
    [SerializeField] private int targetFrameRate = 60;

    [Header("Statistics")]
    [SerializeField] private int enemiesKilled = 0;
    [SerializeField] private int totalShots = 0;

    private float deltaTime = 0.0f;
    private static GameManager instance;

    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<GameManager>();
            }
            return instance;
        }
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        Application.targetFrameRate = targetFrameRate;
    }

    void Update()
    {
        if (showFPS)
        {
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        }
    }

    void OnGUI()
    {
        if (!showFPS)
            return;

        int w = Screen.width, h = Screen.height;
        GUIStyle style = new GUIStyle();

        Rect rect = new Rect(10, 10, w, h * 2 / 100);
        style.alignment = TextAnchor.UpperLeft;
        style.fontSize = h * 2 / 100;
        style.normal.textColor = Color.white;

        float msec = deltaTime * 1000.0f;
        float fps = 1.0f / deltaTime;
        string text = string.Format("{0:0.0} ms ({1:0.} fps)", msec, fps);
        GUI.Label(rect, text, style);
    }

    public void AddEnemyKill()
    {
        enemiesKilled++;
        Debug.Log($"Enemies killed: {enemiesKilled}");
    }

    public void AddShot()
    {
        totalShots++;
    }

    public int GetEnemiesKilled()
    {
        return enemiesKilled;
    }

    public int GetTotalShots()
    {
        return totalShots;
    }

    public float GetAccuracy()
    {
        if (totalShots == 0)
            return 0f;
        return (float)enemiesKilled / totalShots * 100f;
    }
}
