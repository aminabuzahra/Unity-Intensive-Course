using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowCar : MonoBehaviour
{
    Car yellowCar = new Car();

    void Start()
    {
        yellowCar.color = "yellow";
        Debug.Log(yellowCar.color);

        yellowCar.IdAsBanzin(50);
        Debug.Log(yellowCar.speed);
        yellowCar.IdAsBanzin(50);
        Debug.Log(yellowCar.speed);

        yellowCar.IdAsBreak();
        Debug.Log(yellowCar.speed);  

    }
}
