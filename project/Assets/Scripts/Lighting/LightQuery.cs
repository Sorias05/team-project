using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Odpowiada na pytanie, czy dany punkt jest oświetlony.
    /// Sprawdza zasięg, kąt stożka i przeszkody z warstwy Obstacle.
    /// </summary>
    public static class LightQuery
    {
        private const string ObstacleLayer = "Obstacle";

        /// <summary>Warstwa przeszkód, które blokują światło.</summary>
        public static int ObstacleMask => LayerMask.GetMask(ObstacleLayer);

        /// <summary>Czy na punkt pada choć jedno światło.</summary>
        public static bool IsPointLit(Vector2 point)
        {
            foreach (LightSource source in LightSource.ActiveSources)
            {
                if (IsPointLitBy(source, point))
                    return true;
            }

            return false;
        }

        /// <summary>Czy na punkt pada światło z podanego źródła.</summary>
        public static bool IsPointLitBy(LightSource source, Vector2 point)
        {
            if (!source.IsLit)
                return false;

            Vector2 toPoint = point - source.Origin;
            if (toPoint.sqrMagnitude > source.Radius * source.Radius)
                return false;

            if (Vector2.Angle(source.Direction, toPoint) > source.Angle * 0.5f)
                return false;

            // Przeszkoda między światłem a punktem rzuca na niego cień.
            return !Physics2D.Linecast(source.Origin, point, ObstacleMask);
        }
    }
}
