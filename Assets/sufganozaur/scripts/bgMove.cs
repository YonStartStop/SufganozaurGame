using UnityEngine;

// סקריפט שאחראי על התנועה האינסופית של הרקע
// כל פעם שתמונה יוצאת מהמסך, היא מוקפצת חזרה לצד ימין על מנת יצירת לופ חלק

public class bgMove : MonoBehaviour
{
    public float speed = 6f; // משתנה של המהירות
    [SerializeField] private Transform secondBg; // חיבור ב-Inspector לתמונת הרקע השניה
    private float startX; // משתנה ששומר את מיקום ההתחלה בציר ה-X
    private float width; // משתנה ששומר את הרוחב של תמונת הרקע

    void Start()
    {
        startX = transform.position.x; // שומר את נקודת ההתחלה של הרקע הראשון בציר ה-X
        width = GetComponent<SpriteRenderer>().bounds.size.x; // שומר את הרוחב של התמונה מתוך רכיב ה-SpriteRenderer
        secondBg.position = new Vector3(startX + width, transform.position.y, transform.position.z);// ממקם את הרקע השני צמוד מימין לרקע הראשון באותו גובה ועומק 
    }

    void Update()
    {
        float moveStep = speed * Time.deltaTime; // משתנה שמחשב כמה מרחק צריך לזוז בפריים הנוכחי
        transform.Translate(Vector2.left * moveStep); // מזיז את הרקע הראשון שמאלה לפי המרחק שחושב
        secondBg.Translate(Vector2.left * moveStep); // מזיז את הרקע השני באותה מהירות

        if (transform.position.x <= startX - width) // תנאי האם הרקע הראשון זז שמאלה מרחק של רוחב שלם (כלומר יצא מהמסך)
        {
            // מקפיץ את הרקע הראשון אל מאחורי הרקע השני (צמוד אליו)
            transform.position = new Vector3(secondBg.position.x + width, transform.position.y, transform.position.z);
        }

        if (secondBg.position.x <= startX - width) // תנאי האם הרקע השני זז שמאלה מרחק של רוחב שלם (כלומר יצא מהמסך)
        {
            // מקפיץ את הרקע השני אל מאחורי הרקע הראשון (צמוד אליו)
            secondBg.position = new Vector3(transform.position.x + width, secondBg.position.y, secondBg.position.z);
        }
    }
}