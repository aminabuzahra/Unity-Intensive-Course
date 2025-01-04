using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lecture25
{
    public class ListSort : MonoBehaviour
    {
        void Start()
        {
            CustomList<int> cList = new CustomList<int>();
            CustomList<string> cList2 = new CustomList<string>();
            for (int i = 0; i < cList.data.Length; i++)
            {
                cList.data[i] = UnityEngine.Random.Range(0, 100);
            }

            cList2.data[0] = "Mango";
            cList2.data[1] = "Fig";
            cList2.data[2] = "Olive";
            cList2.data[3] = "Date";
            cList2.data[4] = "Apple";
            cList2.data[5] = "Lemon";
            cList2.data[6] = "Grape";
            cList2.data[7] = "Peach";
            cList2.data[8] = "Cherry";
            cList2.data[9] = "Plum";
            cList2.data[10] = "Orange";
            cList2.data[11] = "Banana";
            cList2.data[12] = "Apricot";
            cList2.data[13] = "Melon";
            cList2.data[14] = "Pear";
            cList2.data[15] = "Almond";
            cList2.data[16] = "Quince";
            cList2.data[17] = "Kiwi";
            cList2.data[18] = "Guava";
            cList2.data[19] = "Walnut";
            cList2.data[20] = "Pomegranate";

            Debug.Log(cList2.data[UnityEngine.Random.Range(0, 21)]);

            //    print ("Subhi".CompareTo("Khader"));

            // print(string.Join(", ", cList.data));

            // List<int> list = new List<int>();
            // list.AddRange(cList.data);
            // list.Sort();

            // list.Sort((int a, int b) => a > b ? (a == b ? 0 : 1) : -1);

            // list.Sort((int a, int b) => b.CompareTo(a));

            // print(string.Join(", ", cList));

            cList.Sort((int a, int b) => b.CompareTo(a)); // تنازلي

            cList2.Sort((string a, string b) => a.CompareTo(b)); // تصاعدي

            // cList2.Sort(CompareTo);

            print(string.Join(", ", cList.data));
            print(string.Join(", ", cList2.data));
        }

        // int CompareTo(string a, string b)
        // {
        //     return a.CompareTo(b);
        // }
    }

    public class CustomList<T>
    {
        public T[] data = new T[21];

        // Bubble -- Bad 
        // O(n^2)

        public void Sort(Func<T, T, int> CompareTo)
        {
            for (int j = 0; j < data.Length; j++)
            {
                for (int i = 0; i < data.Length - j - 1; i++)
                {
                    if (CompareTo(data[i], data[i + 1]) >= 1)
                    {
                        T temp = data[i];
                        data[i] = data[i + 1];
                        data[i + 1] = temp;
                    }
                }
            }
        }
    }
}