
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.Netcode;
using UnityEngine;

public class PlayerLength : NetworkBehaviour
{
    [SerializeField] private GameObject tailPrefab;

    public NetworkVariable<ushort> length = new(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    [CanBeNull] public static event System.Action<ushort> ChangedLengthEvent;
    private List<GameObject> _tails;
    private Transform _lastTail;
    private Collider2D _collider2D;

    // private void Awake()
    // {
    //     _lastTail = transform;
    // }
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        _tails = new List<GameObject>();
        _lastTail = transform;
        _collider2D = GetComponent<Collider2D>(); // ✅ Assign the player’s collider

        if (!IsServer) length.OnValueChanged += LengthChangedEvent;

        if (IsOwner) return;
        for (int i = 0; i < length.Value - 1; ++i)
            InstantiateTail();
    }
    private void Update()
    {
        if (IsOwner && Input.GetKeyDown(KeyCode.Space))
        {
            if (IsServer) AddLength();
        }
    }

    //this will be called from the server when the player eats food
    // [ContextMenu("Add Length")]
    public void AddLength()
    {
        length.Value += 1;
        InstantiateTail();

        LengthChanged();
    }

    private void LengthChanged()
    {
        Debug.Log("callback ");


        if (!IsOwner) return;
        ChangedLengthEvent?.Invoke(length.Value);
        ClientMusicPlayer.Instance.PlayNomAudioClip();
    }

    private void LengthChangedEvent(ushort previousValue, ushort newValue)
    {
        Debug.Log("callback ");

        LengthChanged();
    }

    public void InstantiateTail()
    {
        GameObject tailGameObject = Instantiate(tailPrefab, transform.position, Quaternion.identity);
        tailGameObject.GetComponent<SpriteRenderer>().sortingOrder = 0;
        if (tailGameObject.TryGetComponent(out Tail tail))
        {
            tail.networkedOwner = transform;
            tail.followTransform = _lastTail;
            _lastTail = tailGameObject.transform;
            Debug.Log(_collider2D);
            Physics2D.IgnoreCollision(tailGameObject.GetComponent<Collider2D>(), _collider2D);
        }
        
        _tails.Add(tailGameObject);

    }
    
    // public void InstantiateTail()
    // {
    //     GameObject tailGameObject = Instantiate(tailPrefab, transform.position, Quaternion.identity);
    //     tailGameObject.GetComponent<SpriteRenderer>().sortingOrder = -length.Value;

    //     if (tailGameObject.TryGetComponent(out Tail tail))
    //     {
    //         tail.networkedOwner = transform;
    //         tail.followTransform = _lastTail;
    //         _lastTail = tailGameObject.transform;
    //     }

    //     var tailCollider = tailGameObject.GetComponent<Collider2D>();

    //     if (_collider2D == null)
    //         _collider2D = GetComponent<Collider2D>(); // fallback

    //     if (tailCollider != null && _collider2D != null)
    //     {
    //         Physics2D.IgnoreCollision(tailCollider, _collider2D);
    //     }
    //     else
    //     {
    //         Debug.LogError($"IgnoreCollision failed: tail={tailCollider}, player={_collider2D}");
    //     }


    //     _tails.Add(tailGameObject);
    // }

}
