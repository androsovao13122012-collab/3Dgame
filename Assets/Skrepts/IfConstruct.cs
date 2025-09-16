using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class IfConstruct : MonoBehaviour
{
    public bool isFreeCheir = true;
    public bool isMove = true;
    public GameObject cube;
    public Transform trasCube;
    public float x;
    public float y;
    public float z;
    public Vector3 newPosition;
    public Quaternion newRotation;
    void Update()
    {
        //newPosition = new Vector3(x, y, z);
        //cube.SetActive(isMove);
        Construct();
    }
    private void Construct()
    {
        if (x>=0)
        {
            Debug.Log(isFreeCheir);
        }
        else if (isMove == true)
        {
            Debug.Log(isFreeCheir + " Hi!");
        }
        else if(isFreeCheir == false)
        {

        }
        else if (x<=3)
        {
            Debug.Log("last hi");
        }

    }


}
