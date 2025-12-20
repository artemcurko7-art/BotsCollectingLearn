using System.Collections;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private Mover _mover;
    [SerializeField] private Transform _takePoint;
    [SerializeField] private float _speed;

    private Resource _resource;
    private Vector3 _target;
    private Vector3 _positionBase;
    private bool _isReached;
    private bool _canTakeResource;

    public bool IsBusy { get; private set; }

    private void Update()
    {
        if (IsBusy && _isReached == false)
            _mover.Move(_target, _speed);
        else if (_isReached)
            _mover.Move(_positionBase, _speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.TryGetComponent<Resource>(out Resource resource))
        {
            if (_canTakeResource == false)
            {
                _resource = resource;
                _resource.transform.parent = _takePoint.transform.parent;
                _resource.GetComponent<Collider>().enabled = false;
                _isReached = true;
                _canTakeResource = true;
            }
        }
    }

    public void Initialize(Vector3 positionBase, Vector3 target)
    {
        _positionBase = positionBase;
        _target = target;
        IsBusy = true;
    }

    public void MarkFree()
    {
        IsBusy = false;
        _isReached = false;
        _canTakeResource = false;
    }

    public Resource GiveResource() =>
        _resource;
}