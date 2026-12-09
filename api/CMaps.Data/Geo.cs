using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace CMaps.Data;

public static class Geo
{
    // SRID 4326 = coordenades GPS (latitud/longitud)
    private static readonly GeometryFactory Factory =
        NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);

    // Rep latitud i longitud i crea el Point (X = longitud, Y = latitud)
    public static Point Punt(double latitud, double longitud)
        => Factory.CreatePoint(new Coordinate(longitud, latitud));
}