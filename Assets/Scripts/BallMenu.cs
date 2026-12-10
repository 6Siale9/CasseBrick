using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using TMPro;
using UnityEngine;
using static UnityEngine.ParticleSystem;
using static UnityEngine.Rendering.DebugUI;

public class BallMenu : MonoBehaviour
{
    #region Attribut
    [Header("Movement")]
    [SerializeField] private float _speed; //Speed of the ball
    [SerializeField] private float _maxSpeed; //Maximum speed after bounces
    private Vector2 _destination; //Point of Raycast
    private Vector2 _dir; //Direcction to _destination for stepping
    private Vector2 _newDir; //Next direction after bounce
    private Bouncer _target; //Target to activate on bounce
    private Vector2 _normal; //Normal of _target
    [SerializeField] private GameObject _child; //Object to stretch
    private Vector2 _squashDir = Vector2.zero; //Orientation of stretch (Wall normal or _dir)
    private bool _stop = true; //Allow the ball to move
    private float _stopTime = 0; //Value
    private float _stopTimeThreshold = 999; //Time the ball stops upon colliding
    [SerializeField] private float _stopTimeThresholdFast = 0; //Value for _stopTimeThreshold for object with fast rebounce
    [SerializeField] private Particle _particle;

    #endregion Attribut

    public float StopTime { get => _stopTime; set => _stopTime = value; }
    public float StopTimeThreshold { get => _stopTimeThreshold; set => _stopTimeThreshold = value; }
    public float Speed { get => _speed; set => _speed = value; }
    public Vector2 NewDir { get => _newDir; set => _newDir = value; }
    public Bouncer Target { get => _target; set => _target = value; }
    public float StopTimeThresholdFast { get => _stopTimeThresholdFast; set => _stopTimeThresholdFast = value; }
    public bool Stop { get => _stop; set => _stop = value; }

    #region Method
    void Start()
    {
        Initialize();
    }

    void Update()
    {
        ChildTransformLogic();
        AdvanceLogic();
        StopLogic();
    }

    #region Logic
    private void StopLogic()
    {
        if (Stop)
        {
            if (_stopTime < _stopTimeThreshold)
            {
                _stopTime += Time.deltaTime;
            }
            else
            {
                _stopTime = 0;
                Stop = false;
            }
        }
    }

    private void AdvanceLogic()
    {
        if (!Stop)
        {
            if (transform.position.x == _destination.x && transform.position.y == _destination.y) //Activate if ball is at destination
            {
                _squashDir = _normal;
                Target.Activate();
                _stopTimeThreshold = StopTimeThresholdFast;
                Stop = true;
                NewDest(transform.position, _newDir);
            }
            else
            {
                float step = Speed * Time.deltaTime;
                transform.position = Vector2.MoveTowards(transform.position, _destination, step); // Step
            }
        }
    }

    protected void ChildTransformLogic()
    {
        if (!Stop)
        {
            _child.transform.up = _dir.normalized;
            _child.transform.localScale = new Vector3(1, 1 + Speed / 25, 1);
        }
        else
        {
            _child.transform.up = _squashDir;
            _child.transform.localScale = new Vector3(2.5f, 1, 1);
        }
    }
    #endregion Logic

    private void Initialize()
    {
        Vector2 v = new Vector2(Random.Range(-1f, 1), Random.Range(-1f, 1)).normalized * 100;
        NewDest(transform.position, v);
        Stop = false;
    }

    private void NewDest(Vector2 origin, Vector2 direction)
    {
        AudioManager.Instance.BounceSound();
        _dir = direction;
        RaycastHit2D[] rcH = Physics2D.CircleCastAll(origin, .01f, direction);
        Ray2D r = new Ray2D(origin, direction);
        Vector2 reflectedDir = Vector2.zero;
        bool center = true;
        if (rcH.Length > 0)
        {
            for (int i = 0; i < rcH.Length; i++)
            {
                Bouncer b = rcH[i].collider.GetComponent<Bouncer>();
                if (b != null)
                {
                    float f = Vector2.Distance(rcH[i].point, transform.position);
                    if (f > 0.1)
                    {
                        _destination = rcH[i].point;
                        _speed += 1f;
                        if (_speed > _maxSpeed)
                        {
                            _speed = 5f;
                        }
                        _normal = rcH[i].normal;
                        NewDir = Rotate(NewDir, Random.Range(-0.05f, 0.05f));
                        NewDir = Vector2.Reflect(direction, _normal);
                        center = false;
                        Target = b;
                        break;
                    }
                }
            }
            if (center)
            {
                GoToCenter();
            }
        }
        else
        {
            GoToCenter();
        }
    }

    public void Rebound()
    {
        _squashDir = _normal;
        Target.Activate();
        

        #region Stop
        if (Target.Stop)
        {
            _stopTimeThreshold = Speed * 5 / _maxSpeed; // Pause for long rebounce ?????????????????????????????????????????????????????????????????????????????????????????????????????????????????????????????????
        }
        else
        {
            _stopTimeThreshold = StopTimeThresholdFast; // Pause for fast rebounce
        }
        if (_stopTimeThreshold >= StopTimeThresholdFast)
        {
            Stop = true;
        }
        #endregion Stop
    }

    private void GoToCenter() //Failsafe method if Raycast fails to get out of a corner
    {
        Vector2 origin = transform.position;
        Vector2 dir = new Vector2(0, 0) - origin;

        NewDest(origin, dir);
    }

    #region Tool
    private Vector2 Rotate(Vector2 v, float delta)
    {
        return new Vector2(
            v.x * Mathf.Cos(delta) - v.y * Mathf.Sin(delta),
            v.x * Mathf.Sin(delta) + v.y * Mathf.Cos(delta)
        );
    }
    #endregion Tool
    #endregion Method
}