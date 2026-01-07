using UnityEngine;

public class BreakableCar : MonoBehaviour
{
    public int rows = 3;
    public int cols = 3;
    public float explosionForce = 40f;

    private ParticleSystem roundFire;

    private void Awake()
    {

        roundFire = GetComponentInChildren<ParticleSystem>();
        if (roundFire != null)
        {
            roundFire.gameObject.SetActive(false);
        }
    }

    private void Update()
    {

        if (roundFire != null && roundFire.gameObject.activeSelf)
        {
            ExplodeCar();
            roundFire.gameObject.SetActive(false);
        }
    }

    public void ExplodeCar()
    {
        if (roundFire != null)
        {
            roundFire.gameObject.SetActive(true);
            roundFire.Play();
        }
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        Texture2D tex = sr.sprite.texture;
        Rect spriteRect = sr.sprite.rect;
        float pieceWidth = spriteRect.width / cols;
        float pieceHeight = spriteRect.height / rows;

        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Rect pieceRect = new Rect(
                    spriteRect.x + x * pieceWidth,
                    spriteRect.y + y * pieceHeight,
                    pieceWidth * 0.25f,
                    pieceHeight * 0.25f
                );

                Sprite pieceSprite = Sprite.Create(tex, pieceRect, new Vector2(0.5f, 0.5f), sr.sprite.pixelsPerUnit);

                GameObject pieceGO = new GameObject("CarPiece");
                pieceGO.transform.parent = transform;
                pieceGO.transform.position = transform.position;
                pieceGO.transform.rotation = transform.rotation;

                SpriteRenderer pieceSR = pieceGO.AddComponent<SpriteRenderer>();
                pieceSR.sprite = pieceSprite;
                pieceSR.sortingLayerID = sr.sortingLayerID;
                pieceSR.sortingOrder = sr.sortingOrder;

                Rigidbody2D rb = pieceGO.AddComponent<Rigidbody2D>();
                BoxCollider2D col = pieceGO.AddComponent<BoxCollider2D>();
                col.size = new Vector2(pieceWidth / sr.sprite.pixelsPerUnit, pieceHeight / sr.sprite.pixelsPerUnit);

                rb.AddForce(new Vector2(Random.Range(-5f, 5f), Random.Range(0.5f, 1f)) * explosionForce);
            }
        }

        Destroy(gameObject, 1f);
    }
}

