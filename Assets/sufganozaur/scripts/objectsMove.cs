using UnityEngine;

// סקרפיט של תנועת האויבים
// אחראי על הזזת האויבים שמאלה לכיוון השחקן במהירות קבועה
// השמדת האויב לאחר שהוא יוצא מהמסך

public class objectsMove : MonoBehaviour
{
    public float speed = 6f; // משתנה של המהירות של המכשולים
    
    void Update()
    {
        transform.Translate(Vector2.left * ( speed * Time.deltaTime)); // פונקציה שמזיזה את האובייקט בכל פריים של המשחק לפי במהירות של משתנה המהירות ולכיוון שמאל בלבד
        if (transform.position.x < -12f) // אם המיקום של האובייקט בציר ה-X נמוך יותר מ-(12-)
        {
            Destroy(gameObject); // השמדת האובייקט
        }
    }
}
