using System;
using System.Collections.Generic;
using System.Text;

namespace PortalMaps
{
    public interface IPortal { };
    class Portal: IPortal
    {
        private string _name = "";
        public required string Name { get => _name; set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("InvalidName") : value; }
    }

    class Sity
    {
        private string _name = "";
        private List<Portal> _portals = new List<IPortal>;
        public required string Name { get => _name; set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("InvalidName") : value; }
        public List<Portal>? Portals { get => _portals; private set => _portals.Add(value); }
    }
}
