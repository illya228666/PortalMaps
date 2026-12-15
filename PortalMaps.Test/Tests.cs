namespace PortalMaps.Test
{
    [TestClass]
    public sealed class Tests
    {
        [TestMethod]
        [DataRow("Arken", "Eldoria", 7)]
        [DataRow("Arken", "Morwen", 9)]
        [DataRow("Morwen", "Eldoria", 2)]
        [DataRow("Eldoria", "Arken", null)]
        [DataRow("Arken", "Arken", 0)]

        public void Main_Get_Way_Cost_Test(string startCity, string endCity, int? expectedCost)
        {
            var Arken = new City("Arken", true);
            var Morwen = new City("Morwen", true);
            var Taliyah = new City("Taliyah", true);
            var Eldoria = new City("Eldoria", true);

            Arken.Portals[0].AddConnection(Morwen.Portals[0], 12);
            Arken.Portals[0].AddConnection(Taliyah.Portals[0], 3);
            Taliyah.Portals[0].AddConnection(Eldoria.Portals[0], 4);
            Taliyah.Portals[0].AddConnection(Morwen.Portals[0], 6);
            Morwen.Portals[0].AddConnection(Eldoria.Portals[0], 2);

            List<City> cities = new List<City>();
            cities.Add(Arken);
            cities.Add(Morwen);
            cities.Add(Taliyah);
            cities.Add(Eldoria);

            int? cost = cities.Single(x => x.Name == startCity)
                .GetWayTo(cities.Single(x => x.Name == endCity))?.cost;

            Assert.AreEqual(expectedCost, cost);
        }
    }
}
