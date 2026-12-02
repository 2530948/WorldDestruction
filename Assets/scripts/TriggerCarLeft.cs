using UnityEngine;

public class TriggerCarLeft : MonoBehaviour
{
    public string tagOfPlayer;
    public ObjectTransformLeft vehicle3;
	public ObjectTransformRight vehicle1;
	public ObjectTransformLeft vehicle2;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == tagOfPlayer)
        {
		vehicle1.move = true;
		vehicle2.move = true;
		vehicle3.move = true;
        }
    }

}
