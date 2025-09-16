using UnityEngine;

public class MoveCharacter : MonoBehaviour
{
    private Transform trPlayer;
    private Rigidbody rbPlayer;
    public float speed = 3f;
    public float jump = 4f;
    public bool isJump = false;
    private Transform camTr;
    public Vector3 axis;
    private Vector3 vertical;
    private Vector3 horizontal;
    private Vector3 newDirection;
    private void Awake()
    {
        trPlayer = GetComponent<Transform>();
        rbPlayer = GetComponent<Rigidbody>();

        camTr = FindObjectOfType<Cam>().transform;
    }
    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space) && isJump)
        {
            Jumping();
        }
    }
    private void FixedUpdate()
    {
        axis = InputAxis();
        newDirection = GetDirection();
        Moving(newDirection);
        Rotating(vertical);



    }
    private void OnCollisionEnter(Collision collision)
    {
        isJump = true;
    }
    private void OnCollisionExit(Collision collision)
    {
        isJump = false;
    }
    private void Moving(Vector3 axis)
    {
        rbPlayer.MovePosition(rbPlayer.position + axis * speed * Time.fixedDeltaTime);
    }
    private Vector3 InputAxis()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        return new Vector3(x, 0, z);

    }
    private void Jumping()
    {
        rbPlayer.AddForce(Vector3.up * jump, ForceMode.Impulse);

    }
    private void Rotating(Vector3 forward)
    {
        Quaternion rotation = Quaternion.LookRotation(forward, Vector3.up);
        Quaternion newRotation = Quaternion.Lerp(rbPlayer.rotation, rotation, Time.fixedDeltaTime * 45f);
        rbPlayer.MoveRotation(newRotation);


    }
    private Vector3 GetDirection()
    {
        vertical = Vector3.ProjectOnPlane(camTr.forward, Vector3.up).normalized;
        horizontal = Vector3.ProjectOnPlane(camTr.right, Vector3.up).normalized;
        newDirection = (axis.z * vertical) + (axis.x * horizontal).normalized;
        return newDirection;


    }

}
