using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class TestFunction : MonoBehaviour
{
    public int A = 5;
    public int B = 2;
    public string text = "Hello";
    public string name = "Dima";

    public FunctionType cull;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
      B=cull.Sit(A, name);
        Debug.Log("result - " + B );



    }

}
