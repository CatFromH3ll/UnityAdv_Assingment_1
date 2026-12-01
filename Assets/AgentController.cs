using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

[System.Serializable]
public struct AreaCost
{
    public string areaName;
    public float cost;
}

public class AgentController : MonoBehaviour
{
    [Header("Agent")]
    [SerializeField] private NavMeshAgent agent;
    
    [Header("Navigation")]
    [SerializeField] private Transform targetPoint;
    [SerializeField] private bool startOnPlay = true;

    [Header("Custom Area Costs")]
    [SerializeField] private List<AreaCost> customAreas = new List<AreaCost>();

    [Header("UI")]
    [SerializeField] private TMP_Text destinationReachedText;
    [SerializeField] private string agentDisplayName;
    
    private bool hasArrived = false;

    void Start()
    {
        ApplyAreaCosts();
        if (startOnPlay && targetPoint != null) { StartMoving(); }
    }
    void Update()
    {
        if (!hasArrived && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f) { OnReachedDestination(); }
        }
    }
    
    private void ApplyAreaCosts()
    {
        foreach (AreaCost area in customAreas)
        {
            int areaIndex = NavMesh.GetAreaFromName(area.areaName);
            
            if (areaIndex != -1) { agent.SetAreaCost(areaIndex, area.cost); }
            else { Debug.LogWarning($"Area '{area.areaName}' not found! Check Navigation -> Areas."); }
        }
    }
    
    public void StartMoving()
    {
        hasArrived = false;
        agent.SetDestination(targetPoint.position);
    }
    
    private void OnReachedDestination()
    {
        hasArrived = true;
        if (destinationReachedText != null)
        {
            destinationReachedText.text = $"{agentDisplayName} has reached it's destination!";
            destinationReachedText.gameObject.SetActive(true);
            Debug.Log($"{agentDisplayName} has reached it's destination!");
        }
    }
}
