using System;
using UnityEngine;

[RequireComponent(typeof(PlayerMovementController))]
[RequireComponent(typeof(PlayerStaminaController))]
public class PlayerCarryController : MonoBehaviour
{
    private enum Weight
    {
        Light,
        Medium,
        Heavy,
    }

    private const int OverlapBufferSize = 16;
    private const float DefaultRadius = 0.3f;
    private const float DropGap = 0.05f;
    private const float FloorSearchDepth = 2f;

    // Urutan percobaan: depan dulu, makin jauh dari arah hadap.
    private static readonly float[] DropAngles = { 0f, 45f, -45f, 90f, -90f, 135f, -135f, 180f };

    [Header("Sockets")]
    [SerializeField]
    private Transform _handSocket;

    [SerializeField]
    private Transform _carryPivot;

    [Header("Weight Tags")]
    [SerializeField]
    private string _mediumTag = "Medium";

    [SerializeField]
    private string _heavyTag = "Heavy";

    [Header("Speed")]
    [SerializeField, Range(0f, 1f)]
    private float _wifeMediumMultiplier = 0.7f;

    [SerializeField, Range(0f, 1f)]
    private float _husbandHeavyMultiplier = 0.45f;

    [Header("Safe Drop")]
    [SerializeField]
    private string _carriedLayerName = "CarriedItem";

    [SerializeField]
    private LayerMask _blockMask = ~0;

    [SerializeField]
    private float _castHeight = 1f;

    [SerializeField]
    private float _dropDistance = 1.2f;

    [SerializeField]
    private float _fallbackRadius = 0.6f;

    [SerializeField]
    private LayerMask _floorMask = ~0;

    [SerializeField]
    private float _playerRadius = 0.3f;

    [Tooltip("Jarak barang di atas lantai saat diletakkan.")]
    [SerializeField]
    private float _dropLift = 0.05f;

    private readonly Collider[] _overlaps = new Collider[OverlapBufferSize];

    private PlayerMovementController _movement;
    private PlayerStaminaController _stamina;
    private Rigidbody _current;
    private Transform[] _parts;
    private int[] _originalLayers;
    private int _carriedLayer;

    public event Action<Rigidbody> HelpNeeded;
    public event Action OnItemGrabbed;
    public event Action OnItemDropped;

    public Rigidbody Current => _current;
    public bool IsCarrying => _current != null;

    private void Awake()
    {
        _movement = GetComponent<PlayerMovementController>();
        _stamina = GetComponent<PlayerStaminaController>();
        _carriedLayer = LayerMask.NameToLayer(_carriedLayerName);

        if (_carriedLayer < 0)
        {
            Debug.LogError($"Layer '{_carriedLayerName}' belum dibuat.", this);
            enabled = false;
            return;
        }

        Physics.IgnoreLayerCollision(_carriedLayer, gameObject.layer);
        int ignored = (1 << _carriedLayer) | (1 << gameObject.layer);
        _blockMask = _blockMask.value & ~ignored;
        _floorMask = _floorMask.value & ~ignored;
    }

    private void SetGrabbedCollision(Rigidbody item)
    {
        // Disable collision dengan semua layer
        item.includeLayers = new LayerMask();
        // item.excludeLayers = ~0;
    }

    private void SetReleasedCollision(Rigidbody item)
    {
        item.includeLayers = LayerMask.GetMask("Player");
        // item.excludeLayers = ~LayerMask.GetMask("Player");
    }

    public bool TryPickUp(Rigidbody item)
    {
        if (!enabled || IsCarrying || item == null || item.isKinematic)
            return false;
        if (item.GetComponent<DropZoneLock>() != null)
            return false; // SYS-08: furnitur terkunci

        Weight weight = GetWeight(item);

        var visualizer = item.GetComponent<DropZone>();
        if (visualizer != null)
        {
            Debug.Log("Dapet viuslaisai object");
            visualizer.SetViewVisualizerObject(true);
        }

        if (weight == Weight.Heavy && !_movement.IsHusband)
        {
            HelpNeeded?.Invoke(item);
            return false;
        }

        Transform socket = weight == Weight.Light ? _handSocket : _carryPivot;
        if (socket == null)
        {
            Debug.LogWarning("Socket belum diisi di Inspector.", this);
            return false;
        }

        // turn off layer
        SetGrabbedCollision(item);

        Attach(item, socket);
        ApplyWeightRules(weight);
        OnItemGrabbed?.Invoke();

        return true;
    }

    public bool TryDrop()
    {
        if (!IsCarrying)
            return false;

        // Tidak ada ruang aman -> barang tetap dipegang.
        if (!TryFindDropPose(_current, out Vector3 point, out Quaternion upright))
            return false;

        Rigidbody item = Detach();

        SetReleasedCollision(item);

        var visualizer = item.GetComponent<DropZone>();
        if (visualizer != null)
        {
            Debug.Log("Dapet visulaisai object");
            visualizer.SetViewVisualizerObject(false);
        }

        item.transform.SetPositionAndRotation(point, upright);

        // SYS-07: jika jatuh di atas drop-zone valid, snap + kunci (SYS-08).
        if (DropZoneManager.Instance != null)
            DropZoneManager.Instance.TrySnap(item);

        OnItemDropped?.Invoke();
        return true;
    }

    public Rigidbody Detach()
    {
        Rigidbody item = _current;
        if (item == null)
            return null;

        _current = null;
        ItemLandingVFX landingVFX = item.GetComponent<ItemLandingVFX>();

        if (landingVFX != null)
            landingVFX.OnDropped();
        item.transform.SetParent(null, true);
        item.isKinematic = false;

        for (int i = 0; i < _parts.Length; i++)
        {
            _parts[i].gameObject.layer = _originalLayers[i];
        }

        _movement.SpeedMultiplier = 1f;
        _stamina.DashBlocked = false;

        return item;
    }

