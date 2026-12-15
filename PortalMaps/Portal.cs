using System;
using System.Collections.ObjectModel;
using System.Text;

namespace PortalMaps
{
    //public class World
    //{
    //    private PortalCollection _portals = new();
    //    private  List<City> _citys = new();
    //    public PortalCollection Portals { get => _portals; }
    //    public IReadOnlyList<City> Citys { get => _citys; }

    //}
    //public class PortalCollection : Collection<Portal>
    //{
    //    public void CreatePortal(string name, City city)
    //    {
    //        var portal = new Portal(name);
    //        city.AttachPortal(portal);
    //        Add(portal);
    //    }
    //    protected override void InsertItem(int index, Portal item)
    //    {
    //        ArgumentNullException.ThrowIfNull(item);

    //        if (Contains(item)) throw new ArgumentException("Portal alredy exist");

    //        base.InsertItem(index, item);
    //    }
    //}
    public class Portal
    {
        private string _name = "";
        private City _city = null!;
        private Dictionary<Portal, int> _connections = new();
        public Portal(string name, City city)
        {
            Name = name;
            AttachToCity(city);
        }
        public override string ToString()
        {
            return _name;
        }
        public string Name { get => _name; set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("InvalidName") : value; }
        public City City { get => _city; set => _city = value ?? throw new ArgumentNullException(); }
        public IReadOnlyDictionary<Portal, int> Connections { get => _connections; }
        void AttachToCity(City city)
        {
            ArgumentNullException.ThrowIfNull(city);
            if (City is not null) throw new ArgumentException("This portal is alredy in another city");
            city.AttachPortal(this);
            City = city;
        }
        public void DetachFromCity()
        {
            if (City is not null) City.DetachPortal(this);
        }

        public void AddConnection(Portal portal, int cost)
        {
            ArgumentNullException.ThrowIfNull(portal);
            ArgumentNullException.ThrowIfNull(cost);

            if (cost < 0) throw new ArgumentException("Invalid cost");
            if (_connections.ContainsKey(portal)) throw new ArgumentException("Connection already exists");

            _connections.TryAdd(portal, cost);
        }
        public int GetCostTo(Portal portal)
        {
            ArgumentNullException.ThrowIfNull(portal);
            if (!_connections.ContainsKey(portal)) throw new ArgumentException("This portal is not connected");
            return _connections[portal];
        }
        public (List<Portal> trace, int cost)? GetWayTo(City endPoint)
        {
            ArgumentNullException.ThrowIfNull(endPoint);

            return GetWayTo((new List<Portal> { this }, 0), endPoint);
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

    public class City
    {
        private string _name = "";
        private List<Portal> _portals = new();
        public City(string name, bool withPortal = false)
        {
            Name = name;
            if (withPortal) { var portal = new Portal($"Portal_{name}", this); }
        }
        public override string ToString()
        {
            return _name;
        }
        public string Name { get => _name; set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("InvalidName") : value; }
        public IReadOnlyList<Portal> Portals { get => _portals; }
        public void AttachPortal(Portal portal)
        {
            ArgumentNullException.ThrowIfNull(portal);
            if (portal.City is not null) throw new ArgumentException("This portal is alredy in another city");

            _portals.Add(portal);
        }
        public void DetachPortal(Portal portal)
        {
            _portals.Remove(portal);
        }
    }
}
