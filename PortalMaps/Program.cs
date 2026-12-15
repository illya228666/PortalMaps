using PortalMaps;
using System.Diagnostics;

var Arken =new City("Arken", true);
var Morwen = new City("Morwen", true);
var Taliyah = new City("Taliyah", true);
var Eldoria = new City("Eldoria", true);

Arken.Portals[0].AddConnection(Morwen.Portals[0], 999999999);
Arken.Portals[0].AddConnection(Taliyah.Portals[0], 5);
Taliyah.Portals[0].AddConnection(Eldoria.Portals[0], 5);
Taliyah.Portals[0].AddConnection(Morwen.Portals[0], 999999999);
Morwen.Portals[0].AddConnection(Eldoria.Portals[0], 999999999);

Debug.Print($"Arken to Eldoria cost: {Arken.GetWayTo(Eldoria).Value.cost}");

