using UnityEngine;



public class navigation : MonoBehaviour
{

    enum GhostState
{
WANDERING,
FOUND_PLAYER
};

GhostState state = GhostState.WANDERING;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }



    // Update is called once per frame
    void Update ()
{
UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent> ();
if (state == GhostState.WANDERING)
{
float x = Random.Range(-20.0f, 20.0f);
float z = Random.Range(-20.0f, 20.0f);
agent.destination = new Vector3(x, 0.0f, z);
}
else if(state == GhostState.FOUND_PLAYER)
{
agent.destination = player.transform.position;
}
}

GameObject player;
void OnTriggerEnter(Collider other)
{
if (other.gameObject.name == "Player")
{
state = GhostState.FOUND_PLAYER;
player = other.gameObject;
}
}

}
