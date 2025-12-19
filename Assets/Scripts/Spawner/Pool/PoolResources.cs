using UnityEngine;
using UnityEngine.Pool;

public class PoolResources : MonoBehaviour
{
    [SerializeField] private Resource _resours;
    [SerializeField] private Transform _spawnPoint;

    private ObjectPool<Resource> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Resource>(
            createFunc: () => Instantiate(_resours),
            actionOnGet: (resourc) => ActionOnGet(resourc),
            actionOnRelease: (resourc) => ActionOnRelease(resourc));
    }

    public Resource GetResourc() =>
        _pool.Get();

    private void ActionOnGet(Resource resourc)
    {
        resourc.gameObject.SetActive(true);
        resourc.Initialize(GetRandomPosition());
    }

    private void ActionOnRelease(Resource resourc)
    {
        resourc.gameObject.SetActive(false);
    }

    private void OnRelease(Resource resourc)
    {
        _pool.Release(resourc);
    }

    private Vector3 GetRandomPosition()
    {
        int indexPosition = Random.Range(0, _spawnPoint.childCount);
        Vector3 position = _spawnPoint.GetChild(indexPosition).position;

        return position;
    }
}
