using UnityEngine;

public class FunctionType : MonoBehaviour
{
    //входящие параметры указываются у функции в круглых скобочках
    public int pile = 3;
    public int dille = 8;
    public int result = 0;
    public string nameciti = "";
    private void Start()
    {
     
    }




    public void Bille(int Kg,string name  )
    {
        Debug.Log("result - " + Kg + name);  
    }
    public int Sit(int number, string comment )
    {
        Debug.Log("result - " + number + comment);
        return number*9;
    }
    public int Go()
    {
        return pile;        
    }
    public string Map()
    {
        return "Russian";
    }
    public int Run()
    {
        return 12;
    }
    public string Map2()
    {
        return nameciti ;
        
    }

    

        
        

}
