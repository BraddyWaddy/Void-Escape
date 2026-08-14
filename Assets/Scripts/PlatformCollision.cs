using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlatformCollision : MonoBehaviour
{
    public GameObject grassfab;
    public GameObject pipefab;
    public GameObject logfab;
    public GameObject bluefab;
    public System.Random random = new System.Random();
    public Vector2 wheretospawn;
    public GameObject platformList;
    // Start is called before the first frame update
    void Start()
    {
        platformList = GameObject.Find("platforms");
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "PlatformEater") //if platform touches the platformEater,
        {
            int randplat = random.Next(0, 4); //choose what platform is being made
            Debug.Log(randplat);
            wheretospawn = new Vector2(13, random.Next(-4, 0)); //randomly choose where it spawns
            if (randplat == 0) //basic solid platform
            {
                GameObject grass = Instantiate(grassfab, wheretospawn, Quaternion.identity);
                grass.transform.parent = platformList.transform;
            }
            else if (randplat == 1) //pipe
            {
                GameObject pipe = Instantiate(pipefab, wheretospawn, Quaternion.identity);
                pipe.transform.parent = platformList.transform;
            }
            else if (randplat == 2) //log
            {
                GameObject log = Instantiate(logfab, wheretospawn, Quaternion.identity);
                log.transform.parent = platformList.transform;
            }
            else if (randplat == 3) //blue
            {
                GameObject blue = Instantiate(bluefab, wheretospawn, Quaternion.identity);
                blue.transform.parent = platformList.transform;
            }
            GameObject.Destroy(gameObject); //make platformEater eat the platform it touched
        }
    }
}
