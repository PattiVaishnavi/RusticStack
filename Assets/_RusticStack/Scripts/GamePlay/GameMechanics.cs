
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.Serialization;


public enum GameOverType
{
    DroppedOutside,
    TowerCollapse,
    WrongCarPlaced,
    NotOverYet
}
public class GameMechanics : MonoBehaviour
{
    public static GameMechanics Instance;
    public GameObject SpawnPoint;
    [SerializeField] private GameObject anchorPoint;
    [SerializeField] private float forceToThrowOutCarWithWheels = 3f;
    public Rigidbody2D craneBody;
    public float respawnDelay = 0.8f;
    public float jointDistance = 1.5f;
    public float moveSpeed = 0.5f;
    public float downSpeed = 1.5f;
    public float bgDownYUnits = 0.5f;
    public float xPos;
    [SerializeField] private float stopY = -4.5f;
    private float camMoveTime = 1f;
    private float camMoveT = 0f;
    private Camera cameraObj;
    private bool hasCameraMoved = false;
    private bool isCameraMoving = false;
    private bool isMoving = false;
    public bool isCarPlaced = true;
    public bool isResetting = false;
    private int count = 0;
    private Vector3 camStartPos;
    private Vector3 camTargetPos;
    private Vector3 MagnetStartPos;
    private Vector3 CenterPos;
    private float startPoint = -0.1f;
    private float endPoint = 0.1f;
    private int DisableIndxCount = 0;
    private int Score = 0;

    public GameObject currentRustic;
    [SerializeField] private GameObject allCars;
    public List<GameObject> stackedRustics = new List<GameObject>();
    [SerializeField] private float shakeDuration = 0.5f;
    [SerializeField] private float shakeStrength = 0.1f;

