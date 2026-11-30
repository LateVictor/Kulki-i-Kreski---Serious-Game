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
                    previousPosition = ball.Position;
            }
        }

        private static bool ResolveCollision(Ball ball, PointF previousPosition, LineSegment segment)
        {
            Vector2 start = new(segment.Start.X, segment.Start.Y);
            Vector2 end = new(segment.End.X, segment.End.Y);
            Vector2 line = end - start;
            float lineLengthSquared = line.LengthSquared();
            Vector2 position = new(ball.Position.X, ball.Position.Y);
            float rawProjection = lineLengthSquared == 0
                ? 0
                : Vector2.Dot(position - start, line) / lineLengthSquared;
            float projection = Math.Clamp(rawProjection, 0, 1);
            Vector2 closestPoint = start + line * projection;
            Vector2 offset = position - closestPoint;
            float collisionRadius = Ball.Radius + LineRadius;
            float distanceSquared = offset.LengthSquared();

            if (distanceSquared >= collisionRadius * collisionRadius)
                return false;

            Vector2 normal;
            bool hitEndpoint = lineLengthSquared == 0 || rawProjection <= 0 || rawProjection >= 1;
            Vector2 previous = new(previousPosition.X, previousPosition.Y);
            Vector2 previousOffset = previous - closestPoint;
            if (!hitEndpoint)
            {
                Vector2 tangent = Vector2.Normalize(line);
                normal = new Vector2(-tangent.Y, tangent.X);
                float previousSide = tangent.X * (previous.Y - start.Y) - tangent.Y * (previous.X - start.X);
                if (Math.Abs(previousSide) > 0.0001f)
                {
                    if (previousSide < 0)
                        normal = -normal;
                }
                else if (Vector2.Dot(ball.Trajectory, normal) > 0)
                {
                    normal = -normal;
                }
            }
            else if (previousOffset.LengthSquared() > 0.0001f)
            {
                normal = Vector2.Normalize(previousOffset);
            }
            else if (distanceSquared > 0.0001f)
            {
                normal = Vector2.Normalize(offset);
            }
            else
            {
                if (lineLengthSquared > 0.0001f)
                {
                    Vector2 tangent = Vector2.Normalize(line);
                    normal = new Vector2(-tangent.Y, tangent.X);
                    if (Vector2.Dot(ball.Trajectory, normal) > 0)
                        normal = -normal;
                }
                else
                {
                    normal = ball.Trajectory.LengthSquared() > 0
                        ? -Vector2.Normalize(ball.Trajectory)
                        : Vector2.UnitY;
                }
            }

            if (Vector2.Dot(ball.Trajectory, normal) < 0)
                ball.Trajectory = Vector2.Reflect(ball.Trajectory, normal);

            Vector2 correctedPosition = closestPoint + normal * (collisionRadius + PositionTolerance);
            ball.SetPosition(new PointF(correctedPosition.X, correctedPosition.Y));
            return true;
        }

        private static void ResolveObstacleCollisions(Ball ball, IEnumerable<RectangleF> obstacles)
        {
            foreach (RectangleF obstacle in obstacles)
                ResolveObstacleCollision(ball, obstacle);
        }

        private static void ResolveObstacleCollision(Ball ball, RectangleF obstacle)
        {
            Vector2 position = new(ball.Position.X, ball.Position.Y);
            Vector2 closestPoint = new(
                Math.Clamp(position.X, obstacle.Left, obstacle.Right),
                Math.Clamp(position.Y, obstacle.Top, obstacle.Bottom));
            Vector2 offset = position - closestPoint;
            float collisionRadius = Ball.Radius + LineRadius;
            float distanceSquared = offset.LengthSquared();

            if (distanceSquared >= collisionRadius * collisionRadius)
                return;

            Vector2 normal;
            if (distanceSquared > 0.0001f)
            {
                normal = Vector2.Normalize(offset);
            }
            else
            {
                float leftDistance = position.X - obstacle.Left;
                float rightDistance = obstacle.Right - position.X;
                float topDistance = position.Y - obstacle.Top;
                float bottomDistance = obstacle.Bottom - position.Y;
                float nearestDistance = Math.Min(Math.Min(leftDistance, rightDistance), Math.Min(topDistance, bottomDistance));

                if (nearestDistance == leftDistance)
                {
                    closestPoint.X = obstacle.Left;
                    normal = -Vector2.UnitX;
                }
                else if (nearestDistance == rightDistance)
                {
                    closestPoint.X = obstacle.Right;
                    normal = Vector2.UnitX;
                }
                else if (nearestDistance == topDistance)
                {
                    closestPoint.Y = obstacle.Top;
                    normal = -Vector2.UnitY;
                }
                else
                {
                    closestPoint.Y = obstacle.Bottom;
                    normal = Vector2.UnitY;
                }
            }

            if (Vector2.Dot(ball.Trajectory, normal) < 0)
                ball.Trajectory = Vector2.Reflect(ball.Trajectory, normal);

            Vector2 correctedPosition = closestPoint + normal * (collisionRadius + PositionTolerance);
            ball.SetPosition(new PointF(correctedPosition.X, correctedPosition.Y));
        }
    }
}
