using UnityEngine;
using UnityEngine.UI;

public class CompleteLevel : MonoBehaviour
{
    public GameObject levelCompleteUI;
    public Text txtTime;

    Timer timer;

    private void Start()
    {
        timer = FindObjectOfType<Timer>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (RoundUI.roundCount == 3)
            Invoke("GameWon", 0.5f);      
    }

    void GameWon()
    {      
        levelCompleteUI.SetActive(true);
        timer.enabled = false;
        this.txtTime.text = timer.txtTimeCount.text.ToString();
        CarController.isMove = false;
    }

}
