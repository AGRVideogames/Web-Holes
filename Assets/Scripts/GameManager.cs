using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Donuts")]
    public DonutTrigger[] donuts;
    public DonutTrigger[] donuts2;
    public DonutTrigger[] donuts3;
    public DonutTrigger[] donuts4;
    [Header("Objeto que aparece al completar todos")]
    public GameObject rewardObject;

    public Transform spawnPosition;
    public Transform spawnPosition2;
    public Transform spawnPosition3;
    public Transform spawnPosition4;
    
    private bool level1Completed = false;  
    private bool level2Completed = false;
    private bool level3Completed = false;
    private bool level4Completed = false;
    private void Awake()
    {
        Instance = this;
        
        
        
    }

    private void Update()
    {
        
        CheckAllPassed();
        CheckAllPassedLv2();
        CheckAllPassedLv3();
        CheckAllPassedLv4();
        
    }

    public void CheckAllPassed()
    {
        if (level1Completed) return;
        foreach (var donut in donuts)
        {
            if (!donut.passed) return; 
        }
        level1Completed = true;
        Instantiate(rewardObject, spawnPosition.position, spawnPosition.rotation);
    }

    public void CheckAllPassedLv2()
    {
        if (level2Completed) return;
        foreach (var donut2 in donuts2)
        {
            if (!donut2.passed) return; 
        }
        level2Completed = true;
        Instantiate(rewardObject, spawnPosition2.position, spawnPosition2.rotation); 
    }

    public void CheckAllPassedLv3()
    {
        if (level3Completed) return;
        foreach (var donut3 in donuts3)
        {
            if (!donut3.passed) return; 
        }
        level3Completed = true;
        Instantiate(rewardObject, spawnPosition3.position, spawnPosition3.rotation); 
    }
    public void CheckAllPassedLv4()
    {
        if (level4Completed) return;
        foreach (var donut4 in donuts4)
        {
            if (!donut4.passed) return; 
        }
        level4Completed = true;
        Instantiate(rewardObject, spawnPosition4.position, spawnPosition4.rotation); 
    }
}
