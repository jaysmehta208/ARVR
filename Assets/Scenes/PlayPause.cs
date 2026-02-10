using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class PlayPause : MonoBehaviour
{
    public VideoClip videoClip1;
    public VideoClip videoClip2;
    public GameObject text;
    Toggle m_Toggle;
    GameObject slide;
    Slider sliderr;
    GameObject videoPlayer;
    VideoPlayer video;
    Toggle restartToggle;
    GameObject time;
    Toggle v1;
    Toggle v2;

    // Start is called before the first frame update
    void Start()
    {
        v1 = GameObject.Find("Video 1").GetComponent<Toggle>();
        v2 = GameObject.Find("Video 2").GetComponent<Toggle>();
        v1.onValueChanged.AddListener(delegate{
            v1ValueChanged(v1);
        });
        v2.onValueChanged.AddListener(delegate{
            v2ValueChanged(v2);
        });
        time = GameObject.Find("time");
        slide = GameObject.Find("Slider");
        sliderr = slide.GetComponent<Slider>();
        sliderr.onValueChanged.AddListener(delegate{
            VolumeValueChanged(sliderr);
        });
        videoPlayer = GameObject.Find("VideoPlayer");
        video = videoPlayer.GetComponent<VideoPlayer>();
        m_Toggle = GetComponent<Toggle>();
        m_Toggle.onValueChanged.AddListener(delegate {
            ToggleValueChanged(m_Toggle);
        });
        restartToggle = GameObject.Find("Restart").GetComponent<Toggle>();
        restartToggle.onValueChanged.AddListener(delegate {
            RestartValueChanged(restartToggle);
        });
        text.GetComponent<TextMeshProUGUI>().text = "Volume	  " + MathF.Round(video.GetDirectAudioVolume(0),2);

        
    }

    // Update is called once per frame
    void Update()
    {   
        int minutes = Mathf.FloorToInt((float)video.time / 60F);
        int seconds = Mathf.FloorToInt((float)video.time - minutes * 60);
        int minutes2 = Mathf.FloorToInt((float)video.length / 60F);
        int seconds2 = Mathf.FloorToInt((float)video.length - minutes2 * 60); 
        time.GetComponent<TextMeshProUGUI>().text = "Video " + string.Format("{0:00}:{1:00}", minutes, seconds) + "/" + string.Format("{0:00}:{1:00}", minutes2, seconds2); 
    }

    void ToggleValueChanged(Toggle change)
    {
        if (change.isOn) {
            video.Pause();
        } else {
            video.Play();
        }
    }
    void RestartValueChanged(Toggle change) {
        long frame = 0;
        video.frame = frame;
        m_Toggle.isOn = false;
        video.Play();
        change.isOn = false;
    }

    void VolumeValueChanged(Slider slider) {
        video.SetDirectAudioVolume(0, slider.value); 
        text.GetComponent<TextMeshProUGUI>().text = "Volume	  " + MathF.Round(slider.value,2);
    }

    void v1ValueChanged(Toggle change) {
        if (v1.isOn) {
            video.clip = videoClip1;
            v2.isOn = false;
            m_Toggle.isOn = false;
        }
    }


    void v2ValueChanged(Toggle change) {
        if (v2.isOn) {
            video.clip = videoClip2;
            v1.isOn = false;
            m_Toggle.isOn = false;
        }
    }
}
