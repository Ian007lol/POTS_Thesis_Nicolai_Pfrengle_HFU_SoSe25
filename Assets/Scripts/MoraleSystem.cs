using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoraleSystem : MonoBehaviour
{
    public void Interaction(bool positiveMorale)
    {
        if (!positiveMorale)
        {
            GameManager.Instance.MoraleCount--;
        }
        else
        {
            GameManager.Instance.MoraleCount++;
        }
        Debug.Log("Morale: " + GameManager.Instance.MoraleCount);
    }
}
