using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;

namespace PortalMaps
{
    public interface IPortal
    {
        string Name { get; }
        City City { get; }
        void AddConnection(IPortal portal, int cost);
        (List<IPortal> trace, int cost)? GetWayTo(City endPoint);
    }

    public partial class City
    {
        private class Portal : IPortal
        {
            public override string ToString()
            {
                return _name;
            }
            private string _name = "";
            private City _city = null!;
            private Dictionary<Portal, int> _connections = new();
            public Portal(string name, City city)
            {
                Name = name;
                City = city;
            }
            public string Name { get => _name; private set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("InvalidName") : value; }
            public City City { get => _city; private set => _city = value ?? throw new ArgumentNullException(); }
            public IReadOnlyDictionary<Portal, int> Connections { get => _connections; }


            public void AddConnection(IPortal portal, int cost)
            {
                ArgumentNullException.ThrowIfNull(portal);
                if (portal is not Portal target) throw new ArgumentException("Invalid portal");

                if (cost < 0) throw new ArgumentException("Invalid cost");
                if (_connections.ContainsKey(target)) throw new ArgumentException("Connection already exists");

                _connections.TryAdd(target, cost);
            }


            public (List<IPortal> trace, int cost)? GetWayTo(City endPoint)
            {
                ArgumentNullException.ThrowIfNull(endPoint);

                var result = GetWayTo((new List<Portal> { this }, 0), endPoint);
                return result is null
                    ? null
                    : (result.Value.trace.ConvertAll<IPortal>(p => p),
                       result.Value.cost);
            }


            private (List<Portal> trace, int cost)? GetWayTo(
                (List<Portal> trace, int cost) state,
                City endPoint)
            {
                // Достигли нужного города
                if (City == endPoint)
                    return state;

                (List<Portal> trace, int cost)? best = null;

                foreach (var connection in _connections)
                {
                    // Защита от циклических маршрутов
                    if (state.trace.Contains(connection.Key))
                        continue;

                    // Создаём независимое состояние ветви
                    var nextState = (
                        trace: new List<Portal>(state.trace),
                        cost: state.cost + connection.Value
                    );

                    if (nextState.cost < 0) throw new OverflowException("Cost overflow"); 

                    nextState.trace.Add(connection.Key);

                    // Исследуем маршрут
                    var result = connection.Key.GetWayTo(nextState, endPoint);

                    // Сравниваем с лучшим найденным маршрутом
                    if (result is not null &&
                        (best is null || result.Value.cost < best.Value.cost))
                    {
                        best = result;
                    }
                }

                return best;
            }
        }
    }
}
