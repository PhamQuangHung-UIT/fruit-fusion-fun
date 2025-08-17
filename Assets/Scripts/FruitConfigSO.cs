using UnityEngine;

[CreateAssetMenu(fileName = "FruitConfig_", menuName = "Scriptable Objects/Fruit Config", order = 0)]
public class FruitConfigSO : ScriptableObject
{
    [HideInInspector] public int fruitLevel;
    public Sprite fruitIcon;
    public Fruit fruitPrefab;
    public Color lineCastColor;
    public int mergeScore;
}