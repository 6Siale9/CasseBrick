using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BestScoreFx : MonoBehaviour
{
    #region Instance
    private static BestScoreFx _instance;
    public static BestScoreFx Instance { get => _instance; set => _instance = value; }

    private void TrySetInstance()
    {
        if (BestScoreFx.Instance == null)
        {
            BestScoreFx.Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion Instance

    private float _score = 0f;
    [SerializeField] private TMP_Text _txt;

    public float Score { get => _score; set => _score = value; }

    private void Awake()
    {
        TrySetInstance();
    }

    public void HideTxt()
    {
        _txt.color = new Color(0, 0, 0, 0);
    }

    public void ShowTxt()
    {
        _txt.color = new Color(1, 1, 1, 1);
        _txt.text = "Best score : " + Score.ToString();
    }
}
