using UnityEngine;
[CreateAssetMenu(fileName = "UnitData", menuName = "Game/UnitData")]
public class UnitData : ScriptableObject
{
    public string unitName;
    public Sprite sprite;
    public int cost = 50;          
    public int maxHealth = 100;
    public float attackDamage = 10f;
    public float attackRate = 1f;  
    public float attackRange = 4f; 
    public GameObject projectilePrefab; 
}