using UnityEngine;

public class BeatCheck : MonoBehaviour
{
    [Header("펄스 설정")]
    public float pulseForce = 1.2f; // 얼마나 커질 것인가 (1.2배)
    public float returnSpeed = 5.0f; // 원래 크기로 돌아오는 속도

    private Vector3 defaultScale;

    void Start()
    {
        defaultScale = transform.localScale;
    }
    void OnEnable()
    {
        BeatManager.OnBeat += OnBeat;
    }

    void OnDisable()
    {
        BeatManager.OnBeat -= OnBeat;
    }

    void OnBeat()
    {
        transform.localScale = defaultScale * pulseForce;
    }
    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, defaultScale, Time.deltaTime * returnSpeed);
    }
}
