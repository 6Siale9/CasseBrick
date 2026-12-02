using UnityEngine;
using UnityEngine.UI;

public class SeekingParticle : MonoBehaviour
{
    private Transform _target;
    private Vector3 _initialDir;
    private float _mult = 4;
    private float _finalMult = 0;
    private float _finalMultIncrease = 6;
    private float _multDecrease = 15;
    private float _speed = 5;
    [SerializeField] private Image _img;

    public Transform Target { get => _target; set => _target = value; }
    public Image Img { get => _img; set => _img = value; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Setup();
    }

    // Update is called once per frame
    void Update()
    {
        MoveLogic();
    }

    private void Setup()
    {
        _initialDir = new Vector3(
                                    Random.Range(-1f, 1f),
                                    Random.Range(-1f, 1f),
                                    0f
                                    ).normalized;
    }

    private void MoveLogic()
    {
        Vector3 step = Vector3.zero;
        step += _initialDir * _mult;
        _mult -= _multDecrease * Time.deltaTime;
        _mult = Mathf.Clamp(_mult, 0f, 999f);
        Vector3 dirObj = _target.position - transform.position;
        step += dirObj.normalized * _finalMult;
        _finalMult += _finalMultIncrease * Time.deltaTime;

        transform.position += step * Time.deltaTime * _speed;

        if ((_target.position - transform.position).magnitude < 1f)
        {
            Destroy(gameObject);
        }
    }
}
