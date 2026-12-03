public interface IDraggable
{
    void OnStartDrag();
    void OnDrag(UnityEngine.Vector3 worldPosition);
    void OnEndDrag();
    void OnHighlight(bool isHighlighted);
}