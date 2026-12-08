 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.Audio;

public class Gg : MonoBehaviour
{
    public GameObject[] character = new GameObject[15];
    public static List<int> duplicateNum = new List<int>();
    public GameObject AllGet;
    public GameObject Bg;
    public GameObject Gh;
    public GameObject Ch;
    public GameObject Gh10off;
    public VideoPlayer player;
    AudioSource player1;
    public AudioClip clip;

    public void Awake()
    {
        
        AllGet = GameObject.Find("Canvas").transform.Find("AllGet").gameObject;
        Bg = GameObject.Find("Canvas").transform.Find("GachaBg").gameObject;
        Gh = GameObject.Find("Canvas").transform.Find("Ghplayer").gameObject;
        Ch = GameObject.Find("Canvas").transform.Find("CardContainer").gameObject;
        Gh10off = GameObject.Find("Canvas").transform.Find("Gacha10Off").gameObject;
        player1 = GetComponent<AudioSource>();
        player.loopPointReached += OnVideoEnd;

        if (duplicateNum.Count >= 10)
        {
           Gh10off.SetActive(true);
        }
    }

    public void OnVideoEnd(VideoPlayer vp)
    {
        Gh.SetActive(false);
        player1.Play();
        Bg.SetActive(true);
        AllGet.SetActive(false);
        Ch.SetActive(true);
    }
    public void Gacha()
    {
        
        if (character.Length <= duplicateNum.Count)
        {
            AllGet.SetActive(true);
            Bg.SetActive(false);
            Gh.SetActive(false);
            Ch.SetActive(false);
            
        }
        else
        {
            
            int randNum;
            bool isDup = true;

            if (player != null && !player.isPlaying)
            {
                Gh.SetActive(true);
                player.Play();

            }
            
            do
            {
                randNum = Random.Range(0, 15);
                isDup = false;

                for (int i = 0; i < duplicateNum.Count; i++)
                {
                    if (duplicateNum[i] == randNum)
                    {
                        isDup = true;
                    }
                }
            }
            while (isDup == true);
            duplicateNum.Add(randNum);
            character[randNum].SetActive(true);
        }
    }

    public void GachaTen()
    {
        
        for (int i = 0; i < 10; i++)
        {
            Gacha();
        }
    }

    public void Exit()
    {   Bg.SetActive(false);
        AllGet.SetActive(false);
        Gh.SetActive(false);
        Ch.SetActive(false);
        player1.Stop();

        foreach (int num in duplicateNum)
        {
            character[num].SetActive(false);
            Gh10off.SetActive(true);
            
        }
    }

    

    
}
