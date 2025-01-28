using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Encapsulation : MonoBehaviour
{
    Car oldCar = new Car(); 
    void Start()
    {
        Debug.Log(oldCar.engineOn);
        oldCar.SwitchOn();
        Debug.Log(oldCar.engineOn);
        Debug.Log(oldCar.name);
        oldCar.name = "Rolls Royce";
        Debug.Log(oldCar.name);
    }
}
