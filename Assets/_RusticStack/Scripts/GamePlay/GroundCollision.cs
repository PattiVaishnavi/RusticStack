using System;
using System.Collections.Generic;
using UnityEngine;

public enum Ground_Type
{
    ON_SCREEN,
    OFF_SCREEN
}
public class GroundCollision : MonoBehaviour
{
    [SerializeField] private Ground_Type _type;
    public static GroundCollision Instance;
    private static List<GroundCollision> allGrounds = new List<GroundCollision>();
    public bool ActiveState = true;
    int counter = 0;

    private void Awake()
    {

        if (!allGrounds.Contains(this))
        {
            allGrounds.Add(this);
        }
    }

    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Update()
    {
        if (!ActiveState) return;
    }

    private void OnDestroy()
    {

        allGrounds.Remove(this);
    }

    public void resetValues()
    {

        foreach (var ground in allGrounds)
        {
            if (ground != null)
            {
                ground.counter = 0;
                Debug.Log($"GroundCollision [{ground._type}]: Counter RESET to 0");
            }
        }
        ActiveState = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Undamaged"))
        {
            GameMechanics.Instance.OnRusticLanded(collision.collider.gameObject);
            return;
        }

        if (GameMechanics.Instance != null && GameMechanics.Instance.isResetting)
        {
            Debug.Log($"GroundCollision [{_type}]: Collision IGNORED during reset");
            return;
        }

        if (_type == Ground_Type.ON_SCREEN)
        {
            if (collision.collider.CompareTag("Rustic"))
            {
                counter++;
                if (counter > 1)
                {
                    GameMechanics.Instance.stackedRustics.RemoveAt(GameMechanics.Instance.stackedRustics.Count - 1);
                    counter = 0;
                    Debug.Log($"Collided: {collision.gameObject.name}");
                    GameMechanics.Instance.GameOver(GameOverType.DroppedOutside);
                }

            }
        }
        else if (_type == Ground_Type.OFF_SCREEN)
        {
            counter = 0;
            if (GameMechanics.Instance.stackedRustics.Count > 0)
            {
                if (GameMechanics.Instance.stackedRustics[GameMechanics.Instance.stackedRustics.Count - 1].name == collision.gameObject.name)
                {
                    GameMechanics.Instance.stackedRustics.RemoveAt(GameMechanics.Instance.stackedRustics.Count - 1);
                }
            }
            Debug.Log($"Collided: {collision.gameObject.name}");
            GameMechanics.Instance.GameOver(GameOverType.DroppedOutside);

        }

    }
}