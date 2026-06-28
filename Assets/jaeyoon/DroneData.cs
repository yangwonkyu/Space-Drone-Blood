using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "NewDroneData", menuName = "Drone/DroneData")]
public class DroneData : ScriptableObject
{
    public string droneName;
    public float moveSpeed = 1f;
    public int maxHp = 3;
    public float attackDelayTime = 2f;
    public Color color = Color.white;
    public int score = 10;
    public GameObject prefab;
}
