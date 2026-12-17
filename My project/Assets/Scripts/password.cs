using UnityEngine;
using UnityEngine.Events;
using TMPro; // TextMeshPro를 안 쓰고 기본 Text라면 이 줄을 지우고 아래 타입을 Text로 바꾸세요.

public class PasswordPuzzle : MonoBehaviour
{
    public string answer = "1234";      // 정답 비밀번호 (인스펙터에서 수정)
    private string currentInput = "";   // 현재 입력한 숫자

    public TextMeshProUGUI displayText; // 화면에 입력된 숫자를 보여줄 UI (선택 사항)
    public UnityEvent onCorrect;        // 정답일 때 실행 (문 열림, 보상 등)
    public UnityEvent onWrong;          // 틀렸을 때 실행

    // 숫자 버튼(0~9)에 연결할 함수
    public void AddNumber(string num)
    {
        if (currentInput.Length >= answer.Length) return; // 자릿수 초과 방지

        currentInput += num;
        UpdateDisplay();
    }

    // 확인(Enter) 버튼에 연결할 함수
    public void CheckPassword()
    {
        if (currentInput == answer)
        {
            onCorrect.Invoke();
        }
        else
        {
            onWrong.Invoke();
            ClearInput(); // 틀리면 입력창 초기화
        }
    }

    // 지우기(Clear) 버튼에 연결할 함수
    public void ClearInput()
    {
        currentInput = "";
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (displayText != null)
        {
            displayText.text = currentInput;
        }
    }
}