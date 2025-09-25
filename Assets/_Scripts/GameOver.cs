using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public Rigidbody rb;
    public GameObject gameOverUI;

    public SceneFader sceneFader;
    Timer timer;

    private void Start()
    {
        timer = FindObjectOfType<Timer>();
    }

    private void Update()
    {
        if (rb.position.y < -2f)
            this._GameOver();                      
    }

    public void _GameOver()
    {
        gameOverUI.SetActive(true);
        timer.enabled = false;
        CarController.isMove = false;
        rb.isKinematic = true;
    }

    public virtual void PlayAgain()
    {
        sceneFader.FadeTo(SceneManager.GetActiveScene().name);  
    }

    public virtual void Quit()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }
}
