using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] // To display in the Unity Inspector
public class Blueprint // Arkasındaki : MonoBehaviour kısmını SİL
{
    public string itemName;
    public int numOfRequirements;
    public string Req1;
    public int Req1amount;
    public string Req2;
    public int Req2amount;

    public int numberOfItemsToProduce;

    // Constructor (Yapıcı Metot)
    public Blueprint(string name, int producedItems,  int reqNum, string r1, int r1amt, string r2, int r2amt)
    {
        itemName = name;
        numOfRequirements = reqNum;

        numberOfItemsToProduce = producedItems;

        Req1 = r1;
        Req1amount = r1amt;
        Req2 = r2;
        Req2amount = r2amt;
    }
}

