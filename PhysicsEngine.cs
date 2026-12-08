using System.Collections.Generic;
using System.Drawing;
using System.Numerics;

namespace Kulki_i_Kreski
{
    internal sealed class PhysicsEngine
    {
        private const float LineRadius = 1.5f;
        private const float PositionTolerance = 0.1f;

        public void UpdateBall(
            Ball ball,
            float elapsedSeconds,
            IEnumerable<LineSegment> playerLines,
            IEnumerable<RectangleF> obstacles)
        {
            PointF previousPosition = ball.Position;
            ball.Move(elapsedSeconds);
            ResolveCollisions(ball, previousPosition, playerLines);
            ResolveObstacleCollisions(ball, obstacles);
        }

        private static void ResolveCollisions(Ball ball, PointF previousPosition, IEnumerable<LineSegment> segments)
        {
            foreach (LineSegment segment in segments)
            {
                if (ResolveCollision(ball, previousPosition, segment))
                {
                    previousPosition = ball.Position;
                }
            }
        }

        private static bool ResolveCollision(Ball ball, PointF previousPosition, LineSegment segment)
        {
            Vector2 start = new Vector2(segment.Start.X, segment.Start.Y);
            Vector2 end = new Vector2(segment.End.X, segment.End.Y);
            Vector2 line = end - start;
            float lineLengthSquared = line.LengthSquared();
            Vector2 position = new Vector2(ball.Position.X, ball.Position.Y);

            float rawProjection = 0;
            if (lineLengthSquared > 0)
            {
                rawProjection = Vector2.Dot(position - start, line) / lineLengthSquared;
            }

            float projection = Math.Clamp(rawProjection, 0, 1);
            Vector2 closestPoint = start + line * projection;
            Vector2 offset = position - closestPoint;
            float collisionRadius = Ball.Radius + LineRadius;
            float distanceSquared = offset.LengthSquared();

            if (distanceSquared >= collisionRadius * collisionRadius)
            {
                return false;
            }

            Vector2 normal = GetLineCollisionNormal(
                ball,
                previousPosition,
                start,
                line,
                closestPoint,
                offset,
                rawProjection,
                lineLengthSquared,
                distanceSquared);

            BounceBall(ball, closestPoint, normal, collisionRadius);
            return true;
        }

        private static Vector2 GetLineCollisionNormal(
            Ball ball,
            PointF previousPosition,
            Vector2 start,
            Vector2 line,
            Vector2 closestPoint,
            Vector2 offset,
            float rawProjection,
            float lineLengthSquared,
            float distanceSquared)
        {
            bool hitEndpoint = lineLengthSquared == 0
                || rawProjection <= 0
                || rawProjection >= 1;

            if (!hitEndpoint)
            {
                return GetLineMiddleNormal(ball, previousPosition, start, line);
            }

            Vector2 previous = new Vector2(previousPosition.X, previousPosition.Y);
            Vector2 previousOffset = previous - closestPoint;

            if (previousOffset.LengthSquared() > 0.0001f)
            {
                return Vector2.Normalize(previousOffset);
            }

            if (distanceSquared > 0.0001f)
            {
                return Vector2.Normalize(offset);
            }

            if (lineLengthSquared > 0.0001f)
            {
                return GetLineEndNormal(ball, line);
            }

            if (ball.Trajectory.LengthSquared() > 0)
            {
                return -Vector2.Normalize(ball.Trajectory);
            }

            return Vector2.UnitY;
        }

        private static Vector2 GetLineMiddleNormal(
            Ball ball,
            PointF previousPosition,
            Vector2 start,
            Vector2 line)
        {
            Vector2 tangent = Vector2.Normalize(line);
            Vector2 normal = new Vector2(-tangent.Y, tangent.X);

            float previousSide = tangent.X * (previousPosition.Y - start.Y)
                - tangent.Y * (previousPosition.X - start.X);

            if (Math.Abs(previousSide) > 0.0001f)
            {
                if (previousSide < 0)
                {
                    normal = -normal;
                }
            }
            else if (Vector2.Dot(ball.Trajectory, normal) > 0)
            {
                normal = -normal;
            }

            return normal;
        }

        private static Vector2 GetLineEndNormal(Ball ball, Vector2 line)
        {
            Vector2 tangent = Vector2.Normalize(line);
            Vector2 normal = new Vector2(-tangent.Y, tangent.X);

            if (Vector2.Dot(ball.Trajectory, normal) > 0)
            {
                normal = -normal;
            }

            return normal;
        }

        private static void ResolveObstacleCollisions(Ball ball, IEnumerable<RectangleF> obstacles)
        {
            foreach (RectangleF obstacle in obstacles)
            {
                ResolveObstacleCollision(ball, obstacle);
            }
        }

        private static void ResolveObstacleCollision(Ball ball, RectangleF obstacle)
        {
            Vector2 position = new Vector2(ball.Position.X, ball.Position.Y);
            Vector2 closestPoint = new Vector2(
                Math.Clamp(position.X, obstacle.Left, obstacle.Right),
                Math.Clamp(position.Y, obstacle.Top, obstacle.Bottom));
            Vector2 offset = position - closestPoint;
            float collisionRadius = Ball.Radius + LineRadius;
            float distanceSquared = offset.LengthSquared();

            if (distanceSquared >= collisionRadius * collisionRadius)
            {
                return;
            }

            Vector2 normal;
            if (distanceSquared > 0.0001f)
            {
                normal = Vector2.Normalize(offset);
            }
            else
            {
                normal = GetInsideObstacleNormal(position, obstacle, ref closestPoint);
            }

            BounceBall(ball, closestPoint, normal, collisionRadius);
        }

        private static Vector2 GetInsideObstacleNormal(
            Vector2 position,
            RectangleF obstacle,
            ref Vector2 closestPoint)
        {
            float leftDistance = position.X - obstacle.Left;
            float rightDistance = obstacle.Right - position.X;
            float topDistance = position.Y - obstacle.Top;
            float bottomDistance = obstacle.Bottom - position.Y;
            float nearestDistance = Math.Min(
                Math.Min(leftDistance, rightDistance),
                Math.Min(topDistance, bottomDistance));

            if (nearestDistance == leftDistance)
            {
                closestPoint.X = obstacle.Left;
                return -Vector2.UnitX;
            }

            if (nearestDistance == rightDistance)
            {
                closestPoint.X = obstacle.Right;
                return Vector2.UnitX;
            }

            if (nearestDistance == topDistance)
            {
                closestPoint.Y = obstacle.Top;
                return -Vector2.UnitY;
            }

            closestPoint.Y = obstacle.Bottom;
            return Vector2.UnitY;
        }

        private static void BounceBall(
            Ball ball,
            Vector2 closestPoint,
            Vector2 normal,
            float collisionRadius)
        {
            if (Vector2.Dot(ball.Trajectory, normal) < 0)
            {
                ball.Trajectory = Vector2.Reflect(ball.Trajectory, normal);
            }

            Vector2 correctedPosition = closestPoint + normal * (collisionRadius + PositionTolerance);
            ball.SetPosition(new PointF(correctedPosition.X, correctedPosition.Y));
        }
    }
}
