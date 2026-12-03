using MonoLibrary;
using MonoLibrary.Colliders;
using Microsoft.Xna.Framework;
using MonoLibrary.Structures;

namespace MonoLibrary.Graphics.Camera;
public enum CameraMode
{
    /// <summary>
    /// The camera position will not be updated.
    /// </summary>
    Static,
    /// <summary>
    /// The camera position will smoothly follow the player
    /// </summary>
    Standard,
    /// <summary>
    /// The camera position will force the player to always be centered.
    /// </summary>
    Follow
}
public class CameraManager
{
    /// <summary>
    /// The position of the camera with respect to the origin of the screen.
    /// </summary>
    public Vector2 Position { get; private set; }

    /// <summary>
    /// The zoom of the camera with its <see cref="Position"/> as the centre.
    /// </summary>
    public float Zoom { get; private set; }

    /// <summary>
    /// A rectangle which defines the coordinates that are currently within the screen's view.
    /// </summary>
    public static Quadrilateral ScreenBounds { get; private set; }

    /// <summary>
    /// The current tracking mode which the camera is in.
    /// </summary>
    public CameraMode CameraMode { get; set; } = CameraMode.Static;

    /// <summary>
    /// Immediately forces the camera to a given position.
    /// </summary>
    /// <param name="position"></param>
    public void SetPosition(Vector2 position)
    {
        Position = position;
    }

    /// <summary>
    /// Immediately applies a zoom to the camera.
    /// </summary>
    /// <param name="zoom"></param>
    public void SetZoom(float zoom)
    {
        Zoom = zoom;
    }

    /// <summary>
    /// Updates the position of the camera to follow the given point.
    /// </summary>
    /// <param name="position">The point to position the camera on.</param>
    public void Update(Vector2 position)
    {
        switch (CameraMode)
        {
            case CameraMode.Static:
                break;
            case CameraMode.Standard:

                const float cutoffPoint = 0.25f;

                float leftBound = cutoffPoint * (Core.GetScreenDimensions().X / Zoom);
                float rightBound = (1 - cutoffPoint) * (Core.GetScreenDimensions().X / Zoom);
                float upperBound = cutoffPoint * (Core.GetScreenDimensions().Y / Zoom);
                float lowerBound = (1 - cutoffPoint) * (Core.GetScreenDimensions().Y / Zoom);

                if (position.X < Position.X + leftBound)
                {
                    SetPosition(new(position.X - leftBound, Position.Y));
                }
                else if (position.X > Position.X + rightBound)
                {
                    SetPosition(new(position.X - rightBound, Position.Y));
                }
                if (position.Y < Position.Y + upperBound)
                {
                    SetPosition(new(Position.X, position.Y - upperBound));
                }
                else if (position.Y > Position.Y + lowerBound)
                {
                    SetPosition(new(Position.X, position.Y - lowerBound));
                }

                break;
            case CameraMode.Follow:
                Position = position - Core.GetScreenDimensions() * 0.5f / Zoom;
                break;
        }
        
        ScreenBounds = new Quadrilateral(Position, Core.GetScreenDimensions() / Zoom);
    }

    /// <summary>
    /// Updates the position of the camera to follow the centre of the given polygon.
    /// </summary>
    /// <param name="focusPoint">The polygon to position the camera on.</param>
    public void Update(Polygon focusPoint) => Update(focusPoint.Center);

    /// <summary>
    /// Calculates a vector to render sprites at the correct location.
    /// </summary>
    /// <returns>A vector which will draw the sprites correctly.</returns>
    public Vector2 ApplyDrawingOffset(Vector2 spritePosition)
    {
        return (spritePosition - Position) * Zoom;
    }

    /// <summary>
    /// Determines if an object is visible on the screen based on the camera.
    /// </summary>
    /// <returns>A boolean value representing whether the object is visible or not.</returns>
    public static bool IsVisible(Collider obj)
    {
        return IsVisible(obj.GenericHitbox);
    }

    /// <summary>
    /// Determines if an object is visible on the screen based on the camera.
    /// </summary>
    /// <returns>A boolean value representing whether the object is visible or not.</returns>
    public static bool IsVisible(Polygon obj)
    {
        return obj.Intersects(ScreenBounds);
    }

    /// <summary>
    /// Determines if an object is visible on the screen based on the camera.
    /// </summary>
    /// <returns>A boolean value representing whether the object is visible or not.</returns>
    public static bool IsVisible(Vector2 position, Vector2 boundingSize)
    {
        return IsVisible(new Quadrilateral(position, boundingSize));
    }
}