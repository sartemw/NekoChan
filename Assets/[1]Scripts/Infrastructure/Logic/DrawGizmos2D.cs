using UnityEngine;

namespace _1_Scripts.Infrastructure.Logic
{
  public class DrawGizmos2D : MonoBehaviour
  {
    public BoxCollider2D BoxCollider;
    public CircleCollider2D CircleCollider;
    public float Size;

    private void OnDrawGizmos()
    {
      if (CircleCollider)
        Gizmos
          .DrawSphere
          (GetCenter(CircleCollider.transform, CircleCollider)
            , CircleCollider.radius);

      if (BoxCollider)
        Gizmos
          .DrawCube
          (GetCenter(BoxCollider.transform, BoxCollider)
            , BoxCollider.size);

      if (!CircleCollider & !BoxCollider)
        Gizmos
          .DrawSphere
            (transform.position, Size);
    }

    private Vector2 GetCenter(Transform colliderObject, Collider2D collider2D)
    {
      return new Vector2(
        colliderObject.position.x + collider2D.offset.x,
        colliderObject.position.y + collider2D.offset.y);
    }
  }
}
