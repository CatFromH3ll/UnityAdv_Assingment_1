using UnityEngine;

public class Gizmo : MonoBehaviour
{
    public Color gizmoColor = new Color(0f, 0.8f, 1f, 0.5f);
       
        public float radius = 0.5f;
        private void OnDrawGizmos()
        {
            Gizmos.color = gizmoColor;
            Gizmos.matrix = transform.localToWorldMatrix;
            
            // Marker sphere at object origin
            Gizmos.color = Color.darkRed;
            Gizmos.DrawSphere(Vector3.zero, radius);
        }

}
