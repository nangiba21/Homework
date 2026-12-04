using UnityEngine;

public class Leader : MonoBehaviour
{
    Animator anim;
    AnimatorStateInfo info;
    float distanceToTarget;
    float patrolTimer=0.0f;
    int WPIndex;
    GameObject[] Wps;

    GameObject[] teamMembers;
    int nbTeamMembers, nbTargets;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // teamMembers= GameObject.FindGameObjectsWithTag("teamMember");
        WPIndex = 0;
        Wps = new GameObject[] { GameObject.Find("WP0"), GameObject.Find("WP1"), GameObject.Find("WP2"), GameObject.Find("WP3") };
        anim=gameObject.GetComponent<Animator>();
        if(gameObject.name=="player")
        {
            teamMembers = GameObject.FindGameObjectsWithTag("teamMember");
        }
        else
        {
            teamMembers = GameObject.FindGameObjectsWithTag("team2");
        }
        nbTeamMembers = teamMembers.Length;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameObject.name == "player")
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                attack();
            }
            if (Input.GetKeyDown(KeyCode.O))
            {
                retreat();
            }
             
        }
        else
        {
            patrolTimer += Time.deltaTime;
            info = anim.GetCurrentAnimatorStateInfo(0);
            if (info.IsName("idle"))
            {
                if (patrolTimer > 5.0f)
                {

                    patrolTimer = 0.0f;
                    anim.SetTrigger("startPatrolling");
                }
                if(info.IsName("patrol"))
                {
                    if (patrolTimer >= 4)
                    {
                        detectEnnemies();
                        patrolTimer = 0.0f;
                    }
                        if (Vector3.Distance(gameObject.transform.position, Wps[WPIndex].transform.position) < 1.0f)
                    {
                        WPIndex++;
                        if (WPIndex >3) WPIndex = 0;
                        GetComponent<UnityEngine.AI.NavMeshAgent>().SetDestination(Wps[WPIndex].transform.position);
                        GetComponent<UnityEngine.AI.NavMeshAgent>().isStopped = false;
                    }
                }
                
            }
        }
    }
    public void attack()
    {
        GameObject[] allTargets;
        if(gameObject.name=="teamLeader")allTargets=GameObject.FindGameObjectsWithTag("teamMember");
        else allTargets = GameObject.FindGameObjectsWithTag("team2");
    }
    void detectEnnemies()
    {
        if(Vector3.Distance(gameObject.transform.position,GameObject.Find("player").transform.position) < 10.0f)
        {
            anim.SetTrigger("closeToEnnemy");
        }
    }

    void retreat()
    {
        for (int i = 0; i < nbTeamMembers; i++)
        {
            teamMembers[i].GetComponent<TeamMember>().retreat();
        }
    }
}
