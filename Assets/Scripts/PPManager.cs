using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PPManager : MonoBehaviour
{
    [SerializeField] private Volume _volume;
    private ChromaticAberration _cA;
    private SplitToning _sT;
    private PaniniProjection _pP;
    [SerializeField] private float _multCA;
    [SerializeField] private float _multST;
    [SerializeField] private float _multPP;
    private float _paraCA = 0f;
    private float _paraST = -100f;
    private float _paraPP = 0f;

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
        _volume.profile.TryGet<PaniniProjection>(out _pP);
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
        if (_paraPP > 0)
        {
            _paraPP = Mathf.Clamp(_paraPP - (Time.deltaTime * _multPP), 0f, 1f);
            _pP.distance.value = _paraPP;
        }
    }

    public void Damage()
    {
        _paraCA = 1f;
        _paraST = 100f;
    }

    public void Bounce()
    {
        _paraPP = 1f;
    }
}
