
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using TMPro;

public class Scanner : XRGrabInteractable
{
    [Header("Scanner Data")]
    public Animator animator;
    public LineRenderer laserRenderer;
    public TextMeshProUGUI targetName; 
    public TextMeshProUGUI targetPosition;

    private void ScannerActivated (bool isActivated)
    {
        laserRenderer.gameObject.SetActive(isActivated);
        targetName.gameObject.SetActive(isActivated);
        targetPosition.gameObject.SetActive(isActivated);
    }

    // Disable laser when application starts
    protected override void Awake()
    {
        base.Awake();

        ScannerActivated(false);
    }

    // Open scanner screen when grabbed
    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        animator.SetBool("Opened", true);
    }

    // Close scanner screen when released
    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        animator.SetBool("Opened", false);
    }

    // Turn laser ON when trigger is pressed
    protected override void OnActivated(ActivateEventArgs args)
    {
        base.OnActivated(args);

        ScannerActivated(true);

        
    }

    // Turn laser OFF when trigger is released
    protected override void OnDeactivated(DeactivateEventArgs args)
    {
        base.OnDeactivated(args);

        ScannerActivated(false);
    }

    private void ScanForObjects() 
    {
        RaycastHit hit;

        Vector3 worldHit = laserRenderer.transform.position + laserRenderer.transform.forward * 1000.0f;

        if (Physics.Raycast(laserRenderer.transform.position, laserRenderer.transform.forward, out hit))
        {
            worldHit = hit.point;
            targetName.SetText(hit.collider.name);
            targetPosition.SetText(hit.collider.transform.position.ToString());
        }

        laserRenderer.SetPosition(1, laserRenderer.transform.InverseTransformPoint(worldHit));
        
    }
    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);
        if (laserRenderer.gameObject.activeSelf) 
        ScanForObjects();
    }
}
