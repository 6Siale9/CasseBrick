using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Particle : MonoBehaviour
{
    [SerializeField] private Image _img;
    [SerializeField] private float _minForce;
    [SerializeField] private float _maxForce;
    [SerializeField] private float _lifeTimeThreshold;
    [SerializeField] private TrailRenderer _trail;
    private float _lifeTime;
    private Rigidbody2D _rb;
    private Color _color = Color.white;
    private Vector2 _dir;

    public float MinForce { get => _minForce; set => _minForce = value; }
    public float MaxForce { get => _maxForce; set => _maxForce = value; }
    public Color Color { get => _color; set => _color = value; }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _color = new Color(_color.r, _color.g, _color.b, 1f);
        _rb = GetComponent<Rigidbody2D>();
        Impulse();
        _img.color = _color;
        //_trail.startColor = _color;
    }

    // Update is called once per frame
    void Update()
    {
        SelfDestructLogic();
        AdvanceLogic();
    }

    private void AdvanceLogic()
    {
        if (!GlobalManager.Instance.Ball.Stop)
        {
            _rb.linearVelocity = _dir * Time.deltaTime;
        }
        else
        {
            _rb.linearVelocity = Vector2.zero;
        }
    }

    private void Impulse()
    {
        Vector2 v = new Vector2(
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f)
            );
        _dir = v.normalized;
        float f = Random.Range(MinForce, MaxForce);
        _dir *= f;
    }

    private void SelfDestructLogic()
    {
        if (_lifeTime < _lifeTimeThreshold)
        {
            if (!GlobalManager.Instance.Ball.Stop)
            {
                _lifeTime += Time.deltaTime;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
