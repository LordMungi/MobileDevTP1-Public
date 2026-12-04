using System.Collections.Generic;
using UnityEngine;

public class BolsaManager : MonoBehaviour
{
    [SerializeField] private Transform[] spots;

    [SerializeField] private int startingBagsOnPool = 8;
    [SerializeField] private float enableDistance = 80f;
    [SerializeField] private float disableDistance = 25f;

    private ConcurrentPool _pool = new ConcurrentPool();

    private Bolsa _bagPrefab;

    private class BagSpot
    {
        public Transform transform;
        public bool collected;
        public Bolsa bag;
    }

    private List<BagSpot> _spots = new List<BagSpot>();

    private void Awake()
    {
        _bagPrefab = Resources.Load<Bolsa>("Bolsa Dinero");

        foreach (Transform t in spots)
        {
            _spots.Add(new BagSpot
            {
                transform = t,
                collected = false,
                bag = null
            });
            t.gameObject.SetActive(false);
        }

        List<Bolsa> temp = new List<Bolsa>(startingBagsOnPool);
        for (int i = 0; i < startingBagsOnPool; i++)
            temp.Add(_pool.GetMono(_bagPrefab, Vector3.zero, Quaternion.identity));
        for (int i = 0; i < startingBagsOnPool; i++)
            _pool.Release(temp[i]);
    }

    private void Update()
    {
        if (GameManager.Instancia == null || GameManager.Instancia.Player1 == null) return;

        Transform p1 = GameManager.Instancia.Player1.transform;
        Transform p2 = (DatosPartida.isMultiplayer && GameManager.Instancia.Player2 != null)
                    ? GameManager.Instancia.Player2.transform
                    : null;

        for (int i = 0; i < _spots.Count; i++)
        {
            BagSpot spot = _spots[i];
            if (spot.collected) continue;

            bool closeForward = IsInRangeForward(p1, spot.transform.position) || (p2 != null && IsInRangeForward(p2, spot.transform.position));
            bool leftBack = WasLeftBack(p1, p2, spot.transform.position);

            if (spot.bag == null && closeForward)
            {
                Bolsa bolsa = _pool.GetMono<Bolsa>(_bagPrefab, spot.transform.position, spot.transform.rotation);
                spot.bag = bolsa;

                bolsa.OnCollection = (b) =>
                {
                    spot.collected = true;
                    spot.bag = null;
                    _pool.Release(b);
                };
            }
            else if (spot.bag != null && leftBack)
            {
                Bolsa aLiberar = spot.bag;
                spot.bag = null;
                _pool.Release(aLiberar);
            }
        }
    }

    private bool IsInRangeForward(Transform jugador, Vector3 posBolsa)
    {
        Vector3 delta = posBolsa - jugador.position;
        return delta.magnitude <= enableDistance && Vector3.Dot(jugador.forward, delta) > -disableDistance;
    }

    private bool WasLeftBack(Transform p1, Transform p2, Vector3 posBolsa)
    {
        bool atrasP1 = Vector3.Dot(p1.forward, posBolsa - p1.position) < -disableDistance;
        if (p2 == null) return atrasP1;

        bool atrasP2 = Vector3.Dot(p2.forward, posBolsa - p2.position) < -disableDistance;
        return atrasP1 && atrasP2;
    }

    private void OnDestroy()
    {
        foreach (BagSpot spot in _spots)
        {
            if (spot.bag != null)
            {
                Destroy(spot.bag.gameObject);
                spot.bag = null;
            }
        }
        _spots.Clear();
        _pool = null;

        Resources.UnloadUnusedAssets();
        _bagPrefab = null;
    }

    public void FilterByDifficulty(float percent)
    {
        int cantidadFinal = Mathf.Max(1, Mathf.RoundToInt(_spots.Count * percent));

        while (_spots.Count > cantidadFinal)
        {
            int randomIndex = Random.Range(0, _spots.Count);
            _spots.RemoveAt(randomIndex);
        }
    }
}