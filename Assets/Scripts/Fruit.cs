using System;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    private Animator anim;
    public FruitConfigSO config;
    [HideInInspector] public new SpriteRenderer renderer;
    [HideInInspector] public Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        renderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Fruit") && GetInstanceID() < collision.gameObject.GetInstanceID())
        {
            collision.gameObject.TryGetComponent<Fruit>(out var otherFruit);
            if (config.fruitLevel == otherFruit.config.fruitLevel)
                FruitManager.Instance.MergeFruit(this, otherFruit);
        }
    }

    public void SetGlitterAnimation()
    {
        anim.SetTrigger("Glitter");
    }

#if UNITY_EDITOR
    //private void OnValidate()
    //{
    //    if (Input.GetMouseButtonDown(0))
    //    {
    //        SetGlitterAnimation();
    //    }
    //}
#endif
}
