using UnityEngine;
using System;
using System.Collections.Generic;
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource musicSource;
    public AudioSource playerSfxSource;
    public Dictionary<string, AudioClip> audioClips = new Dictionary<string, AudioClip>();


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        LoadClipsFromResources();
    }
    void LoadClipsFromResources()
    {
        AudioClip[] clips = Resources.LoadAll<AudioClip>("Audio");
        for (int i = 0; i < clips.Length; i++)
        {
            audioClips.Add(clips[i].name, clips[i]);
        }
    }
    public void PlayMusic(string src="", float volumn=1)
    {
        if (src.Equals(""))
        {
            return;
        }
        musicSource.PlayOneShot(audioClips[src], volumn);
    }
    public void PlaySFXAt(string src="", float volumn=1f, Vector2 position=default)
    {
        if (src.Equals(""))
        {
            return;
        }
        AudioSource.PlayClipAtPoint(audioClips[src], position, volumn);
    }
    public void PlaySFXsAt(string[] src, float volumn=1f, Vector2 position=default)
    {
        if (src.Equals(""))
        {
            return;
        }
        AudioSource.PlayClipAtPoint(audioClips[src[UnityEngine.Random.Range(0, src.Length)]], position, volumn);
    }
    public void PlaySFX(string src="", float volumn = 1f)
    {
        if (src.Equals(""))
        {
            return;
        }
        playerSfxSource.PlayOneShot(audioClips[src], volumn);
    }
    public void PlaySFXs(string[] src=null, float volumn=1f)
    {
        if (src == null)
        {
            return;
        }
        playerSfxSource.PlayOneShot(audioClips[src[UnityEngine.Random.Range(0, src.Length)]], volumn);
    }
}