    private void Attach(Rigidbody item, Transform socket)
    {
        _current = item;
        ItemLandingVFX landingVFX = item.GetComponent<ItemLandingVFX>();

        if (landingVFX != null)
            landingVFX.OnPickedUp();
        _parts = item.GetComponentsInChildren<Transform>(true);
        _originalLayers = new int[_parts.Length];

        item.linearVelocity = Vector3.zero;
        item.angularVelocity = Vector3.zero;
        item.isKinematic = true;

        for (int i = 0; i < _parts.Length; i++)
        {
            _originalLayers[i] = _parts[i].gameObject.layer;
            _parts[i].gameObject.layer = _carriedLayer;
        }

        item.transform.SetParent(socket, false);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;
    }

    private Weight GetWeight(Rigidbody item)
    {
        if (item.CompareTag(_heavyTag))
            return Weight.Heavy;
        if (item.CompareTag(_mediumTag))
            return Weight.Medium;

        return Weight.Light;
    }

    private void ApplyWeightRules(Weight weight)
    {
        float multiplier = 1f;

        if (weight == Weight.Medium && !_movement.IsHusband)
        {
            multiplier = _wifeMediumMultiplier;
        }
        else if (weight == Weight.Heavy)
        {
            multiplier = _husbandHeavyMultiplier;
        }

        _movement.SpeedMultiplier = multiplier;
        _stamina.DashBlocked = weight == Weight.Heavy;
    }

    // CCC-17: depan dulu, lalu titik terdekat di sekeliling pemain. Gagal semua -> false.
    private bool TryFindDropPose(Rigidbody item, out Vector3 position, out Quaternion rotation)
    {
        Bounds shape = GetShape(item);
        rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

        for (int i = 0; i < DropAngles.Length; i++)
        {
            Vector3 direction = Quaternion.Euler(0f, DropAngles[i], 0f) * transform.forward;
            direction.y = 0f;
            direction.Normalize();

            // Jarak minimum supaya barang tidak menimpa badan pemain.
            Vector3 local = Quaternion.Inverse(rotation) * direction;
            float itemReach = Mathf.Abs(local.x) * shape.extents.x + Mathf.Abs(local.z) * shape.extents.z;
            float preferred = i == 0 ? _dropDistance : _fallbackRadius;
            float distance = Mathf.Max(preferred, _playerRadius + itemReach + DropGap);

            if (TryPlaceAt(transform.position + direction * distance, shape, rotation, out position))
                return true;
        }

        position = default;
        return false;
    }

    private bool TryPlaceAt(Vector3 spot, Bounds shape, Quaternion rotation, out Vector3 position)
    {
        position = default;
        Vector3 rayOrigin = new Vector3(spot.x, transform.position.y + _castHeight, spot.z);

        if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit floor, _castHeight + FloorSearchDepth,
                _floorMask, QueryTriggerInteraction.Ignore))
            return false;

        Vector3 center = floor.point + Vector3.up * (shape.extents.y + _dropLift);
        Vector3 chest = transform.position + Vector3.up * _castHeight;

        // Jangan menaruh barang di balik dinding.
        if (Physics.Linecast(chest, center, _blockMask, QueryTriggerInteraction.Ignore))
            return false;

        // Layer pemain ikut dicek supaya tidak menimpa pasangan.
        int count = Physics.OverlapBoxNonAlloc(center, shape.extents * 0.95f, _overlaps, rotation,
            _blockMask | (1 << gameObject.layer), QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            if (!_overlaps[i].transform.IsChildOf(transform))
                return false;
        }

        position = center - rotation * shape.center;
        return true;
    }

    // Kotak pembungkus barang relatif terhadap pivot, tanpa rotasi (satuan world).
    private static Bounds GetShape(Rigidbody item)
    {
        Quaternion unrotate = Quaternion.Inverse(item.transform.rotation);
        Vector3 pivot = item.transform.position;
        Bounds shape = default;
        bool found = false;

        foreach (Collider collider in item.GetComponentsInChildren<Collider>())
        {
            if (collider.isTrigger || !collider.enabled)
                continue;

            Bounds local = GetLocalBounds(collider);

            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 sign = new Vector3(
                    (corner & 1) == 0 ? -1f : 1f,
                    (corner & 2) == 0 ? -1f : 1f,
                    (corner & 4) == 0 ? -1f : 1f);
                Vector3 world = collider.transform.TransformPoint(
                    local.center + Vector3.Scale(local.extents, sign));
                Vector3 point = unrotate * (world - pivot);

                if (found)
                {
                    shape.Encapsulate(point);
                }
                else
                {
                    shape = new Bounds(point, Vector3.zero);
                    found = true;
                }
            }
        }

        return found ? shape : new Bounds(Vector3.zero, Vector3.one * (DefaultRadius * 2f));
    }

    private static Bounds GetLocalBounds(Collider collider)
    {
        switch (collider)
        {
            case BoxCollider box:
                return new Bounds(box.center, box.size);
            case SphereCollider sphere:
                return new Bounds(sphere.center, Vector3.one * (sphere.radius * 2f));
            case CapsuleCollider capsule:
                Vector3 size = Vector3.one * (capsule.radius * 2f);
                size[capsule.direction] = Mathf.Max(capsule.height, capsule.radius * 2f);
                return new Bounds(capsule.center, size);
            case MeshCollider mesh when mesh.sharedMesh != null:
                return mesh.sharedMesh.bounds;
            default:
                return new Bounds(Vector3.zero, Vector3.one * (DefaultRadius * 2f));
        }
    }
}