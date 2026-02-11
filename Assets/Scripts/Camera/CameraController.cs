using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
	[Header("Movement and Rotation Speed")]
	[SerializeField] private float m_MoveSpeed = 10f;
	[SerializeField] private float m_RotationSpeed = 100f;

	[Header("Rotation Smoothing")]
	[SerializeField] private float m_DragSensitivity = 1f;
	[SerializeField] private float m_RotationSmoothFactor = 0.15f;
	[SerializeField] private float m_RotationInertia = 5f;

	[Header("Camera Bounds")]
	[SerializeField] private Vector3 m_MinBounds;
	[SerializeField] private Vector3 m_MaxBounds;
	[SerializeField] private float m_DefaultHeight;

	private CharacterController m_Controller;
	private Vector2 m_MovementInput;
	private bool m_IsBeingDragged = false;
	private float m_RotationVelocity = 0f;

	Vector2 m_LastDragInput = Vector2.zero;

	private void Start()
	{
		m_Controller = GetComponent<CharacterController>();
	}

	private void Update()
	{
		Quaternion yawRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
		Vector3 forward = yawRotation * Vector3.forward;
		Vector3 right = yawRotation * Vector3.right;

		Vector3 direction = (forward * m_MovementInput.y + right * m_MovementInput.x) * m_MoveSpeed * Time.deltaTime;

		Vector3 targetPosition = transform.position + direction;

		targetPosition.y = m_DefaultHeight;

		targetPosition.x = Mathf.Clamp(targetPosition.x, m_MinBounds.x, m_MaxBounds.x);
		targetPosition.z = Mathf.Clamp(targetPosition.z, m_MinBounds.z, m_MaxBounds.z);

		Vector3 allowedDelta = targetPosition - transform.position;
		m_Controller.Move(allowedDelta);

		if (Mathf.Abs(m_RotationVelocity) > 0.0001f)
		{
			float degreesThisFrame = m_RotationVelocity * m_RotationSpeed * Time.deltaTime;
			transform.Rotate(0f, degreesThisFrame, 0f, Space.World);
		}

		if (!m_IsBeingDragged)
		{
			m_RotationVelocity = Mathf.MoveTowards(m_RotationVelocity, 0f, m_RotationInertia * Time.deltaTime);
		}
	}

	public void OnMove(InputAction.CallbackContext context)
	{
		m_MovementInput = context.ReadValue<Vector2>();
	}

	public void OnBeginDrag(InputAction.CallbackContext context)
	{
		m_IsBeingDragged = true;
		m_LastDragInput = context.ReadValue<Vector2>();
	}

	public void OnStopDrag(InputAction.CallbackContext context)
	{
		m_IsBeingDragged = false;
	}

	public void OnDrag(InputAction.CallbackContext context)
	{
		Vector2 dragInput = context.ReadValue<Vector2>();

		if (m_IsBeingDragged)
		{
			Vector2 mouseDelta = m_LastDragInput - dragInput;
			m_LastDragInput = dragInput;
			float targetVelocity = mouseDelta.x * m_DragSensitivity;
			m_RotationVelocity = Mathf.Lerp(m_RotationVelocity, targetVelocity, m_RotationSmoothFactor * Time.deltaTime);
			Debug.Log($"Mouse delta = {mouseDelta} | Last drag input = {m_LastDragInput} | drag input = {dragInput} | Rotation velocity = {m_RotationVelocity}");
		}
	}
}
