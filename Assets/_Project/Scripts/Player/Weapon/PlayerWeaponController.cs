using System;
using System.Collections;
using UnityEngine;

namespace FPS
{ 
    [RequireComponent(typeof(FPS.PlayerInputController))]
    public class PlayerWeaponController : MonoBehaviour
    {
        #region UNITY INSPECTOR FIELDS

        // ============================================================================================
        //  UNITY INSPECTOR FIELDS
        // ============================================================================================

        [Header("Weapon Parameters")]

        [SerializeField]
        private bool _weaponEquipped = true;

        public Transform RaycastAnchorReference;

        [Min(0.1f)]
        public float WeaponRange = 200.0f;

        [Min(0.1f)]
        public float WeaponDamage = 25.0f;

        [Min(0.0f)]
        public float WeaponKnockbackForce = 1.0f;

        [Min(0.1f)]
        public float WeaponFireRate = 10.0f;

        [Min(0.1f)]
        public float WeaponReloadTime = 2.0f;

        [Min(0)]
        public int WeaponStartingAmmo = 27;

        [Min(0)]
        public int WeaponMaximumAmmo = 27;

        [Min(1)]
        public int WeaponMagazineSize = 9;

        [Header("Penetration Parameters")]

        public bool EnablePenetration = false;

        [Min(1)]
        public int MaximumPenetrationTargets = 1;

        [Header("Target Detection")]

        public string TargetTag = string.Empty;

        public LayerMask TargetLayerMask = -1;

        [Header("Flashlight Parameters")]

        [SerializeField]
        private bool _flashlightEquipped = false;

        [SerializeField]
        private bool _flashlightOn = false;

        #endregion

        #region PRIVATE MEMBERS

        // ============================================================================================
        //  PRIVATE MEMBERS
        // ============================================================================================

        private FPS.PlayerInputController _inputController;

        private int _currentAmmo = 0;

        private int _currentMagazineAmmo = 0;

        private bool _isReloading = false;

        private float _lastShootTime = -999.0f;

        #endregion

        #region PUBLIC MEMBERS

        // ============================================================================================
        //  PUBLIC MEMBERS
        // ============================================================================================

        public int CurrentAmmo => _currentAmmo;

        public int CurrentMagazineAmmo => _currentMagazineAmmo;

        public bool IsReloading => _isReloading;

        public bool IsWeaponEquipped => _weaponEquipped;

        public bool IsFlashlightEquipped => _flashlightEquipped;

        public bool IsFlashlightOn => _flashlightOn;

        public event Action OnWeaponEquip;

        public event Action OnWeaponUnequip;

        public event Action OnFlashlightEquip;

        public event Action OnFlashlightUnequip;

        public event Action OnFlashlightOn;

        public event Action OnFlashlightOff;

        public event Action OnShoot;

        public event Action OnEmptyClick;

        public event Action OnReloadStart;

        public event Action OnReloadEnd;

        public event Action<int, int> OnAmmoChange;

        #endregion

        #region PUBLIC METHODS

        // ============================================================================================
        //  PUBLIC METHODS
        // ============================================================================================

        public void SetWeaponEquipped(bool equipped)
        {
            if (_weaponEquipped != equipped)
            {
                if (equipped == false)
                {
                    if (_isReloading == true)
                    {
                        StopAllCoroutines();

                        _isReloading = false;
                    }
                }

                _weaponEquipped = equipped;

                if (_weaponEquipped == true)
                {
                    OnWeaponEquip?.Invoke();
                }
                else
                {
                    OnWeaponUnequip?.Invoke();
                }
            }
        }

        public void SetFlashlightEquipped(bool equipped)
        {
            if (_flashlightEquipped != equipped)
            {
                _flashlightEquipped = equipped;

                if (_flashlightEquipped == true)
                {
                    OnFlashlightEquip?.Invoke();
                }
                else
                {
                    SetFlashlightOn(false);

                    OnFlashlightUnequip?.Invoke();
                }
            }
        }

        public void SetFlashlightOn(bool on)
        {
            if (_flashlightEquipped == false)
            {
                on = false;
            }

            if (_flashlightOn != on)
            {
                _flashlightOn = on;

                if (_flashlightOn == true)
                {
                    OnFlashlightOn?.Invoke();
                }
                else
                {
                    OnFlashlightOff?.Invoke();
                }
            }
        }

        public void Shoot()
        {
            if (_weaponEquipped == false)
            {
                return;
            }

            if (_isReloading == true)
            {
                return;
            }

            if (Time.time < _lastShootTime + (1.0f / WeaponFireRate))
            {
                return;
            }

            if (_currentMagazineAmmo <= 0)
            {
                OnEmptyClick?.Invoke();

                return;
            }

            _lastShootTime = Time.time;

            _currentMagazineAmmo--;

            OnAmmoChange?.Invoke(_currentMagazineAmmo, _currentAmmo);

            OnShoot?.Invoke();

            PerformWeaponRaycast();
        }

        public void Reload()
        {
            if (_weaponEquipped == true)
            {
                StartCoroutine(ReloadRoutine());
            }
        }

