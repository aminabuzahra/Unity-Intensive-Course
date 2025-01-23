using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static UnityEngine.Debug;
using static UnityEngine.Vector3;

namespace Lecture31
{
    public class MinorCSharpSubjects : MonoBehaviour
    {
        enum Activity
        {
            studying,
            reading,
            programming
        }

        Activity activity = Activity.studying;

        int Maqloubeh = 100;

        void Start()
        {
            Log($"The variable {nameof(MinorCSharpSubjects)} has {Maqloubeh} value.");
            Log(activity);
            Log(nameof(Vector3.up));



            // Log("Subhi");
            // Debug.Log("Sameer");
            // Log("Abu Khader");
            // Vector3 v = up;

            SampleClass sample = new SampleClass();
            SampleClass sample2 = new SampleClass();

            sample.GetType();

            Log(typeof(SampleClass));
            Log(sample.GetType());

            Type type = typeof(SampleClass);



            MethodInfo[] methodInfos = type.GetMethods();
            foreach (var method in methodInfos)
            {
                Log(method.Name);
            }

        }

        class SampleClass
        {
            public int a
            {
                get; set;

            }
            public void doSomething()
            { }
        }
    }
}