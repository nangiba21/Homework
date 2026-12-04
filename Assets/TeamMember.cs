using UnityEngine;
using UnityEngine.AI;

public class TeamMember : MonoBehaviour
{
    GameObject leader;
    Animator anim;
    AnimatorStateInfo info;
    float distanceToLeader;
    GameObject target;
    float distanceToTarget;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        //leader = GameObject.Find("player");
        if(gameObject.tag=="teamMember")
        {
            leader = GameObject.FindGameObjectWithTag("player");
        }
        else
        {
            leader = GameObject.FindGameObjectWithTag("teamLeader");
        }
    }

    // Update is called once per frame
    void Update()
    {
        info = anim.GetCurrentAnimatorStateInfo(0);
        distanceToLeader = Vector3.Distance(leader.transform.position, gameObject.transform.position);
        if (distanceToLeader < 5.0f)
            anim.SetBool("closeToLeader", true);
        else anim.SetBool("closeToLeader", false);
        if (info.IsName("idle"))
        {
            GetComponent<UnityEngine.AI.NavMeshAgent>().isStopped = true;
        }
        if (info.IsName("moveTowardsLeader"))
        {
               GetComponent<UnityEngine.AI.NavMeshAgent>().SetDestination(leader.transform.position);
        }
        GetComponent<UnityEngine.AI.NavMeshAgent>().isStopped = false;
        if(info.IsName("goToTarget"))
        {
            if (target!=null)
            {
            GetComponent<UnityEngine.AI.NavMeshAgent>().SetDestination(target.transform.position);
            GetComponent<UnityEngine.AI.NavMeshAgent>().isStopped = false;  
            distanceToTarget = Vector3.Distance(target.transform.position, gameObject.transform.position);
            if(distanceToTarget < 1.5f)
            {
                anim.SetBool("closeToTarget", true);
                GetComponent<UnityEngine.AI.NavMeshAgent>().isStopped = true;
            }
            else anim.SetBool("closeToTarget", false);
        
            
            }
            else anim.SetBool("targetDestroyed", true);


        }
        if (info.IsName("attackTarget"))
        {
            if (target != null)
            {
                GetComponent<UnityEngine.AI.NavMeshAgent>().isStopped = true;
                gameObject.transform.LookAt(target.transform);
                if (info.normalizedTime % 1.0 >= .98)
                {
                    int damage;
                    if (gameObject.tag == "team2") damage = 10;
                    else damage = 20;
                   // target.GetComponent<NPC>().hitByOpponent(gameObject, damage);
                }


            }
            else anim.SetBool("targetDestroyed", true);
        }
        }
    public void attack(GameObject t)
    {
        target = t;
       // anim.SetTrigger("attackOneToOne");
       anim.SetTrigger("respondToAttack");
    }
    public void retreat()
    {
        anim.SetTrigger("retreat");
    }
}
