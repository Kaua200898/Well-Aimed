using UnityEngine;

namespace FPS
{
    [RequireComponent(typeof(PlayerWeaponController))]
    public class PlayerAudioController : MonoBehaviour
    {
        #region UNITY INSPECTOR FIELDS

        // ============================================================================================
        //  UNITY INSPECTOR FIELDS
        // ============================================================================================

        [Header("Weapon Audio")]

        [SerializeField]
        private AudioSource _weaponAudioSourceReference;

        [SerializeField]
        private AudioClip _weaponShootClip;

        [SerializeField]
        private AudioClip _weaponReloadClip;

        [SerializeField]
        private AudioClip _weaponEmptyClickClip;

        [Header("Flashlight Audio")]

        [SerializeField]
        private AudioSource _flashlightAudioSourceReference;

        [SerializeField]
        private AudioClip _flashlightEquipClip;

        [SerializeField]
        private AudioClip _flashlightUnequipClip;

        #endregion

        #region PRIVATE MEMBERS

        // ============================================================================================
        //  PRIVATE MEMBERS
        // ============================================================================================

        private PlayerWeaponController _weaponControllerComponent;

        #endregion

        #region PRIVATE METHODS

        // ============================================================================================
        //  PRIVATE METHODS
        // ============================================================================================

        private void OnWeaponShoot()
        {
            if (_weaponAudioSourceReference != null && _weaponShootClip != null)
            {
                _weaponAudioSourceReference.clip = _weaponShootClip;

                _weaponAudioSourceReference.Play();
            }
        }

        private void OnWeaponReload()
        {
            if (_weaponAudioSourceReference != null && _weaponReloadClip != null)
            {
                _weaponAudioSourceReference.clip = _weaponReloadClip;

                _weaponAudioSourceReference.Play();
            }
        }

        private void OnWeaponEmptyClick()
        {
            if (_weaponAudioSourceReference != null && _weaponEmptyClickClip != null)
            {
                _weaponAudioSourceReference.clip = _weaponEmptyClickClip;

                _weaponAudioSourceReference.Play();
            }
        }

        private void OnFlashlightOn()
        {
            if (_flashlightAudioSourceReference != null && _flashlightEquipClip != null)
            {
                _flashlightAudioSourceReference.clip = _flashlightEquipClip;

                _flashlightAudioSourceReference.Play();
            }
        }

        private void OnFlashlightOff()
        {
            if (_flashlightAudioSourceReference != null && _flashlightUnequipClip != null)
            {
                _flashlightAudioSourceReference.clip = _flashlightUnequipClip;

                _flashlightAudioSourceReference.Play();
            }
        }

        #endregion

        #region UNITY MONOBEHAVIOUR METHODS

        // ============================================================================================
        //  UNITY MONOBEHAVIOUR METHODS
        // ============================================================================================

        private void Awake()
        {
            _weaponControllerComponent = GetComponent<PlayerWeaponController>();
        }

        private void OnEnable()
        {
            if (_weaponAudioSourceReference != null)
            {
                _weaponControllerComponent.OnShoot += OnWeaponShoot;

                _weaponControllerComponent.OnReloadStart += OnWeaponReload;

                _weaponControllerComponent.OnEmptyClick += OnWeaponEmptyClick;
            }

            if (_flashlightAudioSourceReference != null)
            {
                _weaponControllerComponent.OnFlashlightOn += OnFlashlightOn;

                _weaponControllerComponent.OnFlashlightOff += OnFlashlightOff;
            }
        }

        private void OnDisable()
        {
            if (_weaponAudioSourceReference != null)
            {
                _weaponControllerComponent.OnShoot -= OnWeaponShoot;

                _weaponControllerComponent.OnReloadStart -= OnWeaponReload;

                _weaponControllerComponent.OnEmptyClick -= OnWeaponEmptyClick;
            }

            if (_flashlightAudioSourceReference != null)
            {
                _weaponControllerComponent.OnFlashlightOn -= OnFlashlightOn;

                _weaponControllerComponent.OnFlashlightOff -= OnFlashlightOff;
            }
        }

        #endregion
    }
}
