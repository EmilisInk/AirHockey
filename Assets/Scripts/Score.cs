using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score instance;

    private TextMeshProUGUI scoreText;
    private int player1;
    private int player2;

    private void Awake()
    {
        if(instance == null) instance = this;

        scoreText = GetComponent<TextMeshProUGUI>();
    }

    public void AddScore(int p1 = 0, int p2 = 0)
    {
        player1 += p1;
        player2 += p2;
        scoreText.text = player1 + ":" + player2;
    }
}
