using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatoreCherector : MonoBehaviour
{
    Animator a;
    MoveCharacter m;
    float s = 1;
    private void Awake()
    {
        a = GetComponent<Animator>();
        m = GetComponent<MoveCharacter>();
    }
    private void M()
    {
        if (m.axis.sqrMagnitude > 0)
        {
            a.SetFloat("X", m.axis.x * s, 0.2f, Time.deltaTime);
            a.SetFloat("Y", m.axis.z * s, 0.2f, Time.deltaTime);
        }
        else
        {
            a.SetFloat("X", m.axis.x * 0, 0.2f, Time.deltaTime);
            a.SetFloat("Y", m.axis.z * 0, 0.2f, Time.deltaTime);
        }

    }
    private void Update()
    {
        M();
    }
}
