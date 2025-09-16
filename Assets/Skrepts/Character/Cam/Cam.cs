using UnityEngine;
using static UnityEngine.GraphicsBuffer;


public class Cam : MonoBehaviour
{
    public Transform trPers;
    private Transform trCam;
    private Vector3 offset;
    private float mouseX;
    private float mouseY;
    public float sensitivity = 40;
    public float angle = 40;
    public float angleMin = -70;
    public float angleMax = 70;
    private Vector3 axis;
    private float currentZoomMouse;
    public float minZoom = 1;
    public float maxZoom = 25;
    public float speedZoom = 5;


    private void Awake()
    {
        trCam = GetComponent<Transform>();
    }
    void Start()
    {
        offset = trCam.position - trPers.position;
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void Update()
    {
         axis = InputAxis();
        Zoom();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Follow();
        Rotating(axis);

    }
    private Vector3 InputAxis()
    {
        mouseX += Input.GetAxis("Mouse X") * sensitivity;
        mouseY -= Input.GetAxis("Mouse Y") * sensitivity;
        mouseY = Mathf.Clamp(mouseY, angleMin, angleMax);
        return new Vector3(mouseX, mouseY, 0);

    }
    private void Rotating(Vector3 axis)
    {

        Quaternion newRot = Quaternion.Euler(axis.y, axis.x, 0);
        trCam.rotation = Quaternion.Slerp(trCam.rotation, newRot, Time.smoothDeltaTime * angle);
    }
    private void Follow()
    {
        Vector3 newPosition = trCam.localRotation * offset + trPers.position;
        trCam.position = Vector3.Lerp(trCam.position, newPosition, Time.deltaTime * angle);

    }
    private void Zoom()
    {
        currentZoomMouse -= Input.GetAxis("Mouse ScrollWheel") * speedZoom; // -1,0,1
        currentZoomMouse = Mathf.Clamp(currentZoomMouse, minZoom, maxZoom);

        transform.position = trPers.position - transform.forward * currentZoomMouse;
    }
    
}
