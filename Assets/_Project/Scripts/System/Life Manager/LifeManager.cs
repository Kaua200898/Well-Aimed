using System;
using UnityEngine;

namespace FPS
{
    [System.Serializable]
    public class LifeManager
    {
        #region UNITY INSPECTOR FIELDS

        // ============================================================================================
        //  UNITY INSPECTOR FIELDS
        // ============================================================================================

        [Header("Life Manager Parameters")]

        [Min(1)]
        [SerializeField]
        private int _maximumLivesAmount = 99;

        [Min(1)]
        [SerializeField]
        private int _startingLivesAmount = 5;

        [SerializeField]
        private bool _hasInfiniteLives = false;

        #endregion

        #region PRIVATE MEMBERS

        // ============================================================================================
        //  PRIVATE MEMBERS
        // ============================================================================================

        private int _currentLivesAmount = 0;

        #endregion

        #region PUBLIC MEMBERS

        // ============================================================================================
        //  PUBLIC MEMBERS
        // ============================================================================================

        public int? MaximumLivesAmount => (_hasInfiniteLives == true) ? null : _maximumLivesAmount;

        public int? StartingLivesAmount => (_hasInfiniteLives == true) ? null : _startingLivesAmount;

        public int? CurrentLivesAmount => (_hasInfiniteLives == true) ? null : _currentLivesAmount;

        public bool HasLifesRemaining => (_hasInfiniteLives || _currentLivesAmount > 0);

        public bool IsGameOver => (_hasInfiniteLives == false && _currentLivesAmount <= 0);

        public event Action<int, int> OnLivesChanged;

        public event Action<int> OnLivesGained;

        public event Action<int> OnLivesLost;

        public event Action OnLivesReset;

        public event Action OnGameOver;

        #endregion

        #region PUBLIC METHODS

        // ============================================================================================
        //  PUBLIC METHODS
        // ============================================================================================

        public void Initialize()
        {
            _currentLivesAmount = _startingLivesAmount;
        }

        public void GainLives(int lifeAmount)
        {
            if (_hasInfiniteLives == false && _currentLivesAmount > 0 && _currentLivesAmount < MaximumLivesAmount)
            {
                int oldLivesAmount = _currentLivesAmount;

                int gainedLives = ((_currentLivesAmount + lifeAmount) > _maximumLivesAmount) ? (_maximumLivesAmount - _currentLivesAmount) : lifeAmount;

                _currentLivesAmount += gainedLives;

                OnLivesChanged?.Invoke(_currentLivesAmount, oldLivesAmount);

                OnLivesGained?.Invoke(gainedLives);
            }
        }

        public void LoseLives(int lifeAmount)
        {
            if (_hasInfiniteLives == false && _currentLivesAmount > 0 && lifeAmount > 0)
            {
                int oldLivesAmount = _currentLivesAmount;

                int lostLives = (_currentLivesAmount >= lifeAmount) ? lifeAmount : _currentLivesAmount;

                _currentLivesAmount = Math.Clamp(_currentLivesAmount - lifeAmount, 0, _maximumLivesAmount);

                OnLivesChanged?.Invoke(_currentLivesAmount, oldLivesAmount);

                OnLivesLost?.Invoke(lostLives);

                if (_currentLivesAmount == 0)
                {
                    GameOver();
                }
            }
        }

        public void ResetLives()
        {
            if (_hasInfiniteLives == false)
            {
                int oldLivesAmount = _currentLivesAmount;

                _currentLivesAmount = _startingLivesAmount;

                OnLivesChanged?.Invoke(_currentLivesAmount, oldLivesAmount);

                OnLivesReset?.Invoke();
            }
        }

        public void GameOver()
        {
            if (_hasInfiniteLives == false)
            {
                if (_currentLivesAmount > 0)
                {
                    int oldLives = _currentLivesAmount;

                    _currentLivesAmount = 0;

                    OnLivesChanged?.Invoke(_currentLivesAmount, oldLives);
                }

                OnGameOver?.Invoke();
            }
        }

        #endregion
    }
}
