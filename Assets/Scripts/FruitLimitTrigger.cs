using System.Collections.Generic;
using UnityEngine;

public class FruitLimitTrigger : MonoBehaviour
{
    private Animator anim;
    private Dictionary<GameObject, float> contactFruitTime = new();

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Fruit"))
        {
            contactFruitTime.Add(collision.gameObject, Time.time);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Fruit") && contactFruitTime.TryGetValue(collision.gameObject, out var time))
        {
            var timeInTrigger = Time.time - time;
            if (timeInTrigger > 1)
            {
                anim.SetBool("Contact", true);
            }
            if (timeInTrigger > 5)
            {
                FruitManager.Instance.gameOver = true;
                GameUI.Instance.SetGameOver();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Fruit"))
        {
            contactFruitTime.Remove(collision.gameObject);

            if (contactFruitTime.Count == 0)
            {
                anim.SetBool("Contact", false);
            }
        }
    }
}
