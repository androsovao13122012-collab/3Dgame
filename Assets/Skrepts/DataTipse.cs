using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataTipse : MonoBehaviour
{
    public Transform tr;
    public Material cu;
    public int rubl=4; 
    public int summ;
    public float massa=8.5f;
    public float kilo=8.5f;
    //1. Переменная - это строка кода которая нужна для того чтобы хранить в ней данные и совершать операций над переменными
//2. Типы данных - у переменной есть типы данных, нужны для обозначения какого вида данные используются в переменной. пример - int, float, string, bool.
//3. Имя переменной - нужно для идентификации, для вызова по имени и обращения.
//4. Значение - это и есть данные, которые хранятся в переменной.
//5. Модификатор доступа - это модификатор который позволяет  скрыть переменую внутри класса или сделать ее доступной для всех классов.
///Пример - private, public
//6. Оператор равенства - нужен для того чтобы присваивать новое значение в переменную.
//7. В конце каждой строки ставится точка с запятой - ;
//8. Переменные создаются внутри класса а именно внутри фигурных скобок пример - 
//bublic Class MyScript
//{
	//тут пишем новые переменные;
//}
    private void Awake()
    {
         float summ=rubl+massa+kilo;
        Debug.Log(summ);
    }
    
    private void OnEnable()
    {

    // срабатывает при каждом включении
    // игрового объекта на котором висит этот скрипт
        Debug.Log("enable");
    }
    
    private void OnDisable()
    {
    // срабатывает при каждом выключении
    // игрового объекта на котором висит этот скрипт
    // или выключении игры
        Debug.Log("disable");
    }
    
    private void OnDestroy()
    {
    // срабатывает при каждом удалении
    // игрового объекта на котором висит этот скрипт
    // или выключении игры
        Debug.Log("destroy");
    }       
    
    private void Start()
    {
        summ=rubl*rubl;
        kilo=massa+massa;   
    }

    
    private void Update()
    {
          print(kilo + " Hello " +summ);    
    }
    private void OnCollisionEnter(Collision collision)
    {
        tr.localScale = new Vector3(3, 3, 3);
        cu.color = Color.red;
    }
    private void OnCollisionStay(Collision collision)
    {
        Debug.Log("CollisionEnter");
    }
    private void OnCollisionExit(Collision collision)
    {
        tr.localScale = new Vector3(1, 1, 1);
        cu.color = Color.green;

    }

}
    
    // doing