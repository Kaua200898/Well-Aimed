using System;
using UnityEngine;

namespace FPS
{
    [Serializable]
    public class ScoreManager
    {
        #region UNITY INSPECTOR FIELDS

        // ============================================================================================
        //  UNITY INSPECTOR FIELDS
        // ============================================================================================

        [Header("Score Manager Parameters")]

        [Min(0)]
        [SerializeField]
        private int _startingScore = 0;

        [SerializeField]
        private bool _clampToZero = true;

        #endregion

        #region PRIVATE MEMBERS

        // ============================================================================================
        //  PRIVATE MEMBERS
        // ============================================================================================

        private int _currentScore = 0;

        #endregion

        #region PUBLIC MEMBERS

        // ============================================================================================
        //  PUBLIC MEMBERS
        // ============================================================================================

        public int StartingScore => _startingScore;

        public int CurrentScore => _currentScore;

        public bool ClampToZero => _clampToZero;

        public event Action<int, int> OnScoreChanged;

        public event Action<int> OnScoreGained;

        public event Action<int> OnScoreLost;

        public event Action OnScoreReset;

        #endregion

        #region PUBLIC METHODS

        // ============================================================================================
        //  PUBLIC METHODS
        // ============================================================================================

        public void Initialize()
        {
            _currentScore = _startingScore;
        }

        public void AddScore(int scoreAmount)
        {
            int oldScore = _currentScore;

            _currentScore += scoreAmount;

            OnScoreChanged?.Invoke(_currentScore, oldScore);

            OnScoreGained?.Invoke(scoreAmount);
        }

        public void RemoveScore(int scoreAmount)
        {
            int oldScore = _currentScore;

            _currentScore -= scoreAmount;

            if (_clampToZero == true)
            {
                _currentScore = Mathf.Max(0, _currentScore);
            }

            int lostScore = oldScore - _currentScore;

            OnScoreChanged?.Invoke(_currentScore, oldScore);

            OnScoreLost?.Invoke(lostScore);
        }

        public void SetScore(int scoreValue)
        {
            int oldScore = _currentScore;

            if (_clampToZero == true)
            {
                _currentScore = Mathf.Max(0, scoreValue);
            }
            else
            {
                _currentScore = scoreValue;
            }

            OnScoreChanged?.Invoke(_currentScore, oldScore);

            int delta = _currentScore - oldScore;

            if (delta > 0)
            {
                OnScoreGained?.Invoke(delta);
            }
            else if (delta < 0)
            {
                OnScoreLost?.Invoke(Mathf.Abs(delta));
            }
        }

        public void ResetScore()
        {
            int oldScore = _currentScore;

            _currentScore = _startingScore;

            OnScoreChanged?.Invoke(_currentScore, oldScore);

            OnScoreReset?.Invoke();
        }

        #endregion
    }
}
