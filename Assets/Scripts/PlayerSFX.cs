using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerSFX : MonoBehaviour
{
    [Header("One-shots")]
    public AudioClip footstep;
    public AudioClip jump;
    public AudioClip land;
    public AudioClip hit;
    public AudioClip cleanTick;

    [Header("Looping")]
    public AudioClip cleanLoop;

    AudioSource oneShot;
    AudioSource loopSrc;

    void Awake()
    {

        Debug.Log(footstep);
        Debug.Log(jump);
        Debug.Log(land);
        Debug.Log(hit);
        Debug.Log(cleanTick);

        oneShot = GetComponent<AudioSource>();
        oneShot.playOnAwake = false;
        oneShot.loop = false;
        oneShot.spatialBlend = 0f;

        // second AudioSource for loops
        loopSrc = gameObject.AddComponent<AudioSource>();
        loopSrc.playOnAwake = false;
        loopSrc.loop = true;
        loopSrc.spatialBlend = 0f;
    }

    public void test_sound() {
        oneShot.PlayOneShot(hit, 1.0F);


    }

    public void SFX_Footstep() { if (footstep) oneShot.PlayOneShot(footstep); }
    public void SFX_Jump()     { if (jump)     oneShot.PlayOneShot(jump);     }
    public void SFX_Land()     { if (land)     oneShot.PlayOneShot(land);     }
    public void SFX_Hit()      { if (hit)      oneShot.PlayOneShot(hit);      }
    public void SFX_CleanTick(){ if (cleanTick)oneShot.PlayOneShot(cleanTick);}

    public void SFX_StartCleanLoop()
    {
        if (cleanLoop && !loopSrc.isPlaying)
        {
            loopSrc.clip = cleanLoop;
            loopSrc.Play();
        }
    }
    public void SFX_StopCleanLoop()
    {
        if (loopSrc.isPlaying) loopSrc.Stop();
    }
}