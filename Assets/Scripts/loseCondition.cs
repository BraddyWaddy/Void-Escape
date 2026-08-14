using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class loseCondition : MonoBehaviour
{
    public GameObject loseScreen;
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player") //if player has fallen off map/eaten by the void,
        {
            loseScreen.SetActive(true); //lose the game
        }
    }
}
