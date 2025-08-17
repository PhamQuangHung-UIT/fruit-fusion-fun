using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class FruitManager : MonoBehaviour
{
    [Header("Common Settings")]
    public float fruitDropYpos = 3f;
    public LineCasting lineCaster;
    [Header("Fruit Level List")]
    public List<FruitConfigSO> fruitLevelList;

    public static FruitManager Instance { get; internal set; }

    private Fruit currentFruit;

    private float maxFruitLevel = 0;

    private FruitConfigSO nextFruitConfig;

    public FruitConfigSO NextFruitConfig { get => nextFruitConfig; } 

    public Vector3 originPos;

    public bool gameOver = false;

    private bool isLowHalves, isProcessing = false;

    private const int maxCount = 3;

    private int countBeforeReset = maxCount;

    private Queue<(Fruit, Fruit)> mergeFruitList = new();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else Destroy(this);

        for (int i = 0; i <  fruitLevelList.Count; i++)
        {
            fruitLevelList[i].fruitLevel = i;
        }

        nextFruitConfig = fruitLevelList[0];
        originPos = new Vector3(0, fruitDropYpos, transform.position.z);
    }

    private void Start()
    {
        StartCoroutine(InitializeNextFruit());
    }

    private void Update()
    {
        if (currentFruit == null) return;

        // Clamp the mouse position to ensure it is within the viewport
        Vector3 mousePos = Utils.MousePosition;
        Debug.Log(mousePos);

        var topElement = GameUI.Instance.GetTopMost(mousePos);

        // Set the fruit position to origin position
        if (mousePos.x < 0 || mousePos.x > Screen.width || mousePos.y < 0 || mousePos.y > Screen.height)
        {
            currentFruit.rb.MovePosition(originPos);
        }
        else if (topElement == null)
        {
            var worldMousePosition = Camera.main.ScreenToWorldPoint(mousePos);
            currentFruit.rb.MovePosition(new(worldMousePosition.x, fruitDropYpos));
        }

        Debug.Log(topElement);

        if (Input.GetMouseButtonUp(0) && topElement == null && !gameOver)
        {
            StartCoroutine(DropCurrentFruit());
        }
    }

    private IEnumerator DropCurrentFruit()
    {
        lineCaster.gameObject.SetActive(false);
        currentFruit.gameObject.layer = LayerMask.NameToLayer("Default");
        currentFruit.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
        currentFruit = null;

        yield return new WaitForSeconds(2f);

        yield return InitializeNextFruit();
    }

    private IEnumerator InitializeNextFruit()
    {
        currentFruit = Instantiate(nextFruitConfig.fruitPrefab, originPos, Quaternion.identity);
        currentFruit.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
        int nextFruitIndex = GetNextFruitIndexRandom();
        nextFruitConfig = fruitLevelList[nextFruitIndex];
        GameUI.Instance.SetNextFruitIcon(nextFruitConfig.fruitIcon);

        lineCaster.currentFruit = currentFruit;
        lineCaster.GetComponent<SpriteRenderer>().color = currentFruit.config.lineCastColor;

        yield return new WaitForFixedUpdate();

        lineCaster.gameObject.SetActive(true);
    }

    private int GetNextFruitIndexRandom()
    {
        countBeforeReset--;

        // Reset the isLowHalves flag after maxCount times
        if (countBeforeReset == 0)
        {
            countBeforeReset = maxCount;
            isLowHalves = Random.Range(0, 2) == 0;
        }

        // Increase the likelihood of getting a lower fruit level if isLowHalves is true
        if (isLowHalves)
        {
            return Random.Range(0, Mathf.RoundToInt(maxFruitLevel / 2));
        }
        else
        {
            return Random.Range(Mathf.RoundToInt(maxFruitLevel / 2), Mathf.RoundToInt(maxFruitLevel));
        }
    }

    public FruitConfigSO GetNextLevelFruit(int currentLevel)
    {
        if (currentLevel < fruitLevelList.Count - 1)
        {
            return fruitLevelList[currentLevel + 1];
        }
        else
        {
            return fruitLevelList[^1];
        }
    }

    public void MergeFruit(Fruit firstFruit, Fruit secondFruit)
    {
        mergeFruitList.Enqueue((firstFruit, secondFruit));
        if (isProcessing) return;
        StartCoroutine(ProcessMergeFruit());
    }

    private IEnumerator ProcessMergeFruit()
    {
        while (mergeFruitList.Count > 0)
        {
            var mergeFruits = mergeFruitList.Dequeue();
            yield return MergeFruitAction(mergeFruits.Item1, mergeFruits.Item2);
        }
        isProcessing = false;
    }

    private IEnumerator MergeFruitAction(Fruit firstFruit, Fruit secondFruit)
    {
        var firstFruitPos = firstFruit.transform.position;
        var secondFruitPos = secondFruit.transform.position;
        var nextFruitConfig = GetNextLevelFruit(firstFruit.config.fruitLevel);

        var fruitSpawnPos = new Vector3((firstFruitPos.x + secondFruitPos.x) / 2, (firstFruitPos.y + secondFruitPos.y) / 2, firstFruitPos.z);

        // Update the score
        GameUI.Instance.AddScore(firstFruit.config.mergeScore);

        Destroy(firstFruit.gameObject);
        Destroy(secondFruit.gameObject);

        yield return new WaitForFixedUpdate();

        var newFruit = Instantiate(nextFruitConfig.fruitPrefab, fruitSpawnPos, Quaternion.identity);
        newFruit.gameObject.layer = LayerMask.NameToLayer("Default");

        Rigidbody2D rb = newFruit.GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.None;

        if (newFruit.config.fruitLevel > maxFruitLevel)
        {
            maxFruitLevel += 0.8f;
        }

        newFruit.SetGlitterAnimation();

        yield return new WaitForSeconds(1f);
    }

    public void DestroyLowLevelFruit()
    {
        StartCoroutine(DestroyLowLevelFruitCoroutine());
    }

    IEnumerator DestroyLowLevelFruitCoroutine()
    {
        var fruitList = FindObjectsByType<Fruit>(FindObjectsSortMode.None);
        foreach (var fruit in fruitList)
        {
            if (fruit.config.fruitLevel < maxFruitLevel / 2 && (fruit.gameObject.layer ^ LayerMask.NameToLayer("Ignore Raycast")) != 0)
            {
                Destroy(fruit.gameObject);
                yield return new WaitForSeconds(0.4f);
            }
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new(-30, fruitDropYpos), new(30, fruitDropYpos));
    }
#endif
}
