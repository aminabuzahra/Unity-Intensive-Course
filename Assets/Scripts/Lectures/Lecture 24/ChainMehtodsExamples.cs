using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lecture24
{
    public class ChainMehtodsExamples : MonoBehaviour
    {
        class ChainMath
        {
            int _value;

            public int Value
            {
                get => _value;

                private set => _value = value;
            }

            public ChainMath(int v) => this.Value = v;

            public ChainMath Add(int v)
            {
                Value += v;
                return this;
            }
            public ChainMath Subtract(int v)
            {
                Value -= v;
                return this;
            }

            public ChainMath Multiply(int v)
            {
                Value *= v;
                return this;
            }

            public ChainMath Divide(int v)
            {
                Value = v != 0 ? Value / v : Value;
                return this;
            }

            public ChainMath Build()
            {
                return this;
            }

            // public void Divide2(int v)
            // {
            //     if (v != 0) Value = Value / v;
            //     else
            //         Value = Value;
            // }

            // public float Divide3(int v) => v != 0 ? Value / v : Value;

        }

        void Start()
        {
            ChainMath ma = new ChainMath(7);

            ma.Add(1).Divide(2).Multiply(5).Subtract(3);

            // ma.Add(1);
            // ma.Divide(2);
            // ma.Multiply(5);
            // ma.Subtract(3);

            Debug.Log(ma.Value);
        }
    }
}