    /*------------------------------------*/
    public static GameOverType lastGameOverType;
    public bool gameOverTriggered = false;
    public Renderer bgRenderer;
    private Vector3 startPosCam;
    [SerializeField] ParticleSystem celebrationEffect;
    public bool isIdle = true;



    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        cameraObj = Camera.main;
        if (cameraObj != null)
        {
            camStartPos = cameraObj.transform.position;
            SetAnchorPos(cameraObj);
        }
        MagnetStartPos = transform.position;
        AudioManager.Instance.PlayMusic("bg", true);
    }
    void Start()
    {
        if (currentRustic == null) SpawnRustic();

        Debug.Log(camStartPos);
        DisableIndxCount = 0;
        startPosCam = bgRenderer.transform.position;

    }
    void Update()
    {
        if (!isCarPlaced && !isMoving)
        {
            return;
        }
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        ;
        if (Input.GetMouseButtonDown(0))
        {
            ReleaseRustic();
            isIdle = false;
        }
        if (isMoving)
        {
            MoveDown();
        }
        if (isCameraMoving)
        {
            camMoveT += Time.deltaTime / camMoveTime;
            cameraObj.transform.position =
            Vector3.Lerp(camStartPos, camTargetPos, camMoveT);
            SetAnchorPos(cameraObj);
            if (camMoveT >= 1f)
            {
                isCameraMoving = false;
                cameraObj.transform.position = camTargetPos;
                SetAnchorPos(cameraObj);
            }
            // bgRenderer.transform.Translate(Vector2.down * downSpeed * Time.deltaTime);
        }
    }
    public void SpawnRandom(Vector3 position, Quaternion rotation)
    {
        GameObject[] prefabs = Resources.LoadAll<GameObject>("GeneratedPrefabs");


        if (prefabs.Length == 0)
        {
            Debug.LogError("No prefabs found in folder!");
            return;
        }
        GameObject selected = prefabs[UnityEngine.Random.Range(0, prefabs.Length)];
        if (DataManager.Instance.GetCurrentScore() <= 20)
        {
            while (selected.CompareTag("Undamaged"))
            {
                selected = prefabs[UnityEngine.Random.Range(0, prefabs.Length)];
            }
        }
        if (currentRustic == null)
        {
            currentRustic = Instantiate(selected, SpawnPoint.transform.position, rotation, allCars.transform);
            currentRustic.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            currentRustic.transform.parent = SpawnPoint.transform;

        }
        else
        {
            return;
        }
        currentRustic.AddComponent<RusticCollision>();
    }
    void SpawnRustic()
    {
        if (!isCarPlaced) return;

        xPos = UnityEngine.Random.Range(startPoint, endPoint);
        Vector2 spawnPos = new Vector2(xPos, craneBody.position.y - jointDistance);
        float yRotation = Random.Range(0, 2) == 0 ? 0f : 180f;
        Quaternion spawnRotation = Quaternion.Euler(0, yRotation, 0);
        SpawnRandom(spawnPos, spawnRotation);
        Rigidbody2D magnetRB = craneBody.GetComponent<Rigidbody2D>();
        magnetRB.linearVelocity = Vector3.zero;
        magnetRB.angularDamping = 0f;
        magnetRB.linearDamping = 0f;
        magnetRB.AddForce(new Vector2(currentRustic.CompareTag("Undamaged") ? forceToThrowOutCarWithWheels : xPos, 0f), ForceMode2D.Impulse);
        if (currentRustic.CompareTag("Undamaged"))
        {
            GamePlayUI.Instance.ActivateTutorial();
        }
    }

    void ReleaseRustic()
    {
        if (currentRustic == null || isMoving)
        {
            Debug.Log("is Moving is not resetted");
            return;
        };
        var rb = currentRustic.GetComponent<Rigidbody2D>();
        currentRustic.transform.parent = null;
        rb.linearVelocity = gameObject.GetComponent<Rigidbody2D>().linearVelocity;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.None;
        rb.gravityScale = 1f;
        AudioManager.Instance.PlayMusic("Drop");
        currentRustic = null;
        isCarPlaced = false;
        if (PowerUps.instance.UsageCount > 0)
        {
            PowerUps.instance.UsageCount = 0;
        }
        Rigidbody2D magnetRb = craneBody.GetComponent<Rigidbody2D>();
        magnetRb.angularDamping = 10f;
        magnetRb.linearDamping = 3f;
    }
    public void OnRusticLanded(GameObject landedBlock)
    {
        isCarPlaced = true;
        if (currentRustic == null) Invoke(nameof(SpawnRustic), 0.2f);
        SwingMovement();
        UpdateScore();
        if (landedBlock.CompareTag("Undamaged"))
        {
            Destroy(landedBlock);
            return;
        }
        AudioManager.Instance.PlayMusic("DropHit");
        StartCoroutine(DustCoroutine(landedBlock));
        this.cameraShake();
        stackedRustics.Add(landedBlock);
        count = stackedRustics.Count;
        for (int i = 0; i < count; i++)
        {
            var particularrustic = stackedRustics[i].GetComponent<Rigidbody2D>();
            if (i >= count - 2)
            {
                particularrustic.bodyType = RigidbodyType2D.Dynamic;
            }
            else
            {
                particularrustic.bodyType = RigidbodyType2D.Kinematic;
                particularrustic.linearVelocity = Vector2.zero;
                particularrustic.freezeRotation = true;
            }
        }

        if (stackedRustics.Count > 6)
        {
            var obj = stackedRustics[0];
            stackedRustics[0].GetComponent<RusticCollision>().isActive = false;
            Debug.Log("Rustic is removed ");
            stackedRustics[0].GetComponent<SpriteRenderer>().enabled = false;
            stackedRustics[0].GetComponent<Collider2D>().enabled = false;
            Destroy(obj);
            stackedRustics.RemoveAt(0);
            DisableIndxCount++;
            isMoving = true;
        }
        if (stackedRustics.Count > 4 && !hasCameraMoved)
        {
            hasCameraMoved = true;
            StartCameraMove(new Vector3(0, 1.3f, 0));
        }
    }
    public void MoveDown()
    {
        GroundCollision.Instance.ActiveState = false;
        if (stackedRustics.Count == 0) return;
        float lowestY = stackedRustics[0].transform.position.y;
        if (lowestY <= stopY)
        {
            isMoving = false;
            GroundCollision.Instance.ActiveState = true;
            return;
        }
        List<GameObject> activeObj = new List<GameObject>();
        foreach (var block in stackedRustics)
        {
            if (!block) return;
            if (block.GetComponent<Rigidbody2D>().bodyType == RigidbodyType2D.Dynamic)
            {
                block.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                block.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                block.GetComponent<Rigidbody2D>().freezeRotation = true;
                activeObj.Add(block);
            }
            if (!block.GetComponent<RusticCollision>().isMoving())
            {
                block.transform.Translate(Vector3.down * (downSpeed * Time.deltaTime));
                bgRenderer.transform.Translate(Vector2.down * (bgDownYUnits * Time.deltaTime));
            }
        }
        foreach (var block in activeObj)
        {
            block.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            block.GetComponent<Rigidbody2D>().freezeRotation = false;
        }
        activeObj.Clear();
        GroundCollision.Instance.ActiveState = true;
    }

    private void UpdateScore()
    {
        // Debug.Log("Score Updated");
        if (DataManager.Instance) DataManager.Instance.UpdateScore();
        if (DataManager.Instance.HasHighScore())ShowCelebrationEffect();
    }

    private void ShowCelebrationEffect()
    {
        if (celebrationEffect != null) {
            var celebration = Instantiate(celebrationEffect,Camera.main.transform, false);
            celebration.transform.position = Vector3.up;
            celebration.Play();
            AppStateManager.Instance.ShowOverlay("NewHighScore");
            DOTween .Sequence().AppendInterval(2f).AppendCallback(()=>
            {
                celebration.Stop();
                Destroy(celebration.gameObject);
            });
        }
    }

    public void GameOver(GameOverType type)
    {
        if (gameOverTriggered) return;

        gameOverTriggered = true;
        lastGameOverType = type;
        isCarPlaced = false;
        // GamePlayManager.Instance.TriggerGameOver();
        GamePlayManager.Instance.TriggerGameOver(type);
        Rigidbody2D magnetRB = craneBody.GetComponent<Rigidbody2D>();
        magnetRB.linearVelocity = Vector3.zero;
        magnetRB.angularDamping = 10f;
        magnetRB.bodyType = RigidbodyType2D.Kinematic;
        AudioManager.Instance.PlayMusic("Crash");
        Time.timeScale = 0;
    }

    public void ResetGameState()
    {
        isResetting = true;

        bgRenderer.transform.position = startPosCam;
        gameOverTriggered = false;
        hasCameraMoved = false;
        isCameraMoving = false;
        cameraObj.transform.position = camStartPos;
        CenterPos = cameraObj.ViewportToWorldPoint(new Vector3(0.5f, 1f, cameraObj.nearClipPlane));
        anchorPoint.transform.position = CenterPos;
        CancelInvoke();
        DataManager.Instance.ResetScore();

        foreach (GameObject rustic in stackedRustics)
        {
            Destroy(rustic);
        }
        stackedRustics.Clear();

        if (currentRustic != null)
        {
            Destroy(currentRustic);
            currentRustic = null;
        }

        var allRustics = FindObjectsByType<RusticCollision>(FindObjectsSortMode.None);
        foreach (var r in allRustics)
        {
            Destroy(r.gameObject);
        }

        for (int i = 0; i < allCars.transform.childCount; i++)
        {
            Destroy(allCars.transform.GetChild(i).gameObject);
        }
        isCarPlaced = true;
        Invoke(nameof(SpawnAfterReset), 0.15f);
        DisableIndxCount = 0;
        startPoint = -0.1f;
        endPoint = 0.1f;
        Rigidbody2D magnetRB = craneBody.GetComponent<Rigidbody2D>();
        magnetRB.linearVelocity = Vector3.zero;
        magnetRB.angularDamping = 0f;
        transform.position = MagnetStartPos;
        magnetRB.bodyType = RigidbodyType2D.Dynamic;
        isMoving = false;
    }

    private void SpawnAfterReset()
    {
        SpawnRustic();
        Invoke(nameof(ClearResettingFlag), 0.3f);
    }

    private void ClearResettingFlag()
    {
        isResetting = false;
        Debug.Log("Reset complete - collisions now active");
    }

    private void StartCameraMove(Vector3 offset)
    {
        camStartPos = cameraObj.transform.position;
        camTargetPos = camStartPos + offset;
        camMoveT = 0f;
        isCameraMoving = true;

    }

    private void SetAnchorPos(Camera cameraObj)
    {
        CenterPos = cameraObj.ViewportToWorldPoint(new Vector3(0.5f, 1f, cameraObj.nearClipPlane));
        anchorPoint.transform.position = CenterPos;
    }

    private void SwingMovement()
    {
        int score = DataManager.Instance.GetCurrentScore();
        if (score <= 5)
        {
            startPoint = -0.05f;
            endPoint = 0.05f;
        }
        else if (score > 5 && score <= 10)
        {
            startPoint = -0.15f;
            endPoint = 0.15f;
        }
        else if (score > 10 && score <= 20)
        {
            startPoint = -0.25f;
            endPoint = 0.25f;
        }
        else
        {
            startPoint = -1.35f;
            endPoint = 1.35f;
        }
    }

    private void cameraShake()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.Vibrate();
        StartCoroutine(ShakeCoroutine());
    }

    IEnumerator ShakeCoroutine()
    {
        float elapsed = 0f;

        Vector3 beforePos = cameraObj.transform.position;
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeStrength;
            float y = Random.Range(-1f, 1f) * shakeStrength;

            cameraObj.transform.localPosition = cameraObj.transform.position + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        cameraObj.transform.localPosition = beforePos;
    }

    IEnumerator DustCoroutine(GameObject obj)
    {
        Transform dustEffect = obj.transform.GetChild(0);
        if (dustEffect != null)
        {


            dustEffect.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(1f);

        if (dustEffect != null) dustEffect.gameObject.SetActive(false);


    }

    public void OnDestroy()
    {
        AudioManager.Instance.StopMusic("bg");
    }
}