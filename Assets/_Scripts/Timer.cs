using UnityEngine.UI;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public Text txtTimeCount;
    public Text txtCountDown;
    CarController carController;

    float countUp = 0f;
    float countDown = 3f;

    // Start is called before the first frame update
    void Start()
    {
        countUp = 0f;
        countDown = 3f;

        carController = FindObjectOfType<CarController>();
        carController.enabled = false;
    }

    // Update is called once per frame
    private void Update()
    {
        this.CountDown();
        if (countDown == 0f)
        {
            this.CountUp();
            CarController.isMove = true;
            txtCountDown.enabled = false;
            carController.enabled = true;
        }
    }

    void CountDown()
    {
        countDown -= Time.deltaTime;

        countDown = Mathf.Clamp(countDown, 0f, 3f);
        txtCountDown.text = string.Format("{0:0}", countDown);
    }

    void CountUp()
    {
        countUp += Time.deltaTime;

        countUp = Mathf.Clamp(countUp, 0f, Mathf.Infinity);
        txtTimeCount.text = string.Format("{0:00.00}", countUp);
    }
}
