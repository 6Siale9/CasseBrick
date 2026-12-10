using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menuing : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private Slider _sliderMsc;
    [SerializeField] private Slider _sliderEfct;

    private void Start()
    {
        if (_slider != null)
        {
            _slider.value = 1f - AudioManager.Instance.VolumeMult;
            _sliderEfct.value = 1f - AudioManager.Instance.EfctMult;
            _sliderMsc.value = 1f - AudioManager.Instance.MscMult;
        }
    }

    public void Launch()
    {
        SceneManager.LoadScene(1);
        BestScoreFx.Instance.HideTxt();
        AudioManager.Instance.ButtonSound();
    }
    public void Option()
    {
        SceneManager.LoadScene(2);
        AudioManager.Instance.ButtonSound();
    }
    public void Tutorial()
    {
        SceneManager.LoadScene(3);
        AudioManager.Instance.ButtonSound();
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void Back()
    {
        SceneManager.LoadScene(0);
        AudioManager.Instance.ButtonSound();
    }
    public void Slider()
    {
        AudioManager.Instance.VolumeMult = 1f - _slider.value;
        AudioManager.Instance.SetVolume();
    }
    public void SliderMsc()
    {
        AudioManager.Instance.MscMult = 1f - _sliderMsc.value;
        AudioManager.Instance.SetVolume();
    }
    public void SliderEfct()
    {
        AudioManager.Instance.EfctMult = 1f - _sliderEfct.value;
        AudioManager.Instance.SetVolume();
    }
}
