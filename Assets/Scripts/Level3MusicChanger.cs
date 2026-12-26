using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level3MusicChanger : MonoBehaviour
{
    public AudioSource inGameMusic;
    public AudioSource victoryMusic;
    public static Level3MusicChanger instance;


    // Update is called once per frame
    void Awake()
    {
        instance = this;
    }
    public void PlayVictoryMusic()
    {

        Debug.Log("player victory called");
        inGameMusic.Stop();
        victoryMusic.Play();
    }
}
