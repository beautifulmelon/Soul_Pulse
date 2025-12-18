using UnityEngine;
using System;

public class BeatManager : MonoBehaviour
{
    // --- 싱글톤 ---
    private static BeatManager _instance;
    public static BeatManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<BeatManager>();
                if (_instance == null)
                {
                    GameObject obj = new GameObject("BeatManager");
                    _instance = obj.AddComponent<BeatManager>();
                }
            }
            return _instance;
        }
    }
    // --- ---

    [Header("비트 설정")]
    public float bpm = 120.0f; // 분당 비트 수
    public AudioSource musicSource; // 음악을 재생할 AudioSource

    // --- 비트 이벤트 ---
    // C# 이벤트. 적이나 다른 시스템이 이 이벤트를 구독(subscribe)합니다.
    // 'static'으로 선언하여 BeatManager.OnBeat로 어디서든 접근하기 쉽게 합니다.
    public static event Action OnBeat;

    // --- 정밀 타이밍(DSP) 변수 ---
    private double nextBeatTimeDsp;    // 다음 비트가 울려야 할 dspTime
    private double beatIntervalDsp;    // 비트 사이의 dspTime 간격
    private double startTimeDsp;       // 음악이 시작된 dspTime
    public float startBeatOffset = 0f; // 음악 시작 시 딜레이 비트 (0.5는 반 박자)

    void Awake()
    {
        // 싱글톤 인스턴스 설정
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(this.gameObject); // 씬이 바뀌어도 파괴되지 않음
        }
    }

    void Start()
    {
        if (musicSource == null)
        {
            Debug.LogWarning("BeatManager: musicSource가 할당되지 않았습니다!");
            // AudioSource가 없다면, dspTime을 기준으로 한 타이밍이 부정확할 수 있습니다.
            // (보통 musicSource.Play()를 호출하는 시점을 기준으로 함)
            
            // AudioSource가 없어도 작동하도록 dspTime을 즉시 설정합니다.
            startTimeDsp = AudioSettings.dspTime;
        }
        else
        {
            // 음악을 재생하고 시작 시간을 기록합니다.
            musicSource.Play();
            startTimeDsp = AudioSettings.dspTime;
        }

        // 비트 간격(시간) 계산 (60초 / BPM)
        beatIntervalDsp = 60.0 / bpm;

        // 첫 번째 비트 시간 설정 (딜레이 비트 적용)
        double startOffsetTime = startBeatOffset * beatIntervalDsp;
        nextBeatTimeDsp = startTimeDsp + beatIntervalDsp + startOffsetTime;
    }

    void Update()
    {
        // 현재 오디오 시간(dspTime)이 다음 비트 시간을 넘었는지 확인
        // Time.deltaTime이 아닌 AudioSettings.dspTime을 사용해야 정확합니다.
        if (AudioSettings.dspTime >= nextBeatTimeDsp)
        {
            // 1. 비트 이벤트 발생!
            // OnBeat에 구독된 모든 함수를 호출합니다.
            OnBeat?.Invoke();

            // 2. 다음 비트 시간 계산
            // (중요) nextBeatTimeDsp += beatIntervalDsp;
            // 이렇게 누적해야 오차가 쌓이지 않고 정확한 박자를 유지합니다.
            // (nextBeatTimeDsp = AudioSettings.dspTime + beatIntervalDsp; 라고 하면 안 됨)
            nextBeatTimeDsp += beatIntervalDsp;
        }
    }

    // (참고) BPM이 도중에 바뀔 때 호출할 함수
    public void ChangeBPM(float newBpm)
    {
        bpm = newBpm;
        beatIntervalDsp = 60.0 / bpm;
    }
}