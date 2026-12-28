using System;
using System.Collections.Generic;

namespace PolyglotQuiz.Simulation
{
    /// <summary>
    /// One direction of a connection that loses some messages and delays the others by a random time, so a later
    /// message can overtake an earlier one.
    /// </summary>
    public sealed class UnreliableLine<T>
    {
        private readonly Random _random;
        private readonly double _loss;
        private readonly TimeSpan _longestDelay;
        private readonly Action<T> _receive;
        private readonly SortedList<(TimeSpan Arrival, int Order), T> _travelling =
            new SortedList<(TimeSpan, int), T>();
        private TimeSpan _now;

        public UnreliableLine(Random random, double loss, TimeSpan longestDelay, Action<T> receive)
        {
            _random = random;
            _loss = loss;
            _longestDelay = longestDelay;
            _receive = receive;
        }

        public int Sent { get; private set; }

        public int Lost { get; private set; }

        public void Send(T message)
        {
            Sent++;

            if (_random.NextDouble() < _loss)
            {
                Lost++;
                return;
            }

            _travelling.Add((_now + (_longestDelay * _random.NextDouble()), Sent), message);
        }

        public void Tick(TimeSpan elapsed)
        {
            _now += elapsed;

            while (_travelling.Count > 0 && _travelling.Keys[0].Arrival <= _now)
            {
                T message = _travelling.Values[0];
                _travelling.RemoveAt(0);
                _receive(message);
            }
        }
    }
}
