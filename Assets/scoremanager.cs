using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public TextMeshProUGUI label;
    public int score;

    void Awake() { Instance = this; }

    void Start() { UpdateLabel(); }

    public void Add(int amount)
    {
        score += amount;
        UpdateLabel();
    }

    void UpdateLabel()
    {
        if (label != null) label.text = "Score: " + score;
    }
}