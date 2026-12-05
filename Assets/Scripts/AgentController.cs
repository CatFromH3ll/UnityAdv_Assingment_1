using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using TMPro;

[System.Serializable] public struct AreaCost { public string areaName; public float cost; }

public class AgentController : MonoBehaviour
{
    [Header("Agent")]
    [SerializeField] private NavMeshAgent agent;

    [Header("Custom Area Costs")]
    [SerializeField] private List<AreaCost> customAreas = new List<AreaCost>();

    [Header("UI")]
    [SerializeField] private TMP_Text destinationReachedText;
    [SerializeField] private string agentDisplayName;
    
    [Header("Click Navigation")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private InputActionReference moveClickAction;
    [SerializeField] private LayerMask clickableLayers = ~0; 
    
    [Header("Animation")]
    [SerializeField]  private Animator animator;
    
    private bool hasArrived = true;

    void OnEnable()
    {
        if (moveClickAction != null)
        {
            moveClickAction.action.Enable();
            moveClickAction.action.performed += OnClickPerformed;
        }
    }

    void OnDisable()
    {
        if (moveClickAction != null)
        {
            moveClickAction.action.performed -= OnClickPerformed;
            moveClickAction.action.Disable();
        }
    }

    void Start()
    {
        ApplyAreaCosts();
    }

    void Update()
    {
        if (!hasArrived && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f) { OnReachedDestination(); }
        }
    }

    private void OnClickPerformed(InputAction.CallbackContext context)
    {
        if (Mouse.current == null || mainCamera == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, clickableLayers)) { MoveToPoint(hit.point); }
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
    
    public void MoveToPoint(Vector3 destination)
    {
        hasArrived = false;
        agent.SetDestination(destination);
        animator.SetBool("Walking", true);
        animator.SetBool("Idle", false);
    }
    
    private void OnReachedDestination()
    {
        hasArrived = true;
        animator.SetBool("Walking", false);
        animator.SetBool("Idle", true);
        if (destinationReachedText != null)
        {
            destinationReachedText.text = $"{agentDisplayName} has reached its destination!";
            destinationReachedText.gameObject.SetActive(true);
            Debug.Log($"{agentDisplayName} has reached its destination!");
        }
    }
}