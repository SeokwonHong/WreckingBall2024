using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class busStop : MonoBehaviour
{
    // 충돌할 오브젝트를 참조로 연결
    public GameObject refToBall;
    public GameObject refToCrain;
    // Rigidbody 컴포넌트를 미리 참조해둡니다.
    private Rigidbody rb;
    public static float brokenPercentage;
    private int second;
    public TextMesh refToIndicator;

    void Start()
    {
        // 현재 오브젝트에 있는 Rigidbody를 가져옴
        rb = GetComponent<Rigidbody>();

        // Rigidbody가 존재할 경우, 초기에는 비활성화해둠
        if (rb != null)
        {
            rb.isKinematic = true;
        }
        brokenPercentage = 0;
        second = 30;

        InvokeRepeating(nameof(DecreaseTime), 1.0f, 1.0f);
    }
    void DecreaseTime()
    {
        if (second > 0)
        {
            second--;
            refToIndicator.text = "Destruction Percentage: " + brokenPercentage + "%\nTime Left: " + second + " seconds";
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        // 충돌한 오브젝트가 refToBall인지 확인
        if (collision.gameObject == refToBall || collision.gameObject==refToCrain)
        {
            if (rb != null)
            {
                rb.isKinematic = false;
                brokenPercentage+=0.5f;
                refToIndicator.text = "Destruction Percentage: " + brokenPercentage + "%\r\nTime Left: " + second + " seconds";
            }
        }
        
    }

    private void Update()
    {
        if(brokenPercentage>=100)
        {
            brokenPercentage = 100;
        }
      


        if(second<=0 &&brokenPercentage<100)
        {
            refToIndicator.color = Color.red;
            refToIndicator.text = "You Lose!";
        }
        else if(second<=0 &&brokenPercentage>=100)
        {
            refToIndicator.text = "You Win";

        }

        
    }

}
