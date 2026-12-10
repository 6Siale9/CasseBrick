using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    #region Instance
    private static AudioManager _instance;
    public static AudioManager Instance { get => _instance; set => _instance = value; }

    private void TrySetInstance()
    {
        if (AudioManager.Instance == null)
        {
            AudioManager.Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion Instance

    private float _volumeMult = .5f; //Range 0 -- 1
    private float _efctMult = .5f; //Range 0 -- 1
    private float _mscMult = .5f; //Range 0 -- 1

    [Header("Outs")]
    [SerializeField] private AudioSource _loop;
    [SerializeField] private AudioSource _bounce;
    [SerializeField] private AudioSource _break;
    [SerializeField] private AudioSource _perfect;
    [SerializeField] private AudioSource _damage;
    [SerializeField] private AudioSource _button;

    public float VolumeMult { get => _volumeMult; set => _volumeMult = value; }
    public float EfctMult { get => _efctMult; set => _efctMult = value; }
    public float MscMult { get => _mscMult; set => _mscMult = value; }

    private void Awake()
    {
        TrySetInstance();
    }

    private void Start()
    {
        SetVolume();
    }

    public void SetVolume()
    {
        _loop.volume = _volumeMult * _mscMult;
        _bounce.volume = _volumeMult * _efctMult;
        _break.volume = _volumeMult * _efctMult;
        _perfect.volume = _volumeMult * _efctMult;
        _damage.volume = _volumeMult * _efctMult;
    }

    public void BounceSound()
    {
        _bounce.pitch = Random.Range(.9f, 1.1f);
        _bounce.Play();
    }

    public void BreakSound()
    {
        _break.pitch = Random.Range(.9f, 1.1f);
        _break.Play();
    }

    public void PerfectSound()
    {
        _perfect.pitch = Random.Range(.9f, 1.1f);
        _perfect.Play();
    }

    public void DamageSound()
    {
        _damage.pitch = Random.Range(.9f, 1.1f);
        _damage.Play();
    }

    public void ButtonSound()
    {
        _button.pitch = Random.Range(.9f, 1.1f);
        _button.Play();
    }
}
