using System;
using System.Collections.Generic;

namespace Gene.Core
{
    /// <summary>Typed event bus. Register one instance in <see cref="Services"/>.</summary>
    public sealed class EventBus
    {
        private sealed class Channel<T> where T : struct
        {
            public readonly List<Action<T>> Handlers = new();
            public int RaiseDepth;
            public bool HasRemoved;
        }

        private readonly Dictionary<Type, object> _channels = new();

        public void Subscribe<T>(Action<T> handler) where T : struct
        {
            if (!_channels.TryGetValue(typeof(T), out var channel))
            {
                channel = new Channel<T>();
                _channels.Add(typeof(T), channel);
            }
            ((Channel<T>)channel).Handlers.Add(handler);
        }

        public void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            if (!_channels.TryGetValue(typeof(T), out var obj)) return;
            var channel = (Channel<T>)obj;
            var index = channel.Handlers.IndexOf(handler);
            if (index < 0) return;

            if (channel.RaiseDepth > 0)
            {
                // Mid-raise: null the slot so indices stay valid; compacted when the raise ends.
                channel.Handlers[index] = null;
                channel.HasRemoved = true;
            }
            else
            {
                channel.Handlers.RemoveAt(index);
            }
        }

        public void Raise<T>(T evt) where T : struct
        {
            if (!_channels.TryGetValue(typeof(T), out var obj)) return;
            var channel = (Channel<T>)obj;
            var handlers = channel.Handlers;
            var count = handlers.Count; // handlers added during this raise run from the next one

            channel.RaiseDepth++;
            try
            {
                for (var i = 0; i < count; i++)
                    handlers[i]?.Invoke(evt);
            }
            finally
            {
                if (--channel.RaiseDepth == 0 && channel.HasRemoved)
                {
                    handlers.RemoveAll(h => h == null);
                    channel.HasRemoved = false;
                }
            }
        }
    }
}
