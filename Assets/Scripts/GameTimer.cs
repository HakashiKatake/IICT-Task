
using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float timeRemaining = 60f;
    [SerializeField] private TMP_Text timerText;

    private void Update()
    {
        if (timeRemaining <= 0) {
            return;
        } 

        timeRemaining -= Time.deltaTime;

        timerText.text = "Time: " + Mathf.CeilToInt(timeRemaining);
    }
}
