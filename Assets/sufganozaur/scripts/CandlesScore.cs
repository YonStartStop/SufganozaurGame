using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic; // שורה שאומרת ליוניטי להכיר רשימות
using TMPro;

// סקריפט של ניהול הניקוד, ממשק המשתמש (UI) ומסכי הסיום
// הדלקת נרות בחנוכיה לאורך זמן, הורדת נר בפגיעה תוך עדכון התמונה שלה לתמונה המתאימה
// עדכון טקסט הניקוד על המסך
// העלאת רמת הקושי הנר החמישי
// הפעלת מסך הניצחון וההפסד

public class CandlesScore : MonoBehaviour
{
    [Header("Candles list (1 to 8 candles)")] [SerializeField]
    private List<Sprite> candles; // רשימה שמכילה את התמונות של החנוכייה
    [Header("UI Panels")]
    [SerializeField] private GameObject winPanel; // משתנה מסוג GameObject שמכיל את מסך הניצחון
    [SerializeField] private GameObject gameOverPanel; // משתנה מסוג GameObject שמכיל את מסך ההפסד
    private Image currentImage; // משתנה של התמונה הנוכחית
    private int candlesCounter = 1; // משתנה שסופר את המספר של התמונה ולפיו מציגים את התמונה המתאימה
    private float timer = 10f; // משתנה טיימר של החלפה לתמונה הבאה (10 שניות)
    private bool isGameEnded = false; // משתנה בולאני ששולט בהאם המשחק הסתיים
    public static gameManager gameManager; // משתנה מסוג gameManager שמכיל את מנהל המשחק
    [SerializeField] private bgMove bgMove; // משתנה שמכיל את התסריט של bgMove
    [SerializeField] private TextMeshProUGUI currentScore;

    void Start()
    {
        currentImage = GetComponent<Image>(); // השוואת המשתנה לרכיב Image
        winPanel.SetActive(false); // כיבוי מסך הניצחון
        gameOverPanel.SetActive(false); // כיבוי מסך ההפסד
        UpdateSprites(); // קריאה לפונקציה UpdateSprites
    }

    void Update()
    {
        if (isGameEnded) return; // אם המשחק הסתיים - לעצור את הקוד
        timer -= Time.deltaTime; // המשתנה של הטיימר מפחית את הזמן מהזמן המקורי שהוגדר (10 שניות) מהזמן הנוכחי

        if (timer <= 0f) // אם הטיימר הגיע ל-0 או קטן מ-0
        {
            AddCandle(); // קריאה לפונקציה AddCandle
            timer = 10f; // איפוס הטיימר חזרה ל-10 שניות
        }
    }

    public void AddCandle() 
    {
        if (isGameEnded) return; // אם המשחק הסתיים - לעצור את הקוד

        candlesCounter++; // העלאת משתנה הספירה ב-1
        UpdateSprites(); // קריאה לפונקציה UpdateSprites

        if (candlesCounter >= 8) // אם משתנה הספירה הגיע ל-8 או גדול מ-8
        {
            currentScore.gameObject.SetActive(false); // כיבוי טקסט הניקוד
            isGameEnded = true; // הפעלת משתנה סיום המשחק
            winPanel.SetActive(true); // הפעלת מסך הניצחון
            Time.timeScale = 0f; // עצירת המשחק
        }
    }

    public void RemoveCandle() // פוקנציית הסרת נר (עובדת כאשר השחקן נתקע באובייקט)
    {
        if (isGameEnded) return; // אם המשחק הסתיים - לעצור את הקוד
        candlesCounter--;// הורדת משתנה הספירה ב-1 
        if (candlesCounter <= 0) // אם משתנה הספירה שווה או קטן מ-0
        {
            currentScore.gameObject.SetActive(false); // כיבוי טקסט הניקוד
            candlesCounter = 0; 
            isGameEnded = true; // הפעלת משתנה סיום המשחק
            gameOverPanel.SetActive(true); // הפעלת מסך ההפסד
            Time.timeScale = 0f; // עצירת המשחק
            return; // עצירת הקוד
        }

        UpdateSprites(); // קריאה לפונקציה UpdateSprites
    }

    private void UpdateSprites() // פונקציית עדכון תמונת חנוכיה
    {
        currentImage.sprite = candles[candlesCounter - 1]; // השוואת התמונה של המשתנה של התמונה הנוכחית לתמונה ברשימה במיקום של משתנה הספירה
        currentScore.text = "כמה נרות נדלקו: " + candlesCounter.ToString(); // הצגת טקסט הניקוד לפי משתנה הספירה
        if (candlesCounter == 5) // אם משתנה הספירה שווה ל-5
        {
            bgMove.speed = 8; // העלאת משתנה המהירות של הרקע ל-8
            gameManager.spawnInterval = 2; // שינוי משתנה מרווח הזמן של הופעת האויבים ל-2
        }
    }
}
