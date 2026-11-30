// BreakableWindow.cs — Kaca pecah hanya saat player sedang air dash.
// Fitur: nonaktifkan kaca utuh, aktifkan parent serpihan, beri impulse keluar dari titik kontak.
using UnityEngine;

namespace Gimersia.System
{
    public class BreakableWindow : MonoBehaviour
    {
        [SerializeField] private GameObject _solidGlass;
        [SerializeField] private Transform _shardRoot;
        [SerializeField] private float _impulse = 5f;
        [SerializeField] private float _torque = 4f;
        [SerializeField] private float _upwardBias = 0.35f;

        private bool _broken;

        public bool IsBroken => _broken;

        public void Break(Vector3 impactPoint)
        {
            if (_broken) return;
            _broken = true;

            if (_solidGlass != null) _solidGlass.SetActive(false);
            if (_shardRoot == null) return;

            _shardRoot.gameObject.SetActive(true);
            Rigidbody[] shards = _shardRoot.GetComponentsInChildren<Rigidbody>(true);
            Vector3 center = _shardRoot.position;

            for (int i = 0; i < shards.Length; i++)
            {
                Rigidbody shard = shards[i];
                Vector3 away = shard.position - center;
                if (away.sqrMagnitude < 0.0001f)
                    away = (shard.position - impactPoint).normalized;
                away.y += _upwardBias;
                away.Normalize();

                shard.isKinematic = false;
                shard.WakeUp();
                shard.AddForce(away * _impulse, ForceMode.VelocityChange);
                shard.AddTorque(Random.insideUnitSphere * _torque, ForceMode.VelocityChange);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_broken) return;

            PlayerStaminaController stamina = collision.collider.GetComponentInParent<PlayerStaminaController>();
            if (stamina == null || !stamina.IsDashing) return;

            Break(collision.GetContact(0).point);
        }
    }
}
