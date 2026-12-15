using PortalMaps;
using System.Diagnostics;

var Arken =new City("Arken", true);
var Morwen = new City("Morwen", true);
var Taliyah = new City("Taliyah", true);
var Eldoria = new City("Eldoria", true);

Arken.Portals[0].AddConnection(Morwen.Portals[0], 12);
Arken.Portals[0].AddConnection(Taliyah.Portals[0], 3);
Taliyah.Portals[0].AddConnection(Eldoria.Portals[0], 4);
Taliyah.Portals[0].AddConnection(Morwen.Portals[0], 6);
Morwen.Portals[0].AddConnection(Eldoria.Portals[0], 2);

Debug.Print($"Arken to Eldoria cost: {Arken.Portals[0].GetWayTo(Eldoria).Value.cost}");

