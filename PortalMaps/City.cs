using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortalMaps
{
    public partial class City
    {
        public override string ToString()
        {
            return _name;
        }
        private string _name = "";
        private List<Portal> _portals = new();
        public string Name { get => _name; set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("InvalidName") : value; }
        public IReadOnlyList<IPortal> Portals { get => _portals; }
        public IPortal DefaultPortal { get => Portals.Count > 0 ? Portals[0] : throw new InvalidOperationException("City has no portals"); }
        public City(string name, bool withPortal = false)
        {
            Name = name;
            if (withPortal)
            {
                var portal = new Portal($"Portal_{name}", this);
                _portals.Add(portal);
            }
        }

        public IPortal AddPortal(string portalName)
        {
            var portal = new Portal(portalName, this);

            _portals.Add(portal);
            return portal;  
        }

        public (List<IPortal> trace, int cost)? GetWayTo(City endPoint)
        {
            ArgumentNullException.ThrowIfNull(endPoint);
            if (Portals.Count == 0) throw new InvalidOperationException("City has no portals");

            return Portals[0].GetWayTo(endPoint);
        }
    }
}