        public void GiveAmmo(int ammoAmount)
        {
            if (0 < ammoAmount)
            {
                _currentAmmo = Mathf.Clamp(_currentAmmo + ammoAmount, 0, WeaponMaximumAmmo);

                OnAmmoChange?.Invoke(_currentMagazineAmmo, _currentAmmo);
            }
        }

        public void RefillAmmo()
        {
            _currentAmmo = WeaponMaximumAmmo;

            OnAmmoChange?.Invoke(_currentMagazineAmmo, _currentAmmo);
        }

        #endregion

        #region PRIVATE METHODS

        // ============================================================================================
        //  PRIVATE METHODS
        // ============================================================================================

        private void Initialize()
        {
            _currentMagazineAmmo = Mathf.Min(WeaponMagazineSize, WeaponStartingAmmo);

            _currentAmmo = Mathf.Clamp(WeaponStartingAmmo - _currentMagazineAmmo, 0, WeaponMaximumAmmo);

            OnAmmoChange?.Invoke(_currentMagazineAmmo, _currentAmmo);
        }

        private void PerformWeaponRaycast()
        {
            if (RaycastAnchorReference == null)
            {
                return;
            }

            Vector3 origin = RaycastAnchorReference.position;

            Vector3 direction = RaycastAnchorReference.forward;

            if (EnablePenetration == false)
            {
                if (Physics.Raycast(origin, direction, out RaycastHit hit, WeaponRange, TargetLayerMask))
                {
                    ApplyDamage(hit);
                }
            }
            else
            {
                RaycastHit[] hits = Physics.RaycastAll(origin, direction, WeaponRange, TargetLayerMask);

                Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

                int penetrationCount = 0;

                foreach (RaycastHit hit in hits)
                {
                    if (ApplyDamage(hit) == true)
                    {
                        penetrationCount++;

                        if (penetrationCount >= MaximumPenetrationTargets)
                        {
                            break;
                        }
                    }
                }
            }
        }

        private bool ApplyDamage(RaycastHit hit)
        {
            if (string.IsNullOrEmpty(TargetTag) == false)
            {
                if (hit.collider.CompareTag(TargetTag) == false)
                {
                    return false;
                }
            }

            FPS.HealthSystem healthSystem = hit.collider.GetComponentInParent<FPS.HealthSystem>();

            if (healthSystem == null)
            {
                return false;
            }

            FPS.DamageData damageData = new FPS.DamageData
            {
                Value = WeaponDamage,
                Knockback = WeaponKnockbackForce,
                Direction = RaycastAnchorReference.forward,
                Point = hit.point,
                Source = gameObject
            };

            healthSystem.Damage(damageData);

            return true;
        }

        private IEnumerator ReloadRoutine()
        {
            if (_isReloading == true)
            {
                yield break;
            }

            if (_currentAmmo <= 0)
            {
                yield break;
            }

            if (_currentMagazineAmmo >= WeaponMagazineSize)
            {
                yield break;
            }

            _isReloading = true;

            OnReloadStart?.Invoke();

            yield return new WaitForSeconds(WeaponReloadTime);

            int requiredAmmo = WeaponMagazineSize - _currentMagazineAmmo;

            int ammoToLoad = Mathf.Min(requiredAmmo, _currentAmmo);

            _currentMagazineAmmo += ammoToLoad;

            _currentAmmo -= ammoToLoad;

            OnAmmoChange?.Invoke(_currentMagazineAmmo, _currentAmmo);

            _isReloading = false;

            OnReloadEnd?.Invoke();
        }

        private void HandleFirePressed()
        {
            Shoot();
        }

        private void HandleReloadPressed()
        {
            Reload();
        }

        private void HandleFlashlightPressed()
        {
            if (_flashlightEquipped == true)
            {
                SetFlashlightOn(!_flashlightOn);
            }
        }

        #endregion

        #region UNITY MONOBEHAVIOUR METHODS

        // ============================================================================================
        //  UNITY MONOBEHAVIOUR METHODS
        // ============================================================================================

        private void Awake()
        {
            _inputController = GetComponent<FPS.PlayerInputController>();

            Initialize();
        }

        private void OnEnable()
        {
            if (_inputController != null)
            {
                _inputController.FirePressed += HandleFirePressed;

                _inputController.ReloadPressed += HandleReloadPressed;

                _inputController.FlashlightPressed += HandleFlashlightPressed;
            }
        }

        private void OnDisable()
        {
            if (_inputController != null)
            {
                _inputController.FirePressed -= HandleFirePressed;

                _inputController.ReloadPressed -= HandleReloadPressed;

                _inputController.FlashlightPressed -= HandleFlashlightPressed;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (RaycastAnchorReference != null)
            {
                Vector3 origin = RaycastAnchorReference.position;
            
                Vector3 direction = RaycastAnchorReference.forward;
            
                Gizmos.color = Color.red;

                if (Physics.Raycast(origin, direction, out RaycastHit hit, WeaponRange, TargetLayerMask))
                {
                    Gizmos.DrawLine(origin, hit.point);
                
                    Gizmos.DrawSphere(hit.point, 0.05f);
                }
                else
                {
                    Gizmos.DrawLine(origin, origin + direction * WeaponRange);
                
                    Gizmos.DrawSphere(origin + direction * WeaponRange, 0.05f);
                }
            }
        }

        #endregion
    }
}
