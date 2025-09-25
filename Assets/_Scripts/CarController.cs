using UnityEngine;
using System.Collections;

public class CarController : MonoBehaviour
{
    public Rigidbody rb;
    public float speed = 0f;
    public float maxSpeed = 20f;

    int currentAngle = 0;

    public static bool isMove = false;

    private void Start()
    {
        transform.rotation = Quaternion.identity;
        currentAngle = 0;
        speed = 0f;
        isMove = false;
    }

    private void Update()
    {
        if (isMove)
            this.MoveForward();
        
        this.Contronllers();
    }  

    void Contronllers()
    {
        if (Input.GetKeyDown("w"))
        {
           StartCoroutine(OnPressedButton_w());
        }

        if (Input.GetKeyDown("s"))
        {
            StartCoroutine(OnPressedButton_s());
        }

        if (Input.GetKeyDown("d"))
        {
            StartCoroutine(OnPressedButton_d(currentAngle));          
        }

        if (Input.GetKeyDown("a"))
        {
            StartCoroutine(OnPressedButton_a(currentAngle));         
        }
    }

    public void MoveForward()
    {
        Vector3 forward = new Vector3(transform.forward.x, transform.forward.y, transform.forward.z);
        rb.MovePosition(rb.position + forward * speed * Time.deltaTime);
    }

    IEnumerator OnPressedButton_d(int angle)
    {
        for(int i = 0; i <= 360; i = i + 2)
        {
            rb.rotation = Quaternion.Euler(0, i + angle, 0);
            yield return new WaitForSeconds(0.01f);

            if (Input.GetKeyUp("d"))
            {
                currentAngle = angle + i;
                yield break;
            }              
        }      
    }

    IEnumerator OnPressedButton_a(int angle)
    {
        for (int i = 0; i <= 360; i = i + 2)
        {
            rb.rotation = Quaternion.Euler(0, -i + angle, 0);
            yield return new WaitForSeconds(0.01f);

            if (Input.GetKeyUp("a"))
            {
                currentAngle = angle - i;
                yield break;
            }              
        }
    }

    IEnumerator OnPressedButton_s()
    {
        while(speed >= 0.25f)
        {
            speed = speed - 0.25f;
            yield return new WaitForSeconds(0.01f);

            if (Input.GetKeyUp("s"))
                yield break;
        }

        yield break;
    }

    IEnumerator OnPressedButton_w()
    {
        while(speed < this.maxSpeed)
        {
            speed = speed + 0.25f;
            yield return new WaitForSeconds(0.01f);

            if (Input.GetKeyUp("w"))
                yield break;
        }

        yield break;
    }

    
}
