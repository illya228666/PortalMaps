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
        public (List<Portal> trace, int cost) GetWayTo(City endPoint) => GetWayTo((new List<Portal>(), 0), endPoint);
        public (List<Portal> trace, int cost) GetWayTo((List<Portal> trace, int cost) state, City endPoint)
        {
            if (endPoint is null) throw new ArgumentNullException();
            if (this.City == endPoint) throw new ArgumentException("End point is the same as start point");

            //if (_connections.Any(p => p.Key.City == endPoint))
            //{
            //    var finishPortal = _connections.First(p => p.Key.City == endPoint).Key; 
            //    state.trace.Add(finishPortal); 
            //    state.cost += _connections[finishPortal];
            //}
            //else
            //{
                foreach (var connection in _connections)
                {
                    state.trace.Add(connection.Key);
                    state.cost += connection.Value;
                    //var tmpState = connection.Key.GetWayTo(state, endPoint);
                    if (connection.Key.City == endPoint) if (state.cost == 0 || tmpState.cost < state.cost) state = tmpState;
                    else
                    {
                        int index = tmpState.trace.IndexOf(connection.Key);
                        if (index >= 0) tmpState.trace.RemoveRange(index, tmpState.trace.Count - index);
                    }
                }
            //}

            return state;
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
