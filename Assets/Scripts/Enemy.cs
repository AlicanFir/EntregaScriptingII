using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
        private NavMeshAgent agent;
        private Animator animator;
        
        [SerializeField] private Transform targetToFollow;
        private Transform originalTargetToFollow;
        [SerializeField] private Transform targetInSafeRoom;
        
        [Header ("Attack Behavior")]
        [SerializeField] private Transform attackPoint;
        [SerializeField] private float attackRadius;
        [SerializeField] private LayerMask whatIsDamagable;

        [Header("GameOver")] 
        [SerializeField] private GameManager gameManagerScript;
        private bool gameOver;
        


        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();

            originalTargetToFollow = targetToFollow;
        }
    
        private void Update()
        {
            agent.SetDestination(targetToFollow.position);
            
            if (gameManagerScript.playerInSafeArea)
            {
                targetToFollow = targetInSafeRoom;
                agent.SetDestination(targetToFollow.position);
            }
            else if(!gameManagerScript.playerInSafeArea)
            {
                targetToFollow = originalTargetToFollow;
                agent.SetDestination(targetToFollow.position);
            }
            
            
            if (DestinationReached()) //si estas listo y ... PREGUNTA DE EXAMEN
            {
                LookToTarget();
                animator.SetBool("Reached", true);
                agent.isStopped = true; //Me aseguro de estar quieto mientras lanzo el ataque
                gameOver = true;
                gameManagerScript.GameOver();
            }
        }

        private void LookToTarget()
        {
            Vector3 direction = (targetToFollow.position - transform.position);
            direction.y = 0f;
            transform.rotation = Quaternion.LookRotation(direction); //le das una direccion y lo transforma en una rotacion
        }
        
    
        private bool DestinationReached()
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance) //si llega
            {
                Collider[] col = Physics.OverlapSphere(attackPoint.position, attackRadius, whatIsDamagable); //checkea player
                if (col != null && col[0] != null) // hay player
                {
                    
                    return true; //llego
                }
                else
                {
                    return false; // si no hay player no llego
                }
            }
            return false;
        }
    
        //se ejecuta cuando se termine la animacion
        private void OnAttackFinished()
        {
            if (agent.remainingDistance > agent.stoppingDistance)
            {
                animator.SetBool("Reached", false);
                agent.isStopped = false;
            }
    
        }
}
