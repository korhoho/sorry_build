using UnityEngine;

public class InputHandler : MonoBehaviour
{
    // 다른 스크립트에서 이 값들을 읽어감
    public Vector2 MoveInput { get; private set; }
    public Vector2 MousePosition { get; private set; }
    public bool IsFirePressed { get; private set; }
    public bool IsDashJustPressed { get; private set; }
    public bool IsReloadJustPressed { get; private set; }
    public bool IsSkillHeld { get; private set; }
    public bool IsSkillReleased { get; private set; }
    
    // 매 프레임 입력을 감지하여 변수에 저장
    void Update()
    {
        // 이동 입력
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        MoveInput = new Vector2(moveX, moveY).normalized;

        // 마우스 위치
        MousePosition = Input.mousePosition;

        // 공격 입력 (누르고 있는 동안)
        IsFirePressed = Input.GetButton("Fire1");

        // 회피, 재장전 입력 (누르는 순간)
        IsDashJustPressed = Input.GetKeyDown(KeyCode.LeftShift);
        IsReloadJustPressed = Input.GetKeyDown(KeyCode.R);
        //스킬 입력
        //현재는 마우스 우클릭 (0: 좌클릭, 2: 가운데 클릭)
        IsSkillHeld = Input.GetMouseButton(1);
        IsSkillReleased = Input.GetMouseButtonUp(1);
    }
}