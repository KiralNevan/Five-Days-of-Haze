using System;

namespace FiveDaysOfHaze.Core
{
    public sealed class GameClock
    {
        private readonly EventBus _bus;
        private GameConfig _config;
        private float _minuteOfDay;
        private int _lastHour;
        private bool _isRunning;
        private bool _isPaused;
        private bool _shiftEnded;

        public GameClock(EventBus bus, GameConfig config)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
        }

        public int Day { get; private set; }
        public float MinuteOfDay => _minuteOfDay;
        public int Hour => (int)(_minuteOfDay / 60f);
        public int Minute => (int)_minuteOfDay % 60;
        public bool IsRunning => _isRunning && !_isPaused && !_shiftEnded;
        public bool IsPaused => _isPaused;
        public bool IsShiftEnded => _shiftEnded;
        public GameConfig Config => _config;

        public void StartDay(int day, GameConfig config = null)
        {
            if (config != null)
            {
                _config = config;
            }

            Day = day;
            _minuteOfDay = _config.DayStartMinutes;
            _lastHour = Hour;
            _isRunning = true;
            _isPaused = false;
            _shiftEnded = false;
            _bus.Publish(new DayStarted(day));
        }

        public void Tick(float deltaSeconds)
        {
            if (!_isRunning || _isPaused || _shiftEnded || deltaSeconds <= 0f)
            {
                return;
            }

            _minuteOfDay += deltaSeconds * _config.MinutesPerRealSecond;
            if (_minuteOfDay > _config.DayEndMinutes)
            {
                _minuteOfDay = _config.DayEndMinutes;
            }

            var hour = Hour;
            while (_lastHour < hour)
            {
                _lastHour++;
                _bus.Publish(new HourChanged(Day, _lastHour));
            }

            if (_minuteOfDay >= _config.DayEndMinutes)
            {
                _shiftEnded = true;
                _bus.Publish(new ShiftEnded(Day, _config.DayEndMinutes));
                _bus.Publish(new DayEnded(Day));
            }
        }

        public void SetMinuteOfDay(int minute)
        {
            _minuteOfDay = Math.Clamp(minute, _config.DayStartMinutes, _config.DayEndMinutes);
            _lastHour = Hour;
        }

        public void Pause()
        {
            _isPaused = true;
        }

        public void Resume()
        {
            if (!_isPaused)
            {
                return;
            }

            _isPaused = false;
            _bus.Publish(new ClockResumed(Day));
        }

        public void Stop()
        {
            _isRunning = false;
        }
    }
}
