using System.Collections;
using UnityEngine;

public class RusticCollision : MonoBehaviour
{
    public static RusticCollision Instance;
    private bool hasLanded = false;
    public bool isActive = true;
    private BreakableCar breakableCar;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        breakableCar = GetComponent<BreakableCar>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasLanded) return;

        // NEW: Ignore collisions during reset
        if (GameMechanics.Instance.isResetting) return;
        if (collision.collider.CompareTag("Ground") && GameMechanics.Instance.stackedRustics.Count == 0)
        {
            hasLanded = true;
            GameMechanics.Instance.OnRusticLanded(gameObject);
        }
        else if (collision.collider.CompareTag("Rustic") && gameObject.tag == "Undamaged")
        {
            StartCoroutine(BlastCoroutine(gameObject));
            if (breakableCar != null)
            {
                breakableCar.ExplodeCar();
            }
            GameMechanics.Instance.GameOver(GameOverType.WrongCarPlaced);
            return;
        }
        else if (collision.collider.CompareTag("Rustic"))
        {
            hasLanded = true;
            GameMechanics.Instance.OnRusticLanded(gameObject);
        }
        if (gameObject.CompareTag("Undamaged"))
        {
            StartCoroutine(BlastCoroutine(gameObject));
        }
    }

    private void Update()
    {
        if ( isMoving())
        {
           
            GameMechanics.Instance.GameOver(GameOverType.TowerCollapse);
        }
    }
    public void ResetForReuse()
    {
        hasLanded = false;
        isActive = true;
    }

    public bool isMoving()
    {

        if (gameObject.CompareTag("Undamaged")) return false;
        Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();
        if (rb == null) return false;

        float angle = gameObject.transform.eulerAngles.z;
        if (angle > 180f)
            angle -= 360f;

        bool isMoving = rb.linearVelocity.sqrMagnitude > 0.01f;

        if (Mathf.Abs(angle) > 35f && isMoving)
        {
            return true;
        }
        return false;
    }

    IEnumerator BlastCoroutine(GameObject obj)
    {
        Transform dustEffect = obj.transform.GetChild(0);
        if (dustEffect != null)
        {


            dustEffect.gameObject.SetActive(true);
            breakableCar = GetComponent<BreakableCar>();

        }

        yield return new WaitForSeconds(1f);

        if (dustEffect != null) dustEffect.gameObject.SetActive(false);


    }
}
