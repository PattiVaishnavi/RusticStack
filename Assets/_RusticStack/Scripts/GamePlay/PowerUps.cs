using DG.Tweening;
using UnityEngine;
using System.Collections.Generic;

public class PowerUps : MonoBehaviour
{
    public static PowerUps instance;
    [SerializeField] private GameObject leftTower;
    [SerializeField] private GameObject rightTower;

    private float leftTowerOGPosX;
    private float rightTowerOGPosX;
    private float xPos;

    private bool isTowerMoving = false;
    private Sequence towerMoveSeq;
    private bool isStraightening = false;
    public int UsageCount = 0;

    private bool isMoving = false;
    private GameObject LastObject;
    private GameMechanics gm;

    void Start()
    {
        instance = this;
        if (leftTower != null) leftTowerOGPosX = leftTower.transform.position.x;
        if (rightTower != null) rightTowerOGPosX = rightTower.transform.position.x;
    }

    private void Update()
    {
        if (isMoving)
        {
            LastObject.transform.position = Vector3.MoveTowards(LastObject.transform.position, gm.SpawnPoint.transform.position, 14f * Time.deltaTime);
            if (Vector3.Distance(LastObject.transform.position, gm.SpawnPoint.transform.position) <= 0.3f)
            {
                LastObject.transform.position = gm.SpawnPoint.transform.position;
                isMoving = false;
                gm.currentRustic = LastObject;
                gm.isCarPlaced = true;
            }
        }
    }

    public void ResetPowerUps()
    {
        isStraightening = false;
        isTowerMoving = false;
        isMoving = false;

        CancelInvoke();

        // Kill ALL tweens
        if (towerMoveSeq != null)
        {
            towerMoveSeq.Kill();
            towerMoveSeq = null;
        }

        if (leftTower != null) leftTower.transform.DOKill();
        if (rightTower != null) rightTower.transform.DOKill();

        
        if (leftTower != null)
        {
            var lp = leftTower.transform.position;
            lp.x = leftTowerOGPosX;
            leftTower.transform.position = lp;
        }

        if (rightTower != null)
        {
            var rp = rightTower.transform.position;
            rp.x = rightTowerOGPosX;
            rightTower.transform.position = rp;
        }
        if (PowerupsController.instance != null) PowerupsController.instance.resetValues();
    }

    public bool StraightTower()
    {
        if (isStraightening) return false;

        var stack = GameMechanics.Instance.stackedRustics;
        if (stack == null || stack.Count == 0) return false;

        
        isStraightening = true;

        
        foreach (var rustic in stack)
        {
            if (rustic == null) continue;

            Rigidbody2D rb = rustic.GetComponent<Rigidbody2D>();
            if (rb == null) continue;

            float angle = rustic.transform.eulerAngles.z;
            if (angle > 180f)
                angle -= 360f;

            bool isMovingNow = rb.linearVelocity.sqrMagnitude > 0.01f;

            if (Mathf.Abs(angle) > 35f && isMovingNow)
            {
                
                isStraightening = false;
                return true;
            }
        }

        
        TowerMovement();
        Invoke(nameof(AlignStackAfterDelay), 0.3f);
        Invoke(nameof(UnlockStraighten), 0.35f);
        return true;
    }

    private void UnlockStraighten()
    {
        isStraightening = false;
    }

    
    public void TowerMovement()
    {
        if (isTowerMoving) return;
        if (leftTower == null || rightTower == null) return;

        isTowerMoving = true;
        AudioManager.Instance.PlayMusic("Tower");
        leftTower.transform.DOKill();
        rightTower.transform.DOKill();

        towerMoveSeq = DOTween.Sequence();
        towerMoveSeq.Append(leftTower.transform.DOMoveX(-1.5f, 0.3f));
        towerMoveSeq.Join(rightTower.transform.DOMoveX(1.5f, 0.3f));
        towerMoveSeq.AppendInterval(0.03f);
        towerMoveSeq.Append(leftTower.transform.DOMoveX(leftTowerOGPosX, 0.3f));
        towerMoveSeq.Join(rightTower.transform.DOMoveX(rightTowerOGPosX, 0.3f));

        towerMoveSeq.OnComplete(() =>
        {
            isTowerMoving = false;
            ResetTowerPositions();
        });

        towerMoveSeq.OnKill(() =>
        {
            isTowerMoving = false;
            ResetTowerPositions();
        });

        towerMoveSeq.Play();
    }

    private void ResetTowerPositions()
    {
        if (leftTower != null)
        {
            var lp = leftTower.transform.position;
            lp.x = leftTowerOGPosX;
            leftTower.transform.position = lp;
        }

        if (rightTower != null)
        {
            var rp = rightTower.transform.position;
            rp.x = rightTowerOGPosX;
            rightTower.transform.position = rp;
        }
        AudioManager.Instance.StopMusic("Tower");
    }

  
    private void AlignStackAfterDelay()
    {
        var stack = GameMechanics.Instance.stackedRustics;
        if (stack == null) return;

        foreach (var rustic in stack)
        {
            if (rustic == null) continue;

            Rigidbody2D rb = rustic.GetComponent<Rigidbody2D>();
            if (rb == null) continue;

            
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            rustic.transform.position = new Vector3(0f, rustic.transform.position.y);
            rustic.transform.rotation = Quaternion.Euler(0f, rustic.transform.rotation.y * -180, 0f);
        }
    }

   
    public bool UndoFunction()
    {
        if (UsageCount > 0 || !GameMechanics.Instance.isCarPlaced)
        {
            return false;
        }
        int count = GameMechanics.Instance.stackedRustics.Count;
        gm = GameMechanics.Instance;
        var stack = gm.stackedRustics;
        if (stack == null || stack.Count == 0)
            return false;

        if (stack.Count == 1)
        {
            GroundCollision.Instance.resetValues();
        }

        GameObject last = stack[stack.Count - 1];

        if (last == null)
            return false;

        UsageCount++;

        xPos = GameMechanics.Instance.xPos;

        
        LastObject = last;
        //gm.isCarPlaced = false;
        isMoving = true;
        var rb = last.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            last.transform.parent = GameMechanics.Instance.SpawnPoint.transform;
        }

        var rc = last.GetComponent<RusticCollision>();
        if (rc != null)
            rc.ResetForReuse();

        stack.RemoveAt(stack.Count - 1);
        GameObject curRust = gm.currentRustic;
        gm.currentRustic = null;
        if (curRust != null)
            GameObject.Destroy(curRust);

        if (DataManager.Instance != null) DataManager.Instance.UndoScore();

        return true;
    }
}

