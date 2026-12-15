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
        public IPortal DefaulPortal { get => Portals.Count > 0 ? Portals[0] : throw new InvalidOperationException("City has no portals"); }
        public City(string name, bool withPortal = false)
        {
            Name = name;
            if (withPortal)
            {
                var portal = new Portal($"Portal_{name}", this);
                _portals.Add(portal);
            }
        }

        public void AddPortal(string portalName)
        {
            var portal = new Portal(portalName, this);

            _portals.Add(portal);
        }

        public (List<IPortal> trace, int cost)? GetWayTo(City endPoint)
        {
            ArgumentNullException.ThrowIfNull(endPoint);
            if (Portals.Count == 0) throw new InvalidOperationException("City has no portals");

            var result = Portals[0].GetWayTo(endPoint);
            return result is null
                ? null
                : (result.Value.trace.ConvertAll<IPortal>(p => p),
                   result.Value.cost);
        }
    }
}
