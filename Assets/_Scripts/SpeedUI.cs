using UnityEngine.UI;
using UnityEngine;
using System;

public class SpeedUI : MonoBehaviour
{
    public Text txtSpeed;
    public CarController carController;

    // Update is called once per frame
    private void Update()
    {
        txtSpeed.text = Math.Round(carController.speed * 4, 0).ToString();
    }
}
