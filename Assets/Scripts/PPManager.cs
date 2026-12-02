using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PPManager : MonoBehaviour
{
    [SerializeField] private ChromaticAberration _cA;
    [SerializeField] private SplitToning _sT;

    private void Update()
    {
        EffectLogic();
    }

    public void Bounce()
    {
        _cA.intensity = new ClampedFloatParameter(1f, 0f, 1f);
    }

    private void EffectLogic()
    {

    }
}
