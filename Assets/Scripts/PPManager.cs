using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PPManager : MonoBehaviour
{
    [SerializeField] private Volume _volume;
    private ChromaticAberration _cA;
    private SplitToning _sT;
    [SerializeField] private float _multCA;
    [SerializeField] private float _multST;
    private float _paraCA = 0f;
    private float _paraST = -100f;

    private void Start()
    {
        Setup();
    }

    private void Update()
    {
        EffectLogic();
    }

    private void Setup()
    {
        _volume.profile.TryGet<ChromaticAberration>(out _cA);
        _volume.profile.TryGet<SplitToning>(out _sT);
    }

    private void EffectLogic()
    {
        if (_paraCA > 0)
        {
            _paraCA = Mathf.Clamp(_paraCA - (Time.deltaTime * _multCA), 0f, 100f);                            
            _cA.intensity.value = _paraCA;
        }
        if (_paraST > -100)
        {
            _paraST = Mathf.Clamp(_paraST - (Time.deltaTime * _multST), -100f, 100f);                            
            _sT.balance.value = _paraST;
        }
    }

    public void Bounce()
    {
        _paraCA = 1f;
        _paraST = 100f;
    }
}
