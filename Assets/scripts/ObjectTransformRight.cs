using UnityEngine;

public class ObjectTransformRight : MonoBehaviour
{
   public float speed ;
    public bool move = true;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if(move){
	   transform.position += transform.right * Time.deltaTime * speed;
       }
    
    }
}
