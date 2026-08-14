using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PlatformMovement : MonoBehaviour
{
    public GameObject platformList;
    public GameObject loseScreen;
    public TextMeshProUGUI scoretext;
    public int score = 0; //your score
    public TextMeshProUGUI finalscoretext;
    public TextMeshProUGUI highscoretext;
    int? highscore = 0; //the ? makes it both a int and a boolean variable (this is the overall high score)
    public float movespeed = 0.01f;
    string fileName = "";
    void Start()
    {
        fileName = Application.persistentDataPath + @"/highscore.txt"; //persistent data path forces its way through the schools blocking system
        string line;
        using (StreamReader sr = new StreamReader(fileName))
        {
            line = sr.ReadLine();
            highscore = int.Parse(line);
        }
    }
    // Update is called once per frame
    void Update()
    {
        //moving the platforms
        if (movespeed < 0.1f)
        {
            movespeed += 0.00001f;
        }
        if (loseScreen.activeSelf != true) //if game is not lost
        {
            for (int i = 0; i <= platformList.transform.childCount - 1; i++) //move each platform 0.01 spaces left
            {
                Transform objectTransform = platformList.transform.GetChild(i);
                objectTransform.position = new Vector2(objectTransform.position.x - movespeed, objectTransform.position.y); 
            }
            scoretext.text = "score: " + Convert.ToString(score); //update score
        }
        else //if game is lost
        {
            finalscoretext.text = "final score: " + Convert.ToString(score); //display personal best score
            highscoretext.text = "high score: " + Convert.ToString(highscore); //display global high score
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Platform" && loseScreen.activeSelf != true) //if platformEater touches a platform and game is still running,
        {
            score += 1;
        }
        //doing the high score
        if (score > highscore || highscore == null) //so if there is no highscore, it still runs to make one
        {
            using (StreamWriter sw = new StreamWriter(fileName))
            {
                sw.WriteLine(score);
            }
            highscore = score;
        }
    }
}