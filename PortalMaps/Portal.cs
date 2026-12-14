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
        public Portal(string name)
        {
            Name = name;
        }
        public string Name { get => _name; set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("InvalidName") : value; }
        public City City { get => _city; set => _city = value ?? throw new ArgumentNullException(); }
        public IReadOnlyDictionary<Portal, int> Connections { get => _connections; }
        public void Detach()
        {
            if (City is not null) City.DetachPortal(this);
        }
        public void AddConnection(Portal portal, int cost)
        {
            ArgumentNullException.ThrowIfNull(portal);
            ArgumentNullException.ThrowIfNull(cost);

            if (cost < 0) throw new ArgumentException("Invalid cost");

            _connections.TryAdd(portal, cost);
        }
        public List<Portal> WayTo(Portal endPoint) => WayTo(new List<Portal>(), endPoint);
        public List<Portal> WayTo(List<Portal> trace, Portal endPoint)
        {
            if (endPoint is null) throw new ArgumentNullException();
            if (endPoint == this) throw new ArgumentException("End point is the same as start point");

            if (_connections.ContainsKey(endPoint)) trace.Add(endPoint);
            else
            {
                foreach (var connection in _connections)
                {
                    connection.Key.WayTo(trace, endPoint);
                    if (trace.Last() == endPoint) break;
                    else
                    {
                        int index = trace.IndexOf(connection.Key);
                        if (index >= 0) trace.RemoveRange(index, trace.Count - index);
                    }
                }
            }

            return trace;
        }
    }

    public class City
    {
        private string _name = "";
        private List<Portal> _portals = new();
        public City(string name)
        {
            Name = name;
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
