using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    // 인스펙터 창에서 4개의 AudioSource를 할당하기 위한 배열
    public AudioSource[] musicSources = new AudioSource[4];

    void Start()
    {
        // 씬 시작 시 모든 음악을 동시에 재생합니다.
        PlayAllMusic();
    }

    // 모든 AudioSource를 재생하는 함수
    public void PlayAllMusic()
    {
        for (int i = 0; i < musicSources.Length; i++)
        {
            if (musicSources[i] != null && musicSources[i].clip != null)
            {
                // Play()를 호출하여 오디오 재생 시작
                musicSources[i].Play();
            }
        }
    }

    // 예시: 특정 트랙만 정지
    public void StopMusicTrack(int trackIndex)
    {
        if (trackIndex >= 0 && trackIndex < musicSources.Length && musicSources[trackIndex] != null)
        {
            musicSources[trackIndex].Stop();
        }
    }

    // 예시: 모든 음악 정지
    public void StopAllMusic()
    {
        foreach (AudioSource source in musicSources)
        {
            if (source != null)
            {
                source.Stop();
            }
        }
    }
}