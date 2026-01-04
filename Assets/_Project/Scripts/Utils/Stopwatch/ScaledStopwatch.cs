
using System;
using UnityEngine;

namespace LuaMeister.Stopwatch
{
    /// <summary>
    /// Simple stopwatch that accumulates time from a given start point.
    /// Exposes simple control and formatting functions. 
    /// 
    /// </summary>
    [Serializable]
    public class ScaledStopwatch
    {
        public string FormattedTime => FormatTime(ElapsedTime);

        public float ElapsedTime { get
            {
                if (_active)
                    return _accumulatedTime + (Time.time - _startTime);
                else
                    return _accumulatedTime;
            } }

        private float _startTime; // Holds the time stamp at which the stopwatch was started.
        private float _accumulatedTime; // The total time accumulated by this stopwatch.
        private bool _active;

        public void Start()
        {
            if (_active) 
                return;
            
            _startTime = Time.time;
            _active = true;
        }

        /// <summary>
        /// Stops the stopwatch. Can be restarted with a Start() call.
        /// </summary>
        public void Stop()
        {
            _accumulatedTime = Time.time - _startTime;
            _active = false;
        }

        /// <summary>
        /// Resets the stopwatch states.
        /// </summary>
        public void Reset()
        {
            _accumulatedTime = 0f;
            _active = false;
        }

        /// <summary>
        /// Resets the stopwatch and restarts it.
        /// </summary>
        public void Restart()
        {
            _accumulatedTime = 0f;
            _startTime = Time.time;
            _active = true;
        }

        /// <summary>
        /// Formats the given time in m1:ss2:ms3.
        /// </summary>
        /// <param name="elapsedTime">The elapsed time to format.</param>
        /// <returns>The formatted time in the form of m1:ss2:ms3. </returns>
        public static string FormatTime(float elapsedTime)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);
            int ms = Mathf.FloorToInt(elapsedTime * 1000f % 1000f);

            return string.Format("{0}:{1:00}:{2:000}", minutes, seconds, ms);
        }
    }
}