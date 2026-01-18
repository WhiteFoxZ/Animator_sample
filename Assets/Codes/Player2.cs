using System;
using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;

using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player2 : MonoBehaviour
{
    public Vector2 inputVector;  //입력벡터
    public float speed;
    public bool isFloat = true; //부드러운 움직임 여부

    private Rigidbody2D rig2d;    //물리엔진 컴포넌트

    private SpriteRenderer spriteRenderer;  //스프라이트렌더러 컴포넌트

    Quaternion targetRotation; // 목표 회전


    private Animator animator;  //애니메이터 컴포넌트

    // public Scanner scanner; //스캐너 컴포넌트
    // public Hand[] hands;

    //케릭터 선택시 플레이어 이미지 및 ani 컨틀로러 변경
    public RuntimeAnimatorController[] animCon;



    //순서1
    void Awake()
    {
        rig2d = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        targetRotation = spriteRenderer.transform.rotation;
        // scanner = GetComponent<Scanner>();
        // hands = GetComponentsInChildren<Hand>(true);    //비활성화된 자식을 가져올때는 GetComponentsInChildren<Hand>(true);

    }

    // void OnEnable()
    // {
    //     speed *= Character.Speed;
    //     animator.runtimeAnimatorController = animCon[GameManager.instance.playerId];
    // }

    //순서2
    void OnMove(InputValue value)   //InputSystem 이벤트 함수
    {
        // if (!GameManager.instance.isLive)
        // {
        //     inputVector = Vector2.zero;
        //     return;
        // }


        Vector2 input = value.Get<Vector2>();

        if (input != null)
        {
            inputVector = input;

            // Debug.Log($"SEND_MESSAGE : {input}");

            //대각선일때는 : (0.71, -0.71) normalize 가 정상 벡터
        }
    }


    public void OnJump(InputValue value)
    {
        // if (!GameManager.instance.isLive)
        //     return;

        // if (value.isPressed) // 스페이스바가 눌렸을 때
        // {
        //     // Debug.Log("Jump Button Pressed!");
        //     // 점프 로직 구현 (Rigidbody.AddForce 등)

        //     transform.Find("Weapon0").gameObject.GetComponent<Weapon>().LevelUp(5f, 1);    //무기 데미지, 속도(관통력)

        // }
    }




    //순서3
    void FixedUpdate()  //물리적 이동처리
    {
        // if (!GameManager.instance.isLive)
        //     return;

        //1. 힘을준다
        // rig2d.AddForce(inputVector * speed);

        //2 속도
        // rig2d.velocity = inputVector * speed;

        //3. 다음 위치 계산 
        Vector2 nextVector = inputVector * (speed * Time.fixedDeltaTime);


        // this.Log(" nextVector : " + nextVector);



        rig2d.MovePosition(rig2d.position + nextVector);    //  MovePosition : 물리엔진이 위치를 이동시킨다. 현재위치+이동할위치
    }



    //순서4
    void LateUpdate()
    {
        // if (!GameManager.instance.isLive)
        //     return;

        if (animator != null)
        {
            //애니메이터 파라미터 설정 : Speed : 이동속도 run / idle 구분
            animator.SetFloat("Speed", inputVector.magnitude);  //에니메이터에 Speed 파라미터 설정 , magnitude : 벡터의 크기
        }

        this.Log(spriteRenderer.flipX + "  :  " + inputVector.ToString());

        if (inputVector.x != 0)
        {
            ResetRotation();
            spriteRenderer.flipX = inputVector.x < 0;   //왼쪽으로 이동할때는 true, 오른쪽으로 이동할때는 false

            this.transform.Rotate(0, 0, 0);
        }



        if (inputVector.y != 0)
        {
            //대각선 이동시 45도 방향만 회전
            int angleZ;
            float y = Mathf.Abs(inputVector.y);

            this.Log("  y :  " + y);


            if (y >= 0.7f && y < 0.8f)
            {
                angleZ = 45;   //45도회전
            }
            else
            {
                angleZ = 90;
            }

            //위아래 방향 키 입력시
            int flipxy = inputVector.y < 0 ? -1 : 1;
            if (flipxy < 0)
            {
                PlayerDown(angleZ);
            }
            else
            {
                PlayerUp(angleZ);
            }
        }

        // // 부드럽게 목표 회전으로 보간 (Slerp)
        // transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);


    }

    // 오른쪽 버튼 클릭 시: 90도 회전
    public void PlayerUp(int angleZ)
    {
        int flipX = spriteRenderer.flipX ? -1 : 1;

        transform.rotation = Quaternion.Euler(0, 0, angleZ * flipX);
    }

    // 아래쪽 버튼 클릭 시: -90도 회전
    public void PlayerDown(int angleZ)
    {
        angleZ = angleZ * -1;
        int flipX = spriteRenderer.flipX ? -1 : 1;
        transform.rotation = Quaternion.Euler(0, 0, angleZ * flipX);
    }

    // 왼쪽 버튼 클릭 시: 모든 회전축 0 초기화
    public void ResetRotation()
    {
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }



    //피격
    // void OnCollisionStay2D(Collision2D collision)
    // {
    //     if (!GameManager.instance.isLive)
    //         return;

    //     GameManager.instance.health -= Time.deltaTime * 10;

    //     if (GameManager.instance.health < 0)
    //     {
    //         for (int index = 0; index < transform.childCount; index++)
    //         {

    //             transform.GetChild(index).gameObject.SetActive(false);
    //         }

    //         animator.SetTrigger("Dead");
    //         GameManager.instance.GameOver();

    //     }


    // }



}
