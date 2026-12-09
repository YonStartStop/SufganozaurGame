using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic; // שורה שאומרת ליוניטי להכיר רשימות

// סקריפט של מנהל המשחק
// אחראי על ניהול עולם - יצירת מכשולים במרווחי זמן קבועים עם תמונות אקראיות
// שינוי צבע הרקע לפי טיימר
// איפוס משחק

public class gameManager : MonoBehaviour
{
    [SerializeField] Transform vaseSpawnPoint; // משתנה מיקום שבו יווצרו האגרטלים
    [SerializeField] Transform soldierSpawnPoint; // משתנה מיקום שבו יווצרו החיילים
    private float spawnTimer; // משתנה טיימר שסופר אחורה עד המכשול הבא
    public float spawnInterval = 3; // מרווח הזמן בשניות שסופר עד המכשול הבא
    [SerializeField] private GameObject vasePrefab; // משתנה של הפריפאב של האגרטל
    [SerializeField] private GameObject soldierPrefab; // משתנה של הפריפאב של החיי
    [SerializeField] private List<Sprite> vaseSkins; // רשימה של כל הכדים האופציונלים
    [SerializeField] private List<Sprite> soldierSkins;  // רשימה של כל היוונים האופציונלים
    [SerializeField] private SpriteRenderer bgSprite; // משתנה של הספרייט של הרקע
    private float bgTimer = 15f; // משתנה טיימר להחלפת צבע הרקע
    
    private Color32 nightColor = new Color32(17, 17, 82, 255); // משתנה של צבע הרקע במצב לילה
    private Color32 dayColor = new Color32(255, 107, 114, 255); // משתנה של צבע הרקע במצב יום
    void Start()
    {
        CandlesScore.gameManager = this; // הכרזת מנהל המשחק של הסקרפיט CandlesScore
        spawnTimer = spawnInterval; // מאתחל את הטיימר לערך של מרווח הזמן (3 שניות)
    }
    
    void Update()
    {
        bgTimer -= Time.deltaTime; // משתנה הטיימר סופר אחורה מ-15 ושולט בצבע של הרקע
        if (bgTimer >= 7f) 
        {
            // להגדיר שני משתנים למעלה במקום לשנות פה ואז זה לא ישתנה 60 פעמים בשניה אלא רק פעם אחת
            bgSprite.color = nightColor; // החלפת הרקע לצבע לילה
        }
        else {
            bgSprite.color = dayColor; // החלפת הרקע לצבע יום
        }
        if (bgTimer <= 0f) // אם הטיימר של החלפת הרקע שווה או קטן מ-0
        {
            bgTimer = 15f; // איפוס הטיימר ל-15 שניות
        }
        spawnTimer -= Time.deltaTime; // מפחית מהטיימר את הזמן שעבר מאז הפריים הקודם
        if (spawnTimer <= 0) // תנאי האם הטיימר הגיע ל-0 או מתחת ל-0
        {
            SpawnObstacle(); // קריאה לפונקציה שיוצרת מכשול חדש
            spawnTimer = spawnInterval; // איפוס הטיימר ל-3 שניות כדי להתחיל את הספירה מחדש
        }
    }
    // פונקציה של היווצרות מכשולים
    void SpawnObstacle()
    {
        int  rand = Random.Range(0, 2); // משתנה ששומר מספר מוגרל בין 0 ל-1
        if (rand == 0) // האם המשתנה שווה ל-0
        {
            int vaseRandom = Random.Range(0, vaseSkins.Count); // הגרלת אינדקס לפי אורך הרשימה
            GameObject newVase = Instantiate(vasePrefab);  // יצירת אובייקט חדש של אגרטל
            newVase.transform.position = vaseSpawnPoint.position;  // השוואת המיקום של האגרטל למיקום של של המשתנה שכולל בו את המיקום שבו נוצרים האגרטלים
            newVase.GetComponent<SpriteRenderer>().sprite = vaseSkins[vaseRandom]; // החלפת הספרייט לתמונה שהוגרלה
        }
        else {
            int soldierRandom = Random.Range(0, soldierSkins.Count); // הגרלת אינדקס לפי אורך הרשימה
            GameObject newSoldier = Instantiate(soldierPrefab); // יצירת אובייקט חדש של חייל
            newSoldier.GetComponent<SpriteRenderer>().sprite = soldierSkins[soldierRandom]; // החלפת הספרייט לתמונה שהוגרלה
            newSoldier.transform.position = soldierSpawnPoint.position;  // השוואת המיקום של האגרטל למיקום של של המשתנה שכולל בו את המיקום שבו נוצרים החיילים
        }
    }
    public void Restart() // פונקציית איפוס משחק שמופעלת בלחיצת כפתור
    {
        Time.timeScale = 1f; // עצירת המשחק
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // טעינת הסצנה הנוכחית מההתחלה כדי לאפס את המשחק
    }
 }
