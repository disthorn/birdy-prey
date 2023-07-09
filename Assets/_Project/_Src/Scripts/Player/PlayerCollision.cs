using UnityEngine;

namespace Gmtk23.Player
{
    public class PlayerCollision : MonoBehaviour
    {
        public const float _skinWidth = 0.015f;

        // public CollisionInfo Coll;
        //
        [SerializeField]
        protected LayerMask _collisionMask;

        // protected Bounds _bounds;
        protected BoxCollider2D _bc;

        // [SerializeField]
        // protected int _horizontalRayCount;
        //
        // [SerializeField]
        // protected int _verticalRayCount;
        //
        // protected float _horizontalRaySpacing;
        // protected float _verticalRaySpacing;
        //
        // protected RaycastOrigins _raycastOrigins;

        public virtual void Awake()
        {
            if (_bc == null)
                _bc = GetComponent<BoxCollider2D>();

            // CalculateRaySpacing();
        }

        // public virtual void Update()
        // {
        //     CalculateRaySpacing();
        // }

        public void Horizontal(ref Vector2 velocity)
        {
            var left = new Vector2(_bc.bounds.min.x, _bc.bounds.center.y);
            var right = new Vector2(_bc.bounds.max.x, _bc.bounds.center.y);
            var dir = Mathf.Sign(velocity.x);

            var rayOrigin = dir == 1 ? right : left;

            for (int i = 0; i < 2; i++)
            {
                var hit = Physics2D.Raycast(
                    i == 0 ? right : left,
                    i == 0 ? Vector2.right : Vector2.left,
                    _skinWidth,
                    _collisionMask
                );

                if (!hit)
                    return;

                velocity.x = -hit.distance;
            }
        }

        public void Vertical(ref Vector2 velocity)
        {
            var bottom = new Vector2(_bc.bounds.center.x, _bc.bounds.min.y);
            var top = new Vector2(_bc.bounds.center.x, _bc.bounds.max.y);
            var dir = Mathf.Sign(velocity.y);

            var rayOrigin = dir == 1 ? top : bottom;

            for (int i = 0; i < 2; i++)
            {
                var hit = Physics2D.Raycast(
                    i == 0 ? top : bottom,
                    i == 0 ? Vector2.up : Vector2.down,
                    _skinWidth,
                    _collisionMask
                );

                if (!hit)
                    return;

                velocity.y = -hit.distance;
            }
            // var hit = Physics2D.Raycast(rayOrigin, Vector2.up * dir, _skinWidth, _collisionMask);

            // if (!hit)
            //     return;
            //
            // velocity.y = 0;
        }

        // public void HorizontalCollision(ref Vector2 velocity)
        // {
        //     var dirX = Coll.faceDir;
        //     var rayLength = Mathf.Abs(velocity.x) + _skinWidth;
        //
        //     if (Mathf.Abs(velocity.x) < (_skinWidth))
        //     {
        //         rayLength = 2 * _skinWidth;
        //     }
        //
        //     for (var i = 0; i < _horizontalRayCount; i++)
        //     {
        //         var rayOrigin =
        //             (dirX == -1) ? _raycastOrigins.bottomLeft : _raycastOrigins.bottomRight;
        //
        //         rayOrigin += Vector2.up * (_horizontalRaySpacing * i);
        //         var hit = Physics2D.Raycast(
        //             rayOrigin,
        //             Vector2.right * dirX,
        //             rayLength,
        //             _collisionMask
        //         );
        //
        //         Debug.DrawRay(rayOrigin, Vector2.right * dirX, Color.green);
        //
        //         if (!hit)
        //             continue;
        //
        //         if (hit.distance == 0)
        //             return;
        //
        //         velocity.x = (hit.distance - _skinWidth) * dirX;
        //         rayLength = hit.distance;
        //
        //         Coll.left = dirX == -1;
        //         Coll.right = dirX == 1;
        //     }
        // }
        //
        // public void VerticalCollision(ref Vector2 velocity)
        // {
        //     var dirY = (int)Mathf.Sign(velocity.y);
        //     var rayLength = Mathf.Abs(velocity.y) + _skinWidth;
        //
        //     for (var i = 0; i < _verticalRayCount; i++)
        //     {
        //         var rayOrigin = (dirY == -1) ? _raycastOrigins.bottomLeft : _raycastOrigins.topLeft;
        //
        //         rayOrigin += Vector2.right * (_verticalRaySpacing * i);
        //         var hit = Physics2D.Raycast(
        //             rayOrigin,
        //             Vector2.up * dirY,
        //             rayLength,
        //             _collisionMask
        //         );
        //
        //         Debug.DrawRay(rayOrigin, Vector2.up * dirY, Color.green);
        //
        //         if (!hit)
        //             continue;
        //
        //         velocity.y = (hit.distance - _skinWidth) * dirY;
        //         rayLength = hit.distance;
        //
        //         Coll.below = dirY == -1;
        //         Coll.above = dirY == 1;
        //     }
        // }

        // public void UpdateRaycastOrigins()
        // {
        //     var bounds = _bc.bounds;
        //     bounds.Expand(_skinWidth * -2);
        //
        //     _raycastOrigins.bottomLeft = new Vector2(bounds.min.x, bounds.min.y);
        //     _raycastOrigins.bottomRight = new Vector2(bounds.max.x, bounds.min.y);
        //
        //     _raycastOrigins.topLeft = new Vector2(bounds.min.x, bounds.max.y);
        //     _raycastOrigins.topRight = new Vector2(bounds.max.x, bounds.max.y);
        // }
        //
        // public void CalculateRaySpacing()
        // {
        //     var bounds = _bc.bounds;
        //     bounds.Expand(_skinWidth * -2);
        //
        //     _horizontalRayCount = Mathf.Clamp(_horizontalRayCount, 2, int.MaxValue);
        //     _verticalRayCount = Mathf.Clamp(_verticalRayCount, 2, int.MaxValue);
        //
        //     _horizontalRaySpacing = bounds.size.y / (_horizontalRayCount - 1);
        //     _verticalRaySpacing = bounds.size.x / (_verticalRayCount - 1);
        // }
        //
        // public struct RaycastOrigins
        // {
        //     public Vector2 topLeft,
        //         topRight;
        //
        //     public Vector2 bottomLeft,
        //         bottomRight;
        // }
        //
        // public struct CollisionInfo
        // {
        //     public int faceDir;
        //
        //     public bool below,
        //         above;
        //     public bool left,
        //         right;
        //
        //     public bool fallingThroughPlatform;
        //
        //     public void Reset()
        //     {
        //         above = below = false;
        //         left = right = false;
        //     }
        // }
    }
}
