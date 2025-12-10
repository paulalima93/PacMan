using System.Collections;
using UnityEngine;

public class PacMan : MonoBehaviour
{

    public float speed = 0.4f;

    private Vector2 dest = Vector2.zero;
    private Vector2 currentDir = Vector2.zero; // Dire��o atual do movimento
    private Vector2 nextDir = Vector2.zero;    // Pr�xima dire��o que o jogador pediu
    private Rigidbody2D rb;
    private Collider2D myCollider; // Para n�o colidir com o pr�prio raio

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        myCollider = GetComponent<Collider2D>();
        dest = transform.position;
    }

    void Update()
    {
        // Input para definir a PR�XIMA dire��o desejada
        if (Input.GetKeyDown(KeyCode.UpArrow)) nextDir = Vector2.up;
        if (Input.GetKeyDown(KeyCode.DownArrow)) nextDir = Vector2.down;
        if (Input.GetKeyDown(KeyCode.RightArrow)) nextDir = Vector2.right;
        if (Input.GetKeyDown(KeyCode.LeftArrow)) nextDir = Vector2.left;
    }

    void FixedUpdate()
    {
        // Move suavemente at� o destino
        Vector2 p = Vector2.MoveTowards(transform.position, dest, speed);
        rb.MovePosition(p);

        // Verifica se chegou no centro do tile (destino)
        if ((Vector2)transform.position == dest)
        {

            // 1. Tenta virar para a dire��o que o jogador pediu (nextDir)
            if (nextDir != Vector2.zero && Valid(nextDir))
            {
                currentDir = nextDir;
            }

            // 2. Tenta continuar andando na dire��o atual
            if (Valid(currentDir))
            {
                dest = (Vector2)transform.position + currentDir;
            }
            // Se n�o for v�lido (parede), ele simplesmente n�o atualiza o 'dest' e para.
        }

        // Anima��o
        Vector2 dir = (dest - (Vector2)transform.position).normalized;
        GetComponent<Animator>().SetFloat("dirX", dir.x);
        GetComponent<Animator>().SetFloat("dirY", dir.y);
    }

    bool Valid(Vector2 dir)
    {
        Vector2 pos = transform.position;

        // Linecast do DESTINO de volta para o PACMAN
        // Isso verifica o que existe na posi��o para onde queremos ir
        RaycastHit2D hit = Physics2D.Linecast(pos + dir, pos);

        // Se o raio bateu em alguma coisa...
        if (hit.collider != null)
        {

            // Se bateu no pr�prio Pacman (o caminho est� livre at� chegar em mim) -> OK
            if (hit.collider == myCollider) return true;

            // Se bateu em algo que � Trigger (moeda, fruta, portal) -> OK
            if (hit.collider.isTrigger) return true;

            // Se bateu em algo s�lido que N�O � trigger (Parede) -> BLOQUEIA
            return false;
        }

        // Se por acaso n�o bateu em nada (raro, mas seguro retornar true)
        return true;
    }
}