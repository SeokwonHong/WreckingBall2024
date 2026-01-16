using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class excavator : MonoBehaviour
{
    public GameObject refToExcavator_up;
    public GameObject refToExcavator;

    public Camera Camera2;
    public Camera Camera;
    public Rigidbody crane;
    float speed = 0.05f;
    float rotation;
    bool CameraIn1;

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;
        CameraIn1 = true;
        Camera.enabled = true;
        Camera2.enabled = false;  // 초기 상태에서 Camera2 비활성화
    }

    float xInput;
    // Update is called once per frame
    void Update()
    {
        // 이동 및 회전 관련 코드
        if (Input.GetKey(KeyCode.W))
        {
            refToExcavator.transform.position += new Vector3(speed, 0, 0);
        }
        if (Input.GetKey(KeyCode.S))
        {
            refToExcavator.transform.position += new Vector3(-speed/2, 0, 0);
        }
        if (Input.GetKey(KeyCode.A))
        {
            refToExcavator.transform.position += new Vector3(0, 0, speed);
        }
        if (Input.GetKey(KeyCode.D))
        {
            refToExcavator.transform.position += new Vector3(0, 0, -speed);
        }
        if (Input.GetKey(KeyCode.Q))
        {
            rotation -= 1.5f;
            refToExcavator_up.transform.rotation = Quaternion.Euler(0, rotation, 0);
        }
        if (Input.GetKey(KeyCode.E))
        {
            rotation += 1.5f;
            refToExcavator_up.transform.rotation = Quaternion.Euler(0, rotation, 0);
        }

        // 카메라 전환 코드
        if (Input.GetKeyDown(KeyCode.V))
        {
            CameraIn1 = !CameraIn1;  // V 키가 눌리면 CameraIn1을 반전시킴

            if (CameraIn1)
            {
                Camera.enabled = true;
                Camera2.enabled = false;
            }
            else
            {
                Camera.enabled = false;
                Camera2.enabled = true;
            }
        }
    }
}
