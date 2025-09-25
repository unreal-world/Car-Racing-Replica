using UnityEngine.UI;
using UnityEngine;

public class RoundUI : MonoBehaviour
{
    public Text txtCount;

    public static int roundCount = 0;

    private void Start()
    {
        roundCount = 0;
    }

    private void Update()
    {
        if (roundCount >= 3)
            return;
        txtCount.text = roundCount.ToString() + "/2";
    }

}
