using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FogOfWar : MonoBehaviour
{

    public CapsuleCollider2D cc2;
    // Start is called before the first frame update
    void Start()
    {
       cc2.offset.Set(1,1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
