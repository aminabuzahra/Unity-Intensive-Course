using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;

public class IEnumerableExa2 : MonoBehaviour
{
    void Start()
    {
        NumberList numberList = new NumberList(1, 2, 3, 4, 5);

        // List<int> numberList2 = new List<int> { 1, 2, 3, 4, 5 };
        // Debug.Log(numberList.v1);
        // Debug.Log(numberList.v2);
        // Debug.Log(numberList.v3);
        // Debug.Log(numberList.v4);
        // Debug.Log(numberList.v5);

        // for (int i = 0; i < 5; i++)
        // {
        //     Debug.Log(numberList[i]);
        // }

        foreach (int v in numberList)
        {
            Debug.Log(v);
        }

        // for (int i = 0; i < 5; i++)
        // {
        //     Debug.Log(numberList2[i]);
        // }

        // foreach (int v in numberList2)
        // {
        //     Debug.Log(v);
        // }

    }

    public class NumberList : IEnumerable
    {
        public int v1;
        public int v2;
        public int v3;
        public int v4;
        public int v5;

        public int this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0: return v1;
                    case 1: return v2;
                    case 2: return v3;
                    case 3: return v4;
                    case 4: return v5;
                    default: throw new System.Exception("Index out of bounds");
                }
            }
            set
            {
                switch (index)
                {
                    case 0:
                        v1 = value;
                        break;
                    case 1:
                        v2 = value;
                        break;

                    case 2:
                        v3 = value;
                        break;

                    case 3:
                        v4 = value;
                        break;

                    case 4:
                        v5 = value;
                        break;
                    default: throw new System.Exception("Index out of bounds");
                }
            }
        }

        public NumberList(int v1, int v2, int v3, int v4, int v5)
        {
            this.v1 = v1;
            this.v2 = v2;
            this.v3 = v3;
            this.v4 = v4;
            this.v5 = v5;
        }

        IEnumerator GetEnumerator()
        {
            yield return v1;
            yield return v2;
            yield return v3;
            yield return v4;
            yield return v5;
            
            // return new NumberListEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // class NumberListEnumerator : IEnumerator
        // {
        //     NumberList numberList1;
        //     int index = -1;

        //     object IEnumerator.Current => numberList1[index];

        //     public NumberListEnumerator(NumberList numberList)
        //     {
        //         this.numberList1 = numberList;
        //     }
        //     public bool MoveNext()
        //     {
        //         index++;
        //         if (index > 4)
        //             return false;
        //         else if (index > -1)
        //             return true;
        //         return false;
        //     }

        //     public void Reset()
        //     {
        //         index = -1;
        //     }
        // }
    }
}
