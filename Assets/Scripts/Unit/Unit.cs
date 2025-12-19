using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private Mover _mover;
    [SerializeField] private Transform _takePoint;
    [SerializeField] private float _speed;

    private Resource _resource;
    private Vector3 _target;
    private Vector3 _positionBase;
    private Vector3 _currentPosition;
    private bool _isReached;

    public bool CanBusy { get; private set; }

    private void Start()
    {
        _currentPosition = transform.position;
    }

    private void Update()
    {
        if (_isReached == false)
            _mover.Move(_target, _speed);
        else
            _mover.Move(_positionBase, _speed);
        //else if (CanBusy == false)
        //    _mover.Move(_currentPosition, _speed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.TryGetComponent<Resource>(out Resource resource))
        {
            _resource = resource;
            _resource.transform.parent = _takePoint.transform.parent;
            //resource.GetComponent<SphereCollider>().isTrigger = true;
            _isReached = true;
        }
    }

    public void Initialize(Vector3 positionBase, Vector3 target)
    {
        _positionBase = positionBase;
        _target = target;
        _isReached = false;
        CanBusy = true;
    } 

    public Resource GiveResource() =>
        _resource;
}
