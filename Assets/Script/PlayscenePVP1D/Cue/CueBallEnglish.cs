using UnityEngine;

public class CueBallEnglish : MonoBehaviour
{
    [Header("Settings")]
    public float ballRadius = 0.0285f;
    public float sensitivity = 0.5f;

    [Header("Current State")]
    public Vector2 spinValues = Vector2.zero; // x: Side spin, y: Top/Bottom spin

    // Dùng cho Chuột (Cộng dồn Delta)
    public void UpdateEnglish(float mouseX, float mouseY)
    {
        spinValues.x += mouseX * sensitivity;
        spinValues.y += mouseY * sensitivity;
        LimitSpin();
    }

    // Dùng cho Joystick (Gán giá trị tuyệt đối)
    public void SetEnglishExplicit(Vector2 input)
    {
        spinValues = input;
        LimitSpin();
    }

    private void LimitSpin()
    {
        if (spinValues.magnitude > 1f) spinValues = spinValues.normalized;
    }

    public void ResetEnglish() { spinValues = Vector2.zero; }

    public Vector3 GetHitOffset(Transform pivot)
    {
        // Trả về vị trí lệch dựa trên hệ trục LOCAL của cây cơ (Phải và Lên)
        return (pivot.right * spinValues.x * ballRadius) + (pivot.up * spinValues.y * ballRadius);
    }

    //[Header("Settings")]

    //[Header("Current State")]

    //public void UpdateEnglish(float mouseX, float mouseY)



    //[Header("Settings")]

    //[Header("Current State (Read Only)")]

    //public void UpdateEnglish(float mouseX, float mouseY)



    //public void ResetEnglish()

    //private void OnDrawGizmos()




    //    if (Application.isPlaying)

    //            ballTransform.position


    //    [Header("Settings")]


    //    [Header("Current State (Read Only)")]

    //    public void UpdateEnglish(float mouseX, float mouseY)



    //    private void OnDrawGizmos()





}
