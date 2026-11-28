using UnityEngine;

namespace FPS
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(PlayerMovementController))]
    [RequireComponent(typeof(PlayerWeaponController))]
    public class PlayerAnimationController : MonoBehaviour
    {
        #region UNITY INSPECTOR FIELDS

        // ============================================================================================
        //  UNITY INSPECTOR FIELDS
        // ============================================================================================

        [Header("Locomotion Animation")]

        [Min(0.1f)]
        [SerializeField]
        private float _walkAnimationSpeed = 0.50f;

        [SerializeField]
        [Min(0.2f)]
        private float _sprintAnimationSpeed = 1.0f;

        [Min(0.0f)]
        [SerializeField]
        private float _speedBlendRate = 10.0f;

        #endregion

        #region PRIVATE MEMBERS

        // ============================================================================================
        //  PRIVATE MEMBERS
        // ============================================================================================

        private Animator _animatorComponent;

        private PlayerMovementController _movementControllerComponent;

        private PlayerWeaponController _weaponControllerComponent;

        #endregion

        #region PRIVATE METHODS

        // ============================================================================================
        //  PRIVATE METHODS
        // ============================================================================================

        private void OnJump()
        {
            _animatorComponent.SetBool("Is Grounded", false);
        }

        private void OnLanding()
        {
            _animatorComponent.SetBool("Is Grounded", true);
        }

        private void OnWeaponEquip()
        {
            _animatorComponent.SetBool("Is Weapon Equipped", true);
        }

        private void OnWeaponUnequip()
        {
            _animatorComponent.SetBool("Is Weapon Equipped", false);
        }

        private void OnWeaponShoot()
        {
            _animatorComponent.SetTrigger("Weapon Shoot");
        }

        private void OnWeaponReload()
        {
            _animatorComponent.SetTrigger("Weapon Reload");
        }

        private void OnFlashlightEquip()
        {
            _animatorComponent.SetBool("Is Flashlight Equipped", true);
        }

        private void OnFlashlightUnequip()
        {
            _animatorComponent.SetBool("Is Flashlight Equipped", false);
        }

        private void OnFlashlightOn()
        {
            _animatorComponent.SetBool("Is Flashlight On", true);
        }

        private void OnFlashlightOff()
        {
            _animatorComponent.SetBool("Is Flashlight On", false);
        }

        private void UpdateHorizontalMovement()
        {
            float targetBlend = 0.0f;

            switch (_movementControllerComponent.MovementState)
            {
                case FPS.EPlayerMovementState.Idle:

                    targetBlend = 0.0f;

                    break;

                case FPS.EPlayerMovementState.Walking:

                    targetBlend = _walkAnimationSpeed;

                    break;

                case FPS.EPlayerMovementState.Sprinting:

                    targetBlend = _sprintAnimationSpeed;

                    break;
            }

            float currentBlend = _animatorComponent.GetFloat("Horizontal Move Speed");

            currentBlend = Mathf.MoveTowards(currentBlend, targetBlend, _speedBlendRate * Time.deltaTime);

            _animatorComponent.SetFloat("Horizontal Move Speed", currentBlend);
        }

        #endregion

        #region UNITY MONOBEHAVIOUR METHODS

        // ============================================================================================
        //  UNITY MONOBEHAVIOUR METHODS
        // ============================================================================================

        private void Awake()
        {
            _animatorComponent = GetComponent<Animator>();

            _movementControllerComponent = GetComponent<PlayerMovementController>();

            _weaponControllerComponent = GetComponent<PlayerWeaponController>();
        }

        private void OnEnable()
        {
            _movementControllerComponent.OnJump += OnJump;
            _movementControllerComponent.OnFall += OnJump;
            _movementControllerComponent.OnLanding += OnLanding;

            _weaponControllerComponent.OnWeaponEquip += OnWeaponEquip;
            _weaponControllerComponent.OnWeaponUnequip += OnWeaponUnequip;

            _weaponControllerComponent.OnShoot += OnWeaponShoot;
            _weaponControllerComponent.OnReloadStart += OnWeaponReload;

            _weaponControllerComponent.OnFlashlightEquip += OnFlashlightEquip;
            _weaponControllerComponent.OnFlashlightUnequip += OnFlashlightUnequip;

            _weaponControllerComponent.OnFlashlightOn += OnFlashlightOn;
            _weaponControllerComponent.OnFlashlightOff += OnFlashlightOff;
        }

        private void OnDisable()
        {
            _movementControllerComponent.OnJump -= OnJump;
            _movementControllerComponent.OnFall -= OnJump;
            _movementControllerComponent.OnLanding -= OnLanding;

            _weaponControllerComponent.OnWeaponEquip -= OnWeaponEquip;
            _weaponControllerComponent.OnWeaponUnequip -= OnWeaponUnequip;

            _weaponControllerComponent.OnShoot -= OnWeaponShoot;
            _weaponControllerComponent.OnReloadStart -= OnWeaponReload;

            _weaponControllerComponent.OnFlashlightEquip -= OnFlashlightEquip;
            _weaponControllerComponent.OnFlashlightUnequip -= OnFlashlightUnequip;

            _weaponControllerComponent.OnFlashlightOn -= OnFlashlightOn;
            _weaponControllerComponent.OnFlashlightOff -= OnFlashlightOff;
        }

        public void Update()
        {
            UpdateHorizontalMovement();
        }

        #endregion
    }
}