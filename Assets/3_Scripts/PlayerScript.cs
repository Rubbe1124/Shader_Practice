using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] private float speed;

    [SerializeField] private float sensitivity; // 회전 민감도
    [SerializeField] private float rotationY;
    [SerializeField] private float rotationX;
    
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Y축 회전값 누적
        rotationY += mouseX * sensitivity;
        rotationX -= mouseY * sensitivity;
        
        rotationX = Mathf.Clamp(rotationX, -25f, 25f);
        

        // 오브젝트 회전 적용 (Y축만)
        transform.rotation = Quaternion.Euler(rotationX, rotationY, 0);
        
        Vector3 moveDir = Vector3.zero;

        // W : 앞으로
        if (Input.GetKey(KeyCode.W))
        {
            Vector3 forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();
            moveDir += forward;
        }

        // S : 뒤로
        if (Input.GetKey(KeyCode.S))
        {
            Vector3 backward = -transform.forward;
            backward.y = 0f;
            backward.Normalize();
            moveDir += backward;
        }

        // A : 왼쪽
        if (Input.GetKey(KeyCode.A))
        {
            Vector3 left = -transform.right;
            left.y = 0f;
            left.Normalize();
            moveDir += left;
        }

        // D : 오른쪽
        if (Input.GetKey(KeyCode.D))
        {
            Vector3 right = transform.right;
            right.y = 0f;
            right.Normalize();
            moveDir += right;
        }

        // 최종 이동 (중복 입력 시 대각선도 가능)
        if (moveDir != Vector3.zero)
        {
            moveDir.Normalize(); // 속도 일정하게 유지
            transform.Translate(moveDir * (speed * Time.deltaTime), Space.World);
        }
    }
}