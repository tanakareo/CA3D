using UnityEngine;

public class FlyNavigationCamera : MonoBehaviour
{
	[SerializeField] private float m_Acceleration = 50.0f;
	[SerializeField] private float m_AccSprintMultiplier = 4.0f;
	[SerializeField] private float m_LookSensitivity = 1.0f;
	[SerializeField] private float m_DampingCoefficient = 5.0f;

	private Vector3 m_Velocity;

	static bool Focused
    {
		get => Cursor.lockState == CursorLockMode.Locked;
		set {
			Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
			Cursor.visible = value == false;
		}
	}

	void Update()
    {
		if(Focused == false && Input.GetMouseButton(1)) Focused = true;
        else if(Focused && Input.GetMouseButton(1) == false) Focused = false;

        if(Focused)
        {
            UpdateInput();
        }

		// Physics
		m_Velocity = Vector3.Lerp( m_Velocity, Vector3.zero, m_DampingCoefficient * Time.deltaTime );
		transform.position += m_Velocity * Time.deltaTime;
	}

	void UpdateInput()
    {
		// Position
		m_Velocity += GetAccelerationVector() * Time.deltaTime;

		// Rotation
		Vector2 mouseDelta = m_LookSensitivity * new Vector2( Input.GetAxis( "Mouse X" ), -Input.GetAxis( "Mouse Y" ) );
		Quaternion rotation = transform.rotation;
		Quaternion horiz = Quaternion.AngleAxis( mouseDelta.x, Vector3.up );
		Quaternion vert = Quaternion.AngleAxis( mouseDelta.y, Vector3.right );
		transform.rotation = horiz * rotation * vert;
	}

	Vector3 GetAccelerationVector()
    {
		Vector3 moveInput = default;

		void AddMovement( KeyCode key, Vector3 dir ) {
			if( Input.GetKey( key ) )
				moveInput += dir;
		}

		AddMovement( KeyCode.W, Vector3.forward );
		AddMovement( KeyCode.S, Vector3.back );
		AddMovement( KeyCode.D, Vector3.right );
		AddMovement( KeyCode.A, Vector3.left );
		AddMovement( KeyCode.E, Vector3.up );
		AddMovement( KeyCode.Q, Vector3.down );
		Vector3 direction = transform.TransformVector( moveInput.normalized );

		if( Input.GetKey( KeyCode.LeftShift ) )
			return direction * ( m_Acceleration * m_AccSprintMultiplier ); // "sprinting"
		return direction * m_Acceleration; // "walking"
	}
}
