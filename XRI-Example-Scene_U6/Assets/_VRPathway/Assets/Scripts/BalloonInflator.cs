
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BalloonInflator : XRGrabInteractable
{
    [Header("Balloon Data")]
    public Transform attachPoint;
    public Balloon balloonPrefab;

    [Header("Trigger Animation")]
    [Tooltip("The trigger mesh that moves when the controller trigger is pressed (InflatorTrigger).")]
    public Transform triggerTransform;
    [Tooltip("Empty GameObject placed at the hinge end of the trigger. The trigger rotates around this point.")]
    public Transform triggerPivot;
    [Tooltip("Axis of the hinge, in the inflator's local space. X = side-to-side hinge.")]
    public Vector3 triggerRotationAxis = Vector3.right;
    [Tooltip("How many degrees the trigger rotates when fully pressed. Flip the sign to reverse direction.")]
    public float triggerPressedAngle = +20f;

    private Vector3 m_TriggerRestPosition;
    private Quaternion m_TriggerRestRotation;
    private Vector3 m_PivotLocalPoint;
    private Balloon m_BalloonInstance;
    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInputInteractor m_Controller;

    protected override void Awake()
    {
        base.Awake();
        if (triggerTransform != null)
        {
            m_TriggerRestPosition = triggerTransform.localPosition;
            m_TriggerRestRotation = triggerTransform.localRotation;

            // Hinge point in the trigger's parent space; falls back to the trigger's own pivot
            m_PivotLocalPoint = triggerPivot != null && triggerTransform.parent != null
                ? triggerTransform.parent.InverseTransformPoint(triggerPivot.position)
                : m_TriggerRestPosition;
        }
    }

    // Rotates the trigger around the hinge point. pressAmount is 0 (released) to 1 (fully pressed).
    private void SetTriggerPress(float pressAmount)
    {
        if (triggerTransform == null)
            return;

        Quaternion hingeRotation = Quaternion.AngleAxis(triggerPressedAngle * pressAmount, triggerRotationAxis.normalized);
        triggerTransform.localRotation = hingeRotation * m_TriggerRestRotation;
        triggerTransform.localPosition = m_PivotLocalPoint + hingeRotation * (m_TriggerRestPosition - m_PivotLocalPoint);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        // Spawn the balloon
        m_BalloonInstance = Instantiate(balloonPrefab, attachPoint);
        // Save the grabbing interactor
        m_Controller = args.interactorObject as UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInputInteractor;
        m_Controller.SendHapticImpulse(1f, 0.5f); 
        Debug.Log(m_Controller);
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);
        if (updatePhase != XRInteractionUpdateOrder.UpdatePhase.Dynamic)
            return;

        if (isSelected && m_Controller != null)
        {
            float pressAmount = m_Controller.activateInput.ReadValue();

            if (m_BalloonInstance != null)
                m_BalloonInstance.transform.localScale = Vector3.one * Mathf.Lerp(1.0f, 4.0f, pressAmount);

            // Rotate the trigger mesh around its hinge with the same 0..1 trigger value
            SetTriggerPress(pressAmount);
        }
    }
    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        Debug.Log("Inflator Released");

        // Return the trigger to its resting pose
        SetTriggerPress(0f);
        m_Controller = null;

        if (m_BalloonInstance != null)
        {
            Destroy(m_BalloonInstance.gameObject);
            m_BalloonInstance = null;
            Debug.Log("Balloon Destroyed");
        }
    }
}
