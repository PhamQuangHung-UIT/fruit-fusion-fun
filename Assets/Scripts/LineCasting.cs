using UnityEngine;

public class LineCasting : MonoBehaviour
{
    private SpriteRenderer _renderer;

    [HideInInspector] public Fruit currentFruit;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        transform.position = FruitManager.Instance.originPos;
    }

    private void Update()
    {
        if (currentFruit == null)
        {
            transform.position = FruitManager.Instance.originPos;
            return;
        }

        transform.position = currentFruit.transform.position;

        var hit = Physics2D.Raycast(transform.position, Vector3.down, 30f);
        if (hit.collider != null)
        {
            _renderer.size = new(hit.distance, _renderer.size.y);
        }
        else
        {
            _renderer.size = new(30f, 0.1f);
            Debug.Log("No hit");
        }
    }
}