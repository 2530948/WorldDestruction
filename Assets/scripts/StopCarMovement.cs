using UnityEngine;

public class StopCarMovement : MonoBehaviour
{
    public string tagOfPlayer;
    public ObjectTransformLeft vehicle3;
	public ObjectTransformRight vehicle1;
	public ObjectTransformLeft vehicle2;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == tagOfPlayer)
        {
		vehicle1.move = false;
		vehicle2.move = false;
		vehicle3.move = false;
        }
    }

}
