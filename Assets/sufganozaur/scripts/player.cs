using UnityEngine;
using UnityEngine.InputSystem;
// סקריפט של השחקן -
// שולט בכל הפעולות שלו - קפיצה (כולל מגע ברצפה וחיווי קולי),
// החלפות ושינוי תמונה בפסילה והתכופפות,
// זיהוי אויבים והפעלת אפקט הבהוב
// קריאות לפונקיות בתסריט אחר כדי לעדכן ניקוד


public class player : MonoBehaviour
{
    private Rigidbody2D playerRB; // משתנה שמכיל את רכיב ה-rigidbody של השחקן
    public float jumpForce = 7f; // משתנה של הקפיצה
    private bool isGrounded; // משתנה שבודק האם השחקן נוגע ברצפה (כדי למנוע קפיצה באוויר)
    private SpriteRenderer playerSprite; // משתנה שמכיל את רכיב ה-SpriteRenderer של השחקן

    [SerializeField] private Sprite Ducking; // משתנה של הספרייט כשהוא מתכופף
    [SerializeField] private Sprite Standing; // משתנה של הספרייט כשהוא עומד

    [SerializeField] PolygonCollider2D normalCollider; // קוליידר של השחקן במצב הרגיל
    [SerializeField] PolygonCollider2D duckingCollider; // קוליידר של השחקן במצב המכופף
    
    [SerializeField] private CandlesScore CandleScore;

    private float hurtTimer = 0f; // סופר כמה זמן נמשך כל הבהוב של פסילה
    private float blinkTimer = 0f; // סופר מתי לכבות/להדליק את התמונה
    
    public AudioSource audioSourceJump;// משתנה שמכיל את רכיב ה-AudioSource 
    public AudioClip jumpSound; // משתנה שמכיל את קובץ האודיו של הקפיצה
    

    void Start()
    {
        // היתחול מחדש של הספרייט בתחילת המשחק כדי שהוא יעשה render כמו שצריך
        playerSprite = GetComponent<SpriteRenderer>();
        playerSprite.sprite = Ducking;
        playerSprite.sprite = Standing;
        // בתחילת המשחק, הקוליידר של העמידה מופעל והקוליידר של הכיפוף כבוי
        normalCollider.enabled = true; 
        duckingCollider.enabled = false;
        playerSprite = GetComponent<SpriteRenderer>(); // שמירת הרכיב SpriteRenderer במשתנה 
        playerRB = GetComponent<Rigidbody2D>(); // שמירת הרכיב Rigidbody במשתנה
        
        if (audioSourceJump == null)
        {
            audioSourceJump = GetComponent<AudioSource>();
        }
    }

    // פונקציית התכופפות
    void OnDuck(InputValue value)
    {
        if (value.isPressed) // תנאי האם מקש החץ למטה לחוץ
        {
            playerSprite.sprite = Ducking; // שינוי התמונה של השחקן
            normalCollider.enabled = false; // כיבוי הקוליידר של העמידה
            duckingCollider.enabled = true; // הפעלה של הקוליידר של ההתכופפות
        }
        else
        {
            playerSprite.sprite = Standing; // שינוי התמונה של השחקן
            normalCollider.enabled = true; // הפעלת הקוליידר של העמידה
            duckingCollider.enabled = false; // כיבוי הקוליידר של ההתכופפות
        }
    }
    
    // פונקציית התנגשות באובייקט
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Floor") // תנאי האם השם של האובייקט הוא "רצפה"
        {
            isGrounded = true; // השחקן נמצא על הרצפה ולכן יכול לקפוץ
        }
    }

    private void OnTriggerEnter2D(Collider2D other) // פונקציית התנגשות באובייקט עם טריגר
    {
        if (other.gameObject.tag == "enemy") // האם הטאג של האויב שווה לו-enemy
        {
            Destroy(other.gameObject); // השמדת האוביקט שבו השחקן התנגש
            CandleScore.RemoveCandle(); // הפעלת פונקצית הסרת נר (שמורידה נר מהחנוכיה כחיווי על פסילה)
            hurtTimer = 1f; // השוואת המשתנה של משך הזמן של ההבהוב לשניה
        }
    }

    private void Update()
    {
        if (hurtTimer > 0)// בודק האם המשתנה של משך הזמן של ההבהוב יותר גדול מ-0 
        {
            hurtTimer -= Time.deltaTime; // הפחתת הזמן מהטיימר
            blinkTimer -= Time.deltaTime; // הפחתת הזמן מהטיימר של החלפת התמונה

            if (blinkTimer <= 0) // אם משתנה של החלפת התמונה או שווה ל-0
            {
                playerSprite.enabled = !playerSprite.enabled; // הפיכת מצב התמונה של השחקן - אם דלוקה, מכבה, אם מכובה - מדליק
                blinkTimer = 0.1f; // מאפס את המשתנה לעשירית שניה לקראת ההבהוב הבא
            }
        }
        else
        {
            playerSprite.enabled = true; // מוודא שמצב התמונה נשאר דלוק כשהתנאי למעלה לא מתקיים
        }
    }

    // פונקצית יציאת התנגשות מאובייקט
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Floor") // תנאי האם השם של האובייקט הוא "רצפה"
        {
            isGrounded = false; // השחקן כבר לא נמצא על הרצפה, ולכן לא יכול לקפוץ שוב
        }
    }

    // פונקציה של פעולת הקפציה
    void OnJump(InputValue value)
    {
        // תנאי שבודק האם המקש לחוץ וגם אם השחקן על הרצפה
        if (value.isPressed && isGrounded)
        {
            PlayJumpSound();
            // משנה את המהירות של השחקן- שומר על המהירות בציר ה-X ודוחף כלפי מעלה בציר ה-Y
            playerRB.linearVelocity = new Vector2(playerRB.linearVelocity.x, jumpForce);
        }
    }
    
    void PlayJumpSound() // פונקציה שמפעילה את סאונד הקפיצה
    {
        if (audioSourceJump != null && jumpSound != null) // אם משתנה רכיב ה-AudioSource והמשתנה של קובץ הסאונד של הקפיצה לא שווים ל-null
        {
            // PlayOneShot מאפשר לסאונד להתנגן בפעם אחת מבלי לקטוע צלילים קודמים
            audioSourceJump.PlayOneShot(jumpSound);
        }
    }
}